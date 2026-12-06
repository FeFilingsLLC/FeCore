using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fe.Core.Networking
{
    public class Routing
    {
        public static List<Ipv4Subnet> GetLocalIpv4Subnets()
        {
            var results = new List<Ipv4Subnet>();

            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                foreach (var uni in nic.GetIPProperties().UnicastAddresses)
                {
                    if (uni.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    if (uni.IPv4Mask == null) continue;
                    var ip = uni.Address;
                    var mask = uni.IPv4Mask;

                    // Skip APIPA unless you need it
                    if (ip.GetAddressBytes()[0] == 169 && ip.GetAddressBytes()[1] == 254) continue;

                    // Compute network address
                    var netBytes = ip.GetAddressBytes().Zip(mask.GetAddressBytes(), (a, m) => (byte)(a & m)).ToArray();
                    results.Add(new Ipv4Subnet(new IPAddress(netBytes), mask));
                }
            }

            // Deduplicate equal subnets
            return results
                .GroupBy(s => $"{s.Network}/{s.PrefixLength}")
                .Select(g => g.First())
                .ToList();
        }

        private readonly struct WorkItem
        {
            public IPAddress Address { get; }
            public int Port { get; }
            public WorkItem(IPAddress address, int port)
            {
                Address = address;
                Port = port;
            }
        }

        private readonly int _connectTimeoutMs;
        private readonly int _maxConcurrency;

        public Routing(int connectTimeoutMs, int maxConcurrency)
        {
            _connectTimeoutMs = connectTimeoutMs;
            _maxConcurrency = Math.Max(1, maxConcurrency);
        }

        public async Task<List<IPEndPoint>> ScanAsync(IEnumerable<Ipv4Subnet> subnets, int port)
        {
            var bag = new ConcurrentBag<IPEndPoint>();
            var work = new List<WorkItem>();

            foreach (var s in subnets)
                work.AddRange(s.Hosts().Select(ip => new WorkItem(ip, port)));

            using (var sem = new SemaphoreSlim(_maxConcurrency))
            {
                var tasks = new List<Task>(work.Count);

                foreach (var item in work)
                {
                    await sem.WaitAsync().ConfigureAwait(false);
                    tasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            if (await IsTcpOpenAsync(item.Address, item.Port, _connectTimeoutMs))
                                bag.Add(new IPEndPoint(item.Address, item.Port));
                        }
                        finally
                        {
                            sem.Release();
                        }
                    }));
                }
                await Task.WhenAll(tasks).ConfigureAwait(false);
            }
            
            return bag.ToList();
        }

        private static async Task<bool> IsTcpOpenAsync(IPAddress ip, int port, int timeoutMs)
        {
            using (var cts = new CancellationTokenSource(timeoutMs))
            {
                try
                {
                    using (var client = new TcpClient())
                    {
                        var connectTask = client.ConnectAsync(ip, port);
                        using (cts.Token.Register(() => SafeDispose(client)))
                        {
                            await connectTask.ConfigureAwait(false);
                            return client.Connected;
                        }
                    }
                }
                catch
                {
                    return false;
                }
            }
                
        }

        private static void SafeDispose(TcpClient c)
        {
            try { c.Close(); } catch { /* no-op */ }
            try { c.Dispose(); } catch { /* no-op */ }
        }
    }
}

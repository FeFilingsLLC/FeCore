using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Fe.Core.Networking
{

    /// <summary>
    /// Represents an IPv4 subnet
    /// </summary>
    public sealed class Ipv4Subnet
    {
        #region Properties
        public IPAddress Network { get; }
        public IPAddress Mask { get; }
        public int PrefixLength
        {
            get
            {
                var bytes = Mask.GetAddressBytes();
                int count = 0;
                foreach (byte b in bytes)
                {
                    int inc = 0;
                    switch (b)
                    {
                        case 255:
                            inc = 8;
                            break;
                        case 254:
                            inc = 7;
                            break;
                        case 252:
                            inc = 6;
                            break;
                        case 248:
                            inc = 5;
                            break;
                        case 240:
                            inc = 4;
                            break;
                        case 224:
                            inc = 3;
                            break;
                        case 192:
                            inc = 2;
                            break;
                        case 128:
                            inc = 1;
                            break;
                        case 0:
                            inc = 0;
                            break;
                        default:
                            PopCount(b);
                            break;
                    }
                    count += inc;
                }
                return count;
            }
        }
        public static int PopCount(byte value)
        {
            // Kernighan’s method
            int count = 0;
            int v = value;
            while (v != 0)
            {
                v &= (v - 1);
                count++;
            }
            return count;
        }
        #endregion
        public Ipv4Subnet(IPAddress network, IPAddress mask)
        {
            Network = network;
            Mask = mask;
        }
        


        public IEnumerable<IPAddress> Hosts()
        {
            uint net = BinaryPrimitives.ReadUInt32BigEndian(Network.GetAddressBytes());
            uint mask = BinaryPrimitives.ReadUInt32BigEndian(Mask.GetAddressBytes());
            uint invMask = ~mask;

            // Skip /31 and /32 (no usable hosts)
            if (invMask <= 1) yield break;

            uint first = (net & mask) + 1;
            uint last = (net | invMask) - 1;

            for (uint ip = first; ip <= last; ip++)
            {
                byte[] b = new byte[4];
                BinaryPrimitives.WriteUInt32BigEndian(b, ip);
                yield return new IPAddress(b);
            }
        }

    public override string ToString() => $"{Network}/{PrefixLength}";
}
}

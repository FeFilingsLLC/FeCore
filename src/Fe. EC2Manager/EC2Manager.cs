using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.Runtime;
using Fe.Core;
using Fe.EC2Manager.Interfaces;
using Fe.EC2Manager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Fe.EC2Manager
{
    public class EC2Manager : IEC2Manager
    {
        #region Members
        private IAmazonEC2 _ec2Client = null;
        private IList<IEC2Instance> _instances = new List<IEC2Instance>();
        private Timer _refreshTimer = null;
        #endregion

        #region Properties
        public IEnumerable<IEC2Instance> Instances => _instances;
        #endregion

        #region Constructor
        public EC2Manager(string key, string secret)
        {
            AWSCredentials creds = new BasicAWSCredentials(key, secret);
            
            _ec2Client = new AmazonEC2Client(creds, Amazon.RegionEndpoint.USEast1);

            Init();

            _refreshTimer = new Timer(Refresh, null, 0, 1000);
        }
        #endregion

        #region Methods
        private DescribeInstancesResponse GetInstances() => _ec2Client.DescribeInstancesAsync().Result;
        private void Refresh(object x)
        {
            try
            {
                // List of instances
                var instances = GetInstances();

                // Flatten the list of instances
                foreach (var reservation in instances.Reservations)
                {
                    foreach (var instance in reservation.Instances)
                    {
                        IEnumerable<IEC2Instance> matching = _instances.Where((inst) => inst.Identifier.Equals(instance.InstanceId));
                        if (!matching.Any())
                            _instances.Add(CreateInstance(instance));
                        else
                            UpdateInstance(matching.First(), instance);
                    }
                }
            }
            catch (Exception exc)
            {
                Logging.Error("Failed refresh", exc);
            }
        }

        private void UpdateInstance(IEC2Instance instance, Instance source)
        {
            try
            {
                EC2Instance dest = (EC2Instance)instance;

                if (dest == null)
                    throw new Exception("Instance not of EC2Instance type");

                // Update the tags
                bool tagPropChange = false;
                IDictionary<string, string> newTags = new Dictionary<string, string>();
                foreach (Tag tag in source.Tags)
                {
                    if (tag == null || tag.Key == null)
                        continue;

                    // Handle special tags
                    switch (tag.Key)
                    {
                        case "Name":
                            dest.Name = tag.Value;
                            break;
                        case "Description":
                            dest.Description = tag.Value;
                            break;
                        case "Cost":
                            dest.Cost = tag.Value;
                            break;
                        default:
                            break;
                    }

                    newTags[tag.Key] = tag.Value;
                    if (dest.Tags.ContainsKey(tag.Key))
                        if (dest.Tags[tag.Key].Equals(tag.Value))
                            continue;
                        else
                            tagPropChange = true;
                    else
                        tagPropChange = true;

                }

                // Is running flag
                dest.IsRunning = source.State.Code == 16;

                // From web response properties
                dest.PublicIpAddress = source.PublicIpAddress;
                dest.State = source.State?.Name;
                dest.StateReason = source.StateReason?.Message;
                dest.VpcId = source.VpcId;
                dest.LaunchTime = source.LaunchTime.Value;

                if (tagPropChange)
                    dest.Tags = newTags;
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to update instance {instance.Name}", exc);
            }
        }

        private EC2Instance CreateInstance(Instance instance)
        {
            // New Instance
            var newInstance = new EC2Instance()
            {
                Identifier = instance.InstanceId,
                IsRunning = instance.State.Code == 16,
                Description = "",
                Name = "Unknown",
                Tags = null
            };

            // Process tags
            newInstance.Tags = new Dictionary<string, string>();
            foreach (Tag tag in instance.Tags)
            {
                if (tag == null || tag.Key == null)
                    continue;

                newInstance.Tags[tag.Key] = tag.Value;

                // Handle special tags
                switch (tag.Key)
                {
                    case "Name":
                        newInstance.Name = tag.Value;
                        break;
                    case "Description":
                        newInstance.Description = tag.Value;
                        break;
                    case "Cost":
                        newInstance.Cost = tag.Value;
                        break;
                    default:
                        break;
                }
            }

            // From web response properties
            newInstance.PublicIpAddress = instance.PublicIpAddress;
            newInstance.State = instance.State?.Name;
            newInstance.StateReason = instance.StateReason?.Message;
            newInstance.VpcId = instance.VpcId;
            newInstance.LaunchTime = instance.LaunchTime.Value;

            // Give em what they want
            return newInstance;
        }

        private void Init()
        {
            try
            {
                // List of instances
                var instances = GetInstances();

                // Flatten the list of instances
                foreach (var reservation in instances.Reservations)
                    foreach (var instance in reservation.Instances)
                        _instances.Add(CreateInstance(instance));

            }
            catch (Exception exc)
            {
                Logging.Error("Failed initialization", exc);
            }
        }

        public bool KillInstance(string id)
        {
            StopInstancesRequest request = new StopInstancesRequest()
            {
                Force = false,
                Hibernate = false,
                InstanceIds = new List<string>() { id }
            };

            return StopInstance(request);
        }

        public bool KillInstance(IEC2Instance instance)
        {
            return KillInstance(instance.Identifier);
        }

        private bool StopInstance(StopInstancesRequest stopRequest)
        {
            try
            {
                var res = _ec2Client.StopInstancesAsync(stopRequest).Result;

                if (res.HttpStatusCode != System.Net.HttpStatusCode.OK)
                    Logging.Warn($"Non-successful status code result during stop instance request - {res.HttpStatusCode}");
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to stop instance {stopRequest?.InstanceIds}", exc);

                return false;
            }

            return true;
        }

        private bool LaunchInstance(StartInstancesRequest startRequest)
        {
            try
            {
                var res = _ec2Client.StartInstancesAsync(startRequest).Result;

                if (res.HttpStatusCode != System.Net.HttpStatusCode.OK)
                    Logging.Warn($"Non-successful status code result during start instance request - {res.HttpStatusCode}");
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to launch EC2 instance", exc);

                return false;
            }

            return true;
        }

        public bool StartInstance(string id)
        {
            StartInstancesRequest request = new StartInstancesRequest()
            {
                InstanceIds = new List<string> { id },
            };

            return LaunchInstance(request);
        }

        public bool StartInstance(IEC2Instance instance)
        {
            return StartInstance(instance.Identifier);
        }
        #endregion
    }
}

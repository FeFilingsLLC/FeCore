using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.EC2Manager.Interfaces
{
    public interface IEC2Instance : IIdentifiable, INotifyPropertyChanged
    {
        #region Properties
        bool IsRunning { get; }
        string Description { get; }
        string Name { get; }
        IDictionary<string, string> Tags { get; }
        string PublicIpAddress { get; }
        string State { get; }
        string StateReason { get; }
        string VpcId { get; }
        DateTime LaunchTime { get; }
        string Cost { get; }
        #endregion

        #region Methods

        #endregion
    }
}

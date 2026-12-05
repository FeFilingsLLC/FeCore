using Fe.Core;
using Fe.EC2Manager.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace Fe.EC2Manager.Models
{
    internal class EC2Instance : PropertyChangeBase, IEC2Instance 
    {
        #region Members
        private bool _isRunning = false;
        private string _description;
        private string _name;
        private IDictionary<string, string> _tags;
        private string _publicIpAddress;
        private string _state;
        private string _stateReason;
        private string _vpcId;
        private DateTime _launchTime;
        private string _cost;
        #endregion

        #region Properties

        public bool IsRunning
        {
            get => _isRunning;
            set => SetProperty(ref _isRunning, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public IDictionary<string, string> Tags
        {
            get => _tags;
            set => SetProperty(ref _tags, value);
        }
        public string PublicIpAddress
        {
            get => _publicIpAddress;
            set => SetProperty(ref _publicIpAddress, value);
        }

        public string State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        public string StateReason
        {
            get => _stateReason;
            set => SetProperty(ref _stateReason, value);
        }

        public string VpcId
        {
            get => _vpcId;
            set => SetProperty(ref _vpcId, value);
        }

        public DateTime LaunchTime
        {
            get => _launchTime;
            set => SetProperty(ref _launchTime, value);
        }
        public string Cost
        {
            get => _cost;
            set => SetProperty(ref _cost, value);
        }

        #region Events

        #endregion

        #endregion
    }
}

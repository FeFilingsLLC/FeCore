using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;

namespace Fe.Core.Interfaces.NeuralNets
{
    public interface INetworkManager : ICollection<INetwork>, INotifyCollectionChanged, INotifyPropertyChanged
    {
        #region Properties
        ICollection<INetwork> Networks { get; }
        #endregion

        #region Events

        #endregion

        #region Methods
        /// <summary>
        /// Add a network
        /// </summary>
        INetwork Add();
        #endregion
    }
}

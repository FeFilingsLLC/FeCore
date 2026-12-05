using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Fe.Core.Interfaces
{
    public interface IUpdateable : INotifyPropertyChanged
    {
        #region Properties
        /// <summary>
        /// Toggle for auto update
        /// </summary>
        bool AutoUpdateOnChange { get; set; }

        /// <summary>
        /// True if changes are pending
        /// </summary>
        bool HasPendingChanges { get; }
        #endregion

        #region Events
        event EventHandler Updating;
        event EventHandler Updated;
        #endregion

        #region Methdos
        /// <summary>
        /// Update this updatable
        ///  object
        /// </summary>
        bool Update();
        #endregion
    }
}

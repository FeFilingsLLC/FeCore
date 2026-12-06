using System;
using System.Collections.Generic;

namespace Fe.Core.Interfaces.Registry
{
    public enum RegValueChangeType
    {
        None = 0,
        Insert = 1,
        Update = 2,
        Remove = 3,
        Rename = 4
    }

    public delegate void RegValueChangedHandler(object sender, RegValueChangedEventArgs args);
    
    public class RegValueChangedEventArgs : EventArgs
    {
        #region Properties
        public string Key { get; private set; } = string.Empty;
        public string NewKey { get; private set; } = string.Empty;
        public string Value { get; private set; } = string.Empty;
        public RegValueChangeType ChangeType { get; private set; }
        #endregion

        #region Constructor
        public RegValueChangedEventArgs(string key, string value, RegValueChangeType changeType) : base()
        {
            Key = key;
            Value = value;
            ChangeType = changeType;
        }

        public RegValueChangedEventArgs(string key, string newKey, string value, RegValueChangeType changeType)
        {
            Key = key;
            NewKey = newKey;
            Value = value;
            ChangeType = changeType;
        }
        #endregion
    }

    public interface IRegistry
    {
        #region Properties

        #endregion

        #region Events
        event RegValueChangedHandler RegValueChanged;
        #endregion

        #region Methods
        /// <summary>
        /// Try to set registry value
        /// </summary>
        bool TrySetValue(string key, string value);

        /// <summary>
        /// Try to get registry value
        /// </summary>
        bool TryGetValue(string key, out string value);

        /// <summary>
        /// Get children for given parent key
        /// </summary>
        IList<string> GetChildren(string parentKey);

        /// <summary>
        /// Return has value for key
        /// </summary>
        bool HasKey(string key);
        
        /// <summary>
        /// Delete a key from the registry
        /// </summary>
        bool Delete(string key);
        #endregion
    }
}

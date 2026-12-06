using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces
{
    /// <summary>
    /// Serializable interface
    /// </summary>
    public interface ISerializable
    {
        #region Properties
        /// <summary>
        /// The serialized output
        /// </summary>
        string SerializedOutput { get; }
        #endregion

        #region Methods
        /// <summary>
        /// Deserialize the raw
        ///  representation into
        ///  the current object
        /// </summary>
        bool Deserialize(string input);
        #endregion
    }
}

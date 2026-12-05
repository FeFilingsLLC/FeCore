using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Attributes
{
    public interface ISBAttribute : ICloneable, ISerializable
    {
        #region Properties
        Type DataType { get; }
        string Key { get; }
        object Value { get; }
        #endregion
    }
}

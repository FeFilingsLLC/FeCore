using Fe.Core.Interfaces;
using System;

namespace Fe.Data.Interfaces
{
    public interface IDataObject : ISerializable
    {
        #region Properties
        Type DataType { get; }
        ISerializable Value { get; }
        DateTime CreationDate { get; }
        #endregion
    }
}

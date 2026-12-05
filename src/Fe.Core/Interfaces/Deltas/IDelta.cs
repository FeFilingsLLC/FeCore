using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Deltas
{
    public interface IDelta<T> : ISerializable
        where T : class, ISerializable
    {
        #region Properties
        T Old { get; }
        T New { get; }
        T Operand { get; }
        #endregion
    }
}

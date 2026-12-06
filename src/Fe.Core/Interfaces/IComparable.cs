using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces
{
    public interface IComparable<T>
    {
        #region Properties
        double Value { get; }
        #endregion

        #region Methods
        bool IsGreaterThan(IComparable<T> other);
        #endregion
    }
}

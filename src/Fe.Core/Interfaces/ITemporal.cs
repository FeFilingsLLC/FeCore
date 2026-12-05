using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces
{
    public interface ITemporal
    {
        #region Properties
        DateTime TimeStamp { get; }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces
{
    public interface IUnique
    {
        #region Properties
        /// <summary>
        /// Represents the Low-Level
        ///  Identification. This must
        ///  be unique between seperate
        ///  instances of the same
        ///  abstract object
        /// </summary>
        string LLID { get; }
        #endregion

    }
}

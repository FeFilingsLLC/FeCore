using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core
{
    public abstract class UniqueBase : IUnique
    {
        #region Properties
        /// <summary>
        /// Low-level ID
        ///  No other object
        ///  should ever have
        ///  an ID that matches
        ///  this
        /// </summary>
        private string _llid = Guid.NewGuid().ToString();
        public string LLID => _llid;
        #endregion
    }
}

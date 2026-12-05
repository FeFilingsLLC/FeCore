using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.FileManager
{
    public interface IFileDelta
    {
        #region Properties
        IManagedFile Left { get; }
        IManagedFile Right { get; }
        bool Equal { get; }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.FileManager
{
    public interface IManagedFile : IIdentifiable
    {
        #region Properties
        string RelativePath { get; }
        DateTime Currency { get; }
        long Size { get; }
        string Checksum { get; }
        #endregion
    }
}

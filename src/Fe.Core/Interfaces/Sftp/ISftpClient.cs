using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Fe.Core.Interfaces.Sftp
{
    public interface ISftpClient : IDisposable
    {
        #region Properties

        #endregion

        #region Methods
        bool Send(byte[] data);
        bool Send(Stream stream);
        bool Send(string filePath);
        bool Get(string filePath, out object res);
        #endregion
    }
}

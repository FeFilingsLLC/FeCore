using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.Core.Interfaces.FileManager
{
    public interface IRepository : IIdentifiable
    {
        #region Properties
        IList<IManagedFile> AvailableFiles { get; }
        bool Locked { get; }
        Uri ConnectionUri { get; }
        #endregion

        #region Methods
        Task<bool> Push(IManagedFile file);
        Task<bool> Push(IList<IManagedFile> files);
        Task<IManagedFile> Pull(string fileId);
        Task<IList<IManagedFile>> Pull(IList<string> fileIds);
        bool Lock();
        bool Unlock();
        #endregion
    }
}

using Fe.Core.IO;
using Fe.Core.Operation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.Core.Interfaces.FileManager
{
    public interface IFileManager : IIdentifiable
    {
        #region Properties
        IList<IRepository> Repositories { get; }
        #endregion

        #region Methods
        Task<Result<IFileDelta>> Compare(IManagedFile left, IManagedFile right);
        Task<Result<IDictionary<string, IFileDelta>>> Compare(IRepository left, IRepository right);
        Task<Result<IList<IFileDelta>>> Push(IRepository source, IRepository target, IList<IManagedFile> files);
        Task<Result<IList<IManagedFile>>> Pull(IRepository source, IRepository target, IList<IManagedFile> files);
        #endregion
    }
}

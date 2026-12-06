using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.FileManager;
using Fe.Core.Operation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.FileManager
{
    internal class FileManager : IdentifiableBase, IFileManager
    {
        #region Members
        private IDictionary<string, IRepository> _repositories = new Dictionary<string, IRepository>();
        #endregion

        #region Properties
        public IList<IRepository> Repositories => _repositories.Values.ToList();
        #endregion

        #region Constructors
        internal FileManager()
        {
            var instances = ClassRegistry.GetAllInstances<IRepository>();

            foreach (var repo in instances)
                _repositories.Add(repo.Identifier, repo);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Compare two files and return a delta
        /// </summary>
        public Task<Result<IFileDelta>> Compare(IManagedFile left, IManagedFile right)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Compare two repositories and return a dictionary of file deltas
        ///  keyed by file id
        /// </summary>
        public Task<Result<IDictionary<string, IFileDelta>>> Compare(IRepository left, IRepository right)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Pull files from source repository to target repository
        /// </summary>
        public Task<Result<IList<IManagedFile>>> Pull(IRepository source, IRepository target, IList<IManagedFile> files)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Push files from source repository to target repository
        /// </summary>
        public Task<Result<IList<IFileDelta>>> Push(IRepository source, IRepository target, IList<IManagedFile> files)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

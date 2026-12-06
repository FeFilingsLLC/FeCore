using Fe.Core;
using Fe.Core.Interfaces.FileManager;
using Fe.Core.Interfaces.Platform;
using Fe.Core.Platform;
using Fe.Core.Registry;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.FileSystemRepository
{
    public class FileSystemRepository : IdentifiableBase, IRepository
    {
        #region Constants
        public const string REPOSITORY_LOCATION_KEY = "Fe.FileSystemRepository.Location";
        const string DEFAULT_REPO_PATH_WINDOWS = @"file:///C:/Users/Public/Documents/Repo/";
        const string DEFAULT_REPO_PATH_LINUX = @"file:///data/filesystemrepo/";
        #endregion

        #region Members
        private Uri _connectionUri = null;
        #endregion

        #region Properties
        public IList<IManagedFile> AvailableFiles => throw new NotImplementedException();

        public bool Locked => throw new NotImplementedException();

        public Uri ConnectionUri => _connectionUri;
        #endregion

        #region Constructor
        public FileSystemRepository()
        {
            LoadRepoLocation();
        }
        #endregion

        #region Methods
        private void LoadRepoLocation()
        {
            try
            {
                if(!GlobalRegistry.TryGetValue(REPOSITORY_LOCATION_KEY, out string repoLocation))
                    Logging.Warn($"No repository location found in registry at key '{REPOSITORY_LOCATION_KEY}'. Using default location.");

                if (string.IsNullOrWhiteSpace(repoLocation))
                {
                    if (PlatformInfo.Platform == PlatformOS.Windows)
                        repoLocation = DEFAULT_REPO_PATH_WINDOWS;
                    else
                        repoLocation = DEFAULT_REPO_PATH_LINUX;

                    if (!GlobalRegistry.TrySetValue(REPOSITORY_LOCATION_KEY, repoLocation))
                        Logging.Warn($"Failed to save default repository location '{repoLocation}' to registry at key '{REPOSITORY_LOCATION_KEY}'.");
                }

                _connectionUri = new Uri(repoLocation);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to load repository location from registry.", exc);
            }
        }
        public bool Lock()
        {
            throw new NotImplementedException();
        }

        public Task<IManagedFile> Pull(string fileId)
        {
            throw new NotImplementedException();
        }

        public Task<IList<IManagedFile>> Pull(IList<string> fileIds)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Push(IManagedFile file)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Push(IList<IManagedFile> files)
        {
            throw new NotImplementedException();
        }

        public bool Unlock()
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

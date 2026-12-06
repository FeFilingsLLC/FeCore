using Fe.Core;
using Fe.Core.Interfaces.FileSystem;
using Fe.Core.Interfaces.Platform;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime;
using System.Text;

namespace Fe.Linux
{
    public class LinuxFileSystem : IFileSystem
    {
        #region Properties
        public PlatformOS Platform => PlatformOS.Linux;

        public string PublicDocuments => @"/rt/pubDocs/";

        public string LocalAppData => @"/rt/appData/";

        public string TempFolder => @"/rt/temp/";

        public string Desktop => @"/rt/desktop/";

        public string Root => @"/rt/";

        public string Executables => @"/rt/bin/";
        #endregion

        #region Events
        public event FileSystemChangedHandler FileSystemChanged;
        #endregion

        #region Methods
        public bool CheckExistingDirectory(CommonDir parentDir, string relPath, bool throwIfNotExist)
        {
            string subDir = getSubDir(parentDir);

            string path = Path.Combine(subDir, relPath);

            if (Directory.Exists(path))
                return true;

            if (!throwIfNotExist)
                return false;

            throw new Exception("Directory not found");
        }

        public bool DeleteDirectory(CommonDir parentDir, string relPath, bool throwOnNotExist)
        {
            string subDir = getSubDir(parentDir);

            string path = Path.Combine(subDir, relPath);

            if (!CheckExistingDirectory(parentDir, relPath, throwOnNotExist))
                return false;

            try
            {
                Directory.Delete(path, true);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to delete directory [{path}]: {exc.Message}");

                return false;
            }

            return true;
        }

        public bool MoveDirectory(CommonDir parentDir, string relPath, string newRelPath, bool throwOnNotExist)
        {
            string subDir = getSubDir(parentDir);

            string path = Path.Combine(subDir, relPath);
            string newPath = Path.Combine(subDir, newRelPath);

            if (!CheckExistingDirectory(parentDir, relPath, throwOnNotExist))
                return false;

            try
            {
                Directory.Move(path, newPath);

                FileSystemChanged?.Invoke(this,
                    new FileSystemChangedEventArgs(this,
                        FileSystemChangeType.RenameDir,
                        subDir,
                        newPath)
                    );
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to move directory [{path}]: {exc.Message}");

                return false;
            }

            return true;
        }

        private string getSubDir(CommonDir parentDir)
        {
            switch (parentDir)
            {
                case CommonDir.Desktop: return Desktop;
                case CommonDir.Root: return Root;
                case CommonDir.Executables: return Executables;
                case CommonDir.LocalAppData: return LocalAppData;
                case CommonDir.TempFolder: return TempFolder;
                case CommonDir.PublicDocuments: return PublicDocuments;
                default: throw new Exception($"Unknown directory option: {parentDir}");
            }
        }
        #endregion
    }
}

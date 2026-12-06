using Fe.Core.Interfaces.FileSystem;
using Fe.Core.Interfaces.Platform;
using Fe.Core;
using MMCP = Microsoft.Maui.Controls.PlatformConfiguration;
using Android.Content;

namespace Fe.MauiLib.Android
{
    public class AndroidFileSystem : Core.Interfaces.FileSystem.IFileSystem
    {
        #region Constants
        const string PUBLIC_DOCUMENTS_FOLDER_NAME = "docs";
        const string LOCAL_APP_DATA_FOLDER_NAME = "appdata";
        const string TEMP_FOLDER_NAME = "temp";
        const string DESKTOP_FOLDER_NAME = "desktop";
        const string ROOT_FOLDER_NAME = "root";
        #endregion

        #region Members
        IDictionary<CommonDir, string> _mappedDirectories;
        #endregion

        #region Properties
        public PlatformOS Platform => PlatformOS.Android;

        public string PublicDocuments { get; }

        public string LocalAppData { get; }

        public string TempFolder { get; }

        public string Desktop { get; }

        public string Root { get; }

        public string Executables { get; }
        #endregion

        #region Events
        public event FileSystemChangedHandler FileSystemChanged;
        #endregion

        #region Constructor
        public AndroidFileSystem()
        {
            var currentContext = Microsoft.Maui.ApplicationModel.Platform.AppContext;
            string appDataDir = currentContext.FilesDir.Path;

            PublicDocuments = Path.Combine(appDataDir, PUBLIC_DOCUMENTS_FOLDER_NAME);
            LocalAppData = Path.Combine(appDataDir, LOCAL_APP_DATA_FOLDER_NAME);
            TempFolder = Path.Combine(appDataDir, TEMP_FOLDER_NAME);
            Desktop = Path.Combine(appDataDir, DESKTOP_FOLDER_NAME);
            Root = Path.Combine(appDataDir, ROOT_FOLDER_NAME);
            Executables = Path.Combine(appDataDir);

            _mappedDirectories = new Dictionary<CommonDir, string>()
            {
                { CommonDir.PublicDocuments, PublicDocuments },
                { CommonDir.LocalAppData, LocalAppData },
                { CommonDir.TempFolder, TempFolder },
                { CommonDir.Desktop, Desktop },
                { CommonDir.Root, Root },
                { CommonDir.Executables, Executables }
            };
        }
        #endregion

        #region Methods
        /// <summary>
        /// Check to see if a directory exists
        /// </summary>
        public bool CheckExistingDirectory(CommonDir parentDir, string relPath, bool throwIfNotExist)
        {
            string fullPath = Path.Combine(_mappedDirectories[parentDir], relPath);

            bool exists = Directory.Exists(fullPath);

            if (throwIfNotExist && !exists)
                throw new Exception($"Directory does not exist: {fullPath}");

            return exists;
        }

        public bool DeleteDirectory(CommonDir parentDir, string relPath, bool throwOnNotExist)
        {
            string fullPath = Path.Combine(_mappedDirectories[parentDir], relPath);

            try
            {
                Directory.Delete(fullPath, true);
            }
            catch (DirectoryNotFoundException dnfExc)
            {
                if (throwOnNotExist)
                    throw dnfExc;
            }
            catch (IOException ioExc)
            {
                Logging.Warn($"Error accessing directory {fullPath} for deletetion: {ioExc.Message}");
                return false;
            }
            catch (Exception exExc)
            {
                Logging.Error($"Failed deleting directory: {fullPath}", exExc);
                return false;
            }

            return true;
        }

        public bool RenameDirectory(CommonDir parentDir, string relPath, string newRelPath, bool throwOnNotExist)
        {
            throw new NotImplementedException();
        }

        public bool MoveDirectory(CommonDir parentDir, string relPath, string newRelPath, bool throwOnNotExist)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

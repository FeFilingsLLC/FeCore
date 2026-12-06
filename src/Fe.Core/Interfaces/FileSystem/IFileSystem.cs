using Fe.Core.Interfaces.Platform;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.FileSystem
{
    /// <summary>
    /// Common directory
    ///  enumeration
    /// </summary>
    public enum CommonDir
    {
        PublicDocuments,
        LocalAppData,
        TempFolder,
        Desktop,
        Root,
        Executables
    }

    /// <summary>
    /// File system changed
    ///  event args
    /// </summary>
    public class FileSystemChangedEventArgs
    {
        #region Properties
        public FileSystemChangeType ChangeType { get; }
        public string OldDirectoryName { get; }
        public string NewDirectoryName { get; }
        DateTime TimeStamp { get; }
        #endregion

        #region Constructor
        /// <summary>
        /// Construct a file system
        ///  changed class
        /// </summary>
        public FileSystemChangedEventArgs(object sender,
            FileSystemChangeType changeType,
            string oldDirName = null,
            string newDirName = null)
        {
            TimeStamp = DateTime.Now;
            NewDirectoryName = newDirName;
            OldDirectoryName= oldDirName;
            ChangeType = changeType;
        }
        #endregion
    }

    /// <summary>
    /// Folder change type
    /// </summary>
    public enum FileSystemChangeType
    {
        AddDir,
        DeleteDir,
        RenameDir
    }

    /// <summary>
    /// File system changed event handler
    /// </summary>
    public delegate void FileSystemChangedHandler(object sender, FileSystemChangedEventArgs args);

    /// <summary>
    /// File system type
    /// </summary>
    public interface IFileSystem
    {
        #region Properties
        PlatformOS Platform { get; }
        string PublicDocuments { get; }
        string LocalAppData { get; }
        string TempFolder { get; }
        string Desktop { get; }
        string Root { get; }
        string Executables { get; }
        #endregion

        #region Events
        /// <summary>
        /// File system changed event
        /// </summary>
        event FileSystemChangedHandler FileSystemChanged;
        #endregion

        #region Methods
        /// <summary>
        /// Check to see if a directory exists
        /// </summary>
        bool CheckExistingDirectory(CommonDir parentDir, string relPath, bool throwIfNotExist);

        /// <summary>
        /// Delete a directory
        /// </summary>
        bool DeleteDirectory(CommonDir parentDir, string relPath, bool throwOnNotExist);

        /// <summary>
        /// Rename a directory
        /// </summary>
        bool MoveDirectory(CommonDir parentDir, string relPath, string newRelPath, bool throwOnNotExist);
        #endregion
    }
}

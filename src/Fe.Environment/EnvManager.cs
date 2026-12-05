using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.FileSystem;
using Fe.Core.Registry;
using System;
using System.IO;
using System.Reflection;

namespace Fe.Environment
{
    public class EnvManager
    {
        #region Members
        private EnvSettings _settings = null;
        private static EnvManager _instance = null;
        #endregion

        #region Properties

        #endregion

        #region Constructor
        public static EnvManager GetManager(EnvSettings settings = null)
        {
            if (_instance == null)
                _instance = new EnvManager(settings);

            return _instance;
        }
        /// <summary>
        /// Private constructor
        /// </summary>
        private EnvManager(EnvSettings settings = null)
        {
            _settings = settings ?? EnvSettings.Create();
        }
        #endregion

        #region Methods
        public bool Setup()
        {
            bool success = true;

// For assistance with debugging
#if DEBUG
            // Get the file system
            IFileSystem fs = ClassRegistry.GetStaticInstance<IFileSystem>();

            // Print directories
            Logging.Info($"Platform         : {fs.Platform}");
            Logging.Info($"Public Documents : {fs.PublicDocuments}");
            Logging.Info($"Temp             : {fs.TempFolder}");
            Logging.Info($"Root             : {fs.Root}");
            Logging.Info($"Desktop          : {fs.Desktop}");
            Logging.Info($"Local App Data   : {fs.LocalAppData}");
            Logging.Info($"Executables      : {fs.Executables}");
#endif

            // Set all registry values
            success = success && SetRegistryValues();

            return success;
        }

        /// <summary>
        /// Set registry values using
        ///  the provided settings
        /// </summary>
        /// <returns></returns>
        private bool SetRegistryValues()
        {
            try
            {
                // Set registry values here
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to set registry value: {exc.Message}");

                return false;
            }

            return true;
        }
        #endregion
    }
}

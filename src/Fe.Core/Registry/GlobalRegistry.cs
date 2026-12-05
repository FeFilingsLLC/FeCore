using Fe.Core.Interfaces.Registry;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Registry
{
    public static class GlobalRegistry
    {
        #region Constants
        const string LOADING_REGISTRY_MSG = "Loading registry implementation";
        const string LOADING_REGISTRY_FAILED_MSG = "Failed to load registry";

        public const string DB_PATH = "Fe.Engine.Data.DB_PATH";
        #endregion

        #region Members
        /// <summary>
        /// The loaded registry
        /// </summary>
        private static IRegistry _reg;
        #endregion

        #region Properties
        public static bool IsAvailable 
        { 
            get
            {
                if (_reg == null)
                    TryLoadReg();

                return _reg != null;
            } 
        }
        #endregion

        #region Methods
        /// <summary>
        /// Attempt to grab value for key
        ///  from loaded registry
        /// </summary>
        public static bool TryGetValue(string key, out string value)
        {
            value = null;

            if (!IsAvailable)
                return false;

            return _reg.TryGetValue(key, out value);
        }

        public static bool TryGetValue(string key, out string value, string defaultValue, bool setIfNotExists = false)
        {
            value = null;

            if (!IsAvailable)
                return false;

            if (_reg.TryGetValue(key, out value))
                return true;

            value = defaultValue;

            if (setIfNotExists)
                _reg.TrySetValue(key, defaultValue);

            return false;
        }

        /// <summary>
        /// Attempt to set a value for key
        ///  in loaded registry
        /// </summary>
        public static bool TrySetValue(string key, string value)
        {
            if (!IsAvailable)
                return false;

            return _reg.TrySetValue(key, value);
        }

        /// <summary>
        /// Attempt to load the registry
        /// </summary>
        private static void TryLoadReg()
        {
            Logging.Verbose(LOADING_REGISTRY_MSG);

            _reg = ClassFactory.ClassRegistry.GetStaticInstance<IRegistry>();

            if (_reg == null)
                Logging.Error(LOADING_REGISTRY_FAILED_MSG);
        }
        #endregion
    }
}

using Fe.Core;
using Fe.Core.ClassFactory;
using System;

namespace Fe.Environment
{
    public class EnvSettings
    {
        #region Members

        #endregion

        #region Properties
        /// <summary>
        /// Location of sb_data.db
        /// </summary>
        public string SBDatabaseFullPath { get; set; } = string.Empty;

        /// <summary>
        /// TCP Address for SBEngine
        ///  RPC service
        /// </summary>
        public string SBEngineRPCAddress { get; set; } = string.Empty;

        /// <summary>
        /// Port number for SBEngine
        ///  RPC service
        /// </summary>
        public string SBEngineRPCPort { get; set; } = string.Empty;

        /// <summary>
        /// Deploy the database flag
        /// </summary>
        public bool DeploySBDatabase { get; set; } = false;
        #endregion

        #region Constructor
        private EnvSettings() { }
        #endregion

        #region Methods
        /// <summary>
        /// Create default settings
        /// </summary>
        /// <returns></returns>
        public static EnvSettings Create()
        {
            return new EnvSettings();
        }

        /// <summary>
        /// Set the database path
        ///  for sb_data.db
        /// </summary>
        public EnvSettings SetDatabasePath(string path)
        {
            SBDatabaseFullPath = path;

            return this;
        }

        public EnvSettings SetESEngineServiceAddress(string address, string port)
        {
            SBEngineRPCAddress = address;
            SBEngineRPCPort = port;

            return this;
        }

        public EnvSettings SetDeployDatabase(bool deploy = true)
        {
            DeploySBDatabase = deploy;

            return this;
        }
        #endregion
    }
}

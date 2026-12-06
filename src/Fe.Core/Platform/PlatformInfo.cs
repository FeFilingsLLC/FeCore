using Fe.Core.Interfaces.Platform;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Platform
{
    /// <summary>
    /// Provide information
    ///  about the current platform
    /// </summary>
    public static class PlatformInfo
    {
        #region Properties
        /// <summary>
        /// Get the current OS
        /// </summary>
        public static PlatformOS Platform
        {
            get
            {
                switch(Environment.OSVersion.Platform)
                {
                    case PlatformID.Win32NT:
                        return PlatformOS.Windows;
                    case PlatformID.Unix:
                        return PlatformOS.Linux;
                    case PlatformID.MacOSX:
                        return PlatformOS.Mac;
                    default:
                        return PlatformOS.Unknown;
                }
            }
        }

        /// <summary>
        /// Is 64 bit OS flag
        /// </summary>
        public static bool Is64Bit
        {
            get
            {
                return Environment.Is64BitOperatingSystem;
            }
        }

        /// <summary>
        /// Processor count
        /// </summary>
        public static int ProcessorCount => Environment.ProcessorCount;
        #endregion
    }
}

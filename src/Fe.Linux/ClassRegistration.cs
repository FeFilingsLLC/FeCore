using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.FileSystem;
using Fe.Core.Interfaces.Registry;
using Fe.Core.Interfaces.Types;
using Fe.Core;
using System;
using System.Collections.Generic;
using System.Text;
using Fe.Core.Interfaces.Logging;

namespace Fe.Linux
{
    public class ClassRegistration
    {
        public static void RegisterLinuxComponents()
        {
            // Logger
            ClassRegistry.RegisterSingleton<ILogger>(typeof(LinuxLogger));

            // Registry
            ClassRegistry.RegisterSingleton<IRegistry>(typeof(LinuxRegistry));

            // File system
            ClassRegistry.RegisterSingleton<IFileSystem>(typeof(LinuxFileSystem));
        }
    }
}

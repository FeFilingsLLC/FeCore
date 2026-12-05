using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.Registry;
using Fe.Core;
using Fe.MauiLib.Windows;
using Fe.Core.Interfaces.Logging;

namespace Fe.MauiLib.Platforms.Windows
{
    public static class ClassRegistration
    {
        public static void RegisterWindowsComponents()
        {
            // Registry
            ClassRegistry.RegisterSingleton<IRegistry>(typeof(WindowsRegistry));

            // File system
            ClassRegistry.RegisterSingleton<IFileSystem>(typeof(WindowsFileSystem));

            // Logger
            ClassRegistry.RegisterSingleton<ILogger>(typeof(WindowsLogger));
        }
    }
}

using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.Logging;
using Fe.Core.Interfaces.Registry;

namespace Fe.MauiLib.Android
{
    internal static class ClassRegistration
    {
        public static void RegisterAndroidComponents()
        {
            // Logger
            ClassRegistry.RegisterSingleton<ILogger>(typeof(AndroidLogger));

            // File system
            ClassRegistry.RegisterSingleton<IFileSystem>(typeof(AndroidFileSystem));

            // Registry
            ClassRegistry.RegisterSingleton<IRegistry>(typeof(AndroidRegistry));


        }
    }
}

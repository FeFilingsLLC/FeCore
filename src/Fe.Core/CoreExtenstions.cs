using System;
using System.IO;
using System.Reflection;

namespace Fe.Core
{
    public static class CoreExtenstions
    {
        /// <summary>
		/// Converts a given DateTime into a Unix timestamp
		/// </summary>
		/// <param name="value">Any DateTime</param>
		/// <returns>The given DateTime in Unix timestamp format</returns>
		public static int ToUnixTimestamp(this DateTime value)
        {
            return (int)Math.Truncate((value.ToUniversalTime().Subtract(new DateTime(1970, 1, 1))).TotalSeconds);
        }

        public static bool DeployResource(this Assembly assembly, string resourceName, string outputPath, bool overwrite = true)
        {
            try
            {
                // Get resources
                string[] resourceNames = assembly.GetManifestResourceNames();
                string dbResource = string.Empty;
                foreach (string fileName in resourceNames)
                {
                    if (fileName.Contains(resourceName))
                    {
                        dbResource = fileName;
                        break;
                    }
                }

                // Failed to find resource stream
                if (string.IsNullOrEmpty(dbResource))
                    throw new Exception($"Failed to acquire resource stream for: {resourceName}, does not exist in assembly: {assembly.FullName}");

                using (Stream resourceStream = assembly.GetManifestResourceStream(dbResource))
                {
                    string dir = Path.GetDirectoryName(outputPath);

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    using (FileStream outputStream = File.OpenWrite(outputPath))
                    {
                        resourceStream.CopyTo(outputStream);

                        outputStream.Flush();
                    }
                }
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to deploy resource: {exc.Message}\n{exc.StackTrace}");

                return false;
            }



            return true;
        }
    }
}

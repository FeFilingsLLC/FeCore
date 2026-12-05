using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Fe.Core.IO
{
    public static class Files
    {
        #region Members

        #endregion

        #region Properties

        #endregion

        #region Methods
        public static bool TrySaveToFile(string path, string content)
        {
            try
            {
                string parentDir = Path.GetDirectoryName(path);

                if (!Directory.Exists(parentDir))
                    Directory.CreateDirectory(parentDir);

                File.WriteAllText(path, content);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to save to file", exc);

                return false;
            }

            return true;
        }

        public static bool TryReadFile(string path, out string fileContent, bool throwOnNotExist=false)
        {
            fileContent = string.Empty;

            try
            {
                bool exists = File.Exists(path);

                if (throwOnNotExist && !exists)
                    throw new Exception($"File {path} does not exist");
                else if (!exists)
                    return false;

                fileContent = File.ReadAllText(path);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to read file", exc);

                return false;
            }

            return true;
        }
        #endregion
    }
}

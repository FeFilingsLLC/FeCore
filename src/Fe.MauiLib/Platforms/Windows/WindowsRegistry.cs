using Fe.Core.Interfaces.Registry;
using Microsoft.Win32;
using Fe.Core;
using System.Reflection;
using System.IO;
using System.Text;

namespace Fe.MauiLib.Windows
{
    public class WindowsRegistry : IRegistry
    {
        #region Constants
        const string PARENT_KEY_PATH = @"HKEY_LOCAL_MACHINE\Software\Ecosystem\";
        const string DEFAULT_REG_FILE_NAME = @"default_win_reg.reg";
        #endregion

        #region Members
        private IDictionary<string, string> _cachedRegistry;
        #endregion

        #region Properties

        #endregion

        #region Events
        public event RegValueChangedHandler RegValueChanged;
        #endregion

        #region Constructor
        public WindowsRegistry()
        {
            try
            {
                ReadDefaultCache();
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to read default registry cache", exc);
            }
        }
        #endregion

        #region Methods
        private void ReadDefaultCache()
        {
            // We only need the keys,
            //  but parse the windows
            //  .reg file anyway
            Assembly assembly = typeof(WindowsRegistry).Assembly;
            var names = assembly.GetManifestResourceNames();
            Stream resourceStream = null;

            foreach (var name in names)
            {
                if (name.Contains(DEFAULT_REG_FILE_NAME))
                {
                    resourceStream = assembly.GetManifestResourceStream(name);
                    break;
                }
            }

            if (resourceStream == null)
            {
                Logging.Warn("Unable to process internal default registry keys");

                return;
            }

            string doc = null;
            using (StreamReader reader = new StreamReader(resourceStream, Encoding.UTF8))
                doc = reader.ReadToEnd();

            if (doc == null)
            {
                Logging.Warn("No content in internal default registry key");

                return;
            }

            string[] lines = doc.Split([Environment.NewLine], StringSplitOptions.None);

            foreach (string line in lines)
            {
                string[] parts = line.Split("=");

                if (parts.Length != 2)
                    continue;

                string key = parts[0];
                string value = parts[1];

                if (string.IsNullOrEmpty(key))
                    continue;

                _cachedRegistry[key] = value;
            }
        }

        public bool HasKey(string key)
        {
            return Registry.GetValue(PARENT_KEY_PATH, key, null) != null;
        }

        public bool TryGetValue(string key, out string value)
        {
            value = null;

            try
            {
                _cachedRegistry[key] = value;

                object res = Registry.GetValue(PARENT_KEY_PATH, key, null);

                if (res != null)
                    value = res.ToString();

            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to retrieve value for key: {key}", exc);
            }

            return value != null;
        }

        public bool TrySetValue(string key, string value)
        {
            try
            {
                _cachedRegistry[key] = value;

                Registry.SetValue(PARENT_KEY_PATH, key, value);

                RegValueChanged?.Invoke(this, new RegValueChangedEventArgs(key, value, RegValueChangeType.Update));
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to set value for key: {key}", exc);

                return false;
            }

            return true;
        }

        public IList<string> GetChildren(string parentKey)
        {
            IList<string> children = new List<string>();
            foreach (string child in _cachedRegistry.Keys)
            {
                string trimmed = child.Replace(parentKey, "");

                if (!trimmed.Equals(child))             // Isn't a child of the parent
                    if (!string.IsNullOrEmpty(trimmed)) // Is the parent
                        if (!trimmed.Contains('\\'))    // Is not a subnode of a child
                            children.Add(trimmed);      // Add to children
            }

            return children;
        }

        public bool Delete(string key)
        {
            try
            {
                _cachedRegistry.Remove(key);

                Registry.LocalMachine.OpenSubKey("Software\\Ecosystem", true)?.DeleteValue(key, false);

                RegValueChanged?.Invoke(this, new RegValueChangedEventArgs(key, null, RegValueChangeType.Remove));
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to delete key: {key}", exc);
                return false;
            }
            return true;
        }
        #endregion
    }
}

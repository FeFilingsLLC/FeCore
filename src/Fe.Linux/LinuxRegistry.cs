using Fe.Core;
using Fe.Core.Interfaces.Registry;
using Fe.Core.IO;
using Fe.Proto.Config;
using System;
using System.Collections.Generic;
using System.IO;

namespace Fe.Linux
{
    public class LinuxRegistry : IRegistry
    {
        #region Constants
        private const string CONFIG_FILE_NAME = "LinuxRegistry.cfg";
        private const string CONFIG_FILE_SUB_FOLDER = "/data/reg/";
        #endregion

        #region Members
        private static readonly Dictionary<string, string> _defaultRegistry = new Dictionary<string, string>()
        {
            { "Default", "Value" }
        };

        private static IDictionary<string, string> _reg = new Dictionary<string, string>();

        public event RegValueChangedHandler RegValueChanged;
        #endregion

        #region Properties
        private static string ConfigFileLocation
        {
            get
            {
                try
                {
                    string fullPath = Path.Combine(CONFIG_FILE_SUB_FOLDER, CONFIG_FILE_NAME);

                    if (!Directory.Exists(CONFIG_FILE_SUB_FOLDER))
                        Directory.CreateDirectory(CONFIG_FILE_SUB_FOLDER);

                    return fullPath;
                }
                catch (Exception exc)
                {
                    Logging.Warn("Unable to retrieve the config file location", exc);

                    return string.Empty;
                }
            }
        }
        #endregion

        #region Constructor
        public LinuxRegistry()
        {
            if (!LoadConfigFromFile())
                InitializeRegistryFromDefaults();
        }
        #endregion

        #region Methods
        private bool SaveConfigToFile(IDictionary<string, string> config)
        {
            try
            {
                Configuration cfg = new Configuration();

                foreach (var kvp in config)
                {
                    ConfigPair configPair = new ConfigPair()
                    {
                        Key = kvp.Key,
                        Value = kvp.Value
                    };

                    cfg.Pairs.Add(configPair);
                }

                if (!Files.TrySaveToFile(ConfigFileLocation, cfg.ToString()))
                    throw new Exception("Unable to save config file");
            }
            catch (Exception exc)
            {
                Logging.Warn("Exception while saving to config file", exc);

                return false;
            }

            return true;
        }

        private void InitializeRegistryFromDefaults()
        {
            foreach (var kvp in _defaultRegistry)
                _reg.Add(kvp);

            if (!SaveConfigToFile(_reg))
                Logging.Error("Defaults are set but notsaved to configuration file");
        }

        private bool LoadConfigFromFile()
        {
            try
            {
                // Attempt to read the config file
                //  Return success if defaults are loaded
                if (!Files.TryReadFile(ConfigFileLocation, out string fileContent))
                {
                    InitializeRegistryFromDefaults();

                    return true;
                }

                Configuration cfg = Configuration.Parser.ParseJson(fileContent);

                foreach (var pair in cfg.Pairs)
                    _reg[pair.Key] = pair.Value;
            }
            catch (Exception exc)
            {
                Logging.Warn($"Exception while loading from config file", exc);

                return false;
            }

            return true;
        }

        #region IRegistry
        public bool HasKey(string key)
        {
            return _reg.ContainsKey(key);
        }

        public bool TryGetValue(string key, out string value)
        {
            return _reg.TryGetValue(key, out value);
        }

        public bool TrySetValue(string key, string value)
        {
            _reg[key] = value;

            try
            {
                SaveConfigToFile(_reg);

                RegValueChanged?.Invoke(this, new RegValueChangedEventArgs(key, value, RegValueChangeType.Update));
            }
            catch (Exception exc)
            {
                Logging.Warn($"Failed to invoke registry value changed event", exc);
            }

            return true;
        }

        public IList<string> GetChildren(string parentKey)
        {
            List<string> children = new List<string>();
            foreach (var kvp in _reg)
            {
                if (kvp.Key.StartsWith(parentKey + "/"))
                {
                    string childKey = kvp.Key.Substring(parentKey.Length + 1);
                    children.Add(childKey);
                }
            }
            return children;
        }

        public bool Delete(string key)
        {
            try
            {
                if (HasKey(key))
                {
                    _reg.Remove(key);

                    SaveConfigToFile(_reg);

                    RegValueChanged?.Invoke(this, new RegValueChangedEventArgs(key, string.Empty, RegValueChangeType.Remove));
                }
            }
            catch (Exception exc)
            {
                Logging.Warn($"Failed to delete registry key {key}", exc);

                return false;
            }

            return true;
        }
        #endregion

        #endregion
    }
}

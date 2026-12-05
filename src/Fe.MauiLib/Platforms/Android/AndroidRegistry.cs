using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.Registry;
using Fe.Core.IO;
using Fe.Proto.Config;

namespace Fe.MauiLib.Android
{
    public class AndroidRegistry : IRegistry
    {
        #region Constants
        private const string CONFIG_FILE_NAME = "AndroidRegistry.cfg";
        private const string CONFIG_FILE_SUB_FOLDER = "Configuration";
        #endregion

        #region Members
        private static readonly Dictionary<string, string> _defaultRegistry = new Dictionary<string, string>()
        {
            { "ES.Engine.EngineSettings.RPCAddress", "" },
            { "ES.Engine.EngineSettings.RPCPort", "9797" },
            { "ES.Engine.Data.DB_PATH", "C:\\Program Files\\ESEngine\\Data\\es_data.db" }
        };

        private static IDictionary<string, string> _reg = new Dictionary<string, string>();
        #endregion

        #region Properties
        private static string ConfigFileLocation
        {
            get
            {
                try
                {
                    // Get android file system
                    Core.Interfaces.FileSystem.IFileSystem fs = ClassRegistry.GetStaticInstance<Core.Interfaces.FileSystem.IFileSystem>();

                    if (fs == null)
                        throw new Exception("Unable to retrieve file system instance");

                    string fullPath = Path.Combine(fs.LocalAppData,
                                                   CONFIG_FILE_NAME);

                    if (!Directory.Exists(fs.LocalAppData))
                        Directory.CreateDirectory(fs.LocalAppData);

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

        #region Events
        public event RegValueChangedHandler RegValueChanged;
        #endregion

        #region Constructor
        public AndroidRegistry()
        {
            if (!LoadConfigFromFile())
                InitializeRegistryFromDefaults();
        }
        #endregion

        #region Methods
        private bool SaveConfigToDisk(IDictionary<string, string> config)
        {
            try
            {
                Configuration cfg = new Configuration();

                foreach (var kvp in config)
                {
                    ConfigPair configPair = new ConfigPair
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

            if (!SaveConfigToDisk(_reg))
                Logging.Error("Defaults are set but notsaved to configuration file");
        }

        private bool LoadConfigFromFile()
        {
            try
            {
                if (!Files.TryReadFile(ConfigFileLocation, out string fileContent))
                    throw new Exception("Unable to read config file");

                Configuration cfg = Configuration.Parser.ParseJson(fileContent);

                foreach (ConfigPair pair in cfg.Pairs)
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
                SaveConfigToDisk(_reg);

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
            IList<string> children = new List<string>();

            if (parentKey.Equals(""))
            {
                foreach (string key in _reg.Keys)
                    children.Add(key);

                return children;
            }

            foreach (string child in _reg.Keys)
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
            if (!_reg.ContainsKey(key))
                return false;


            try
            {
                _reg.Remove(key);

                SaveConfigToDisk(_reg);

                RegValueChanged?.Invoke(this, new RegValueChangedEventArgs(key, string.Empty, RegValueChangeType.Remove));
            }
            catch (Exception exc)
            {
                Logging.Warn($"Failed to invoke registry value changed event", exc);
            }

            return true;
        }
        #endregion

        #endregion
    }
}

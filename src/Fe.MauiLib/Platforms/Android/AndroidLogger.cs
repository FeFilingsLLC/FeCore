using Android.Util;
using Fe.Core;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Logging;

namespace Fe.MauiLib.Android
{
    public class AndroidLogger : IdentifiableBase, ILogger
    {
        #region Constants
        const string TAG_NAME = "Fe.Android";
        #endregion

        #region Events
        public event LogEntry LogEntered;
        #endregion

        #region Properties
        public LoggingLevel Level { get; set; } = LoggingLevel.Info;

        public bool Enabled { get; set; } = true;
        #endregion

        #region Methods

        #region ILogger
        public void Debug(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Debug) return;

            Log.Debug(TAG_NAME, msg);

            FireLogEntered(LoggingLevel.Debug, msg);
        }

        public void Debug(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Debug) return;

            string entry = $"Exception -> {exc.Message}";

            Log.Debug(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Debug(ISerializable obj)
        {
            if (!Enabled || Level < LoggingLevel.Debug) return;

            string entry = $"Serialized -> {obj.SerializedOutput}";

            Log.Debug(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Debug(string msg, Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Debug) return;

            string entry = $"{msg} | Exception -> {exc}";

            Log.Debug(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Error(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Error) return;

            Log.Error(TAG_NAME, msg);

            FireLogEntered(LoggingLevel.Error, msg);
        }

        public void Error(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Error) return;

            string entry = $"Exception -> {exc.Message}";

            Log.Error(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Error(ISerializable obj)
        {
            if (!Enabled || Level < LoggingLevel.Error) return;

            string entry = $"Serialized -> {obj.SerializedOutput}";

            Log.Error(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Error(string msg, Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Error) return;

            string entry = $"{msg} | Exception -> {exc}";

            Log.Error(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Info(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            Log.Info(TAG_NAME, msg);

            FireLogEntered(LoggingLevel.Info, msg);
        }

        public void Info(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            string entry = $"Exception -> {exc.Message}";
            Log.Info(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Info(ISerializable obj)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            string entry = $"Serialized -> {obj.SerializedOutput}";

            Log.Info(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Info(string msg, Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            string entry = $"{msg} | Exception -> {exc}";

            Log.Info(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Verbose(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Verbose) return;

            Log.Verbose(TAG_NAME, msg);

            FireLogEntered(LoggingLevel.Verbose, msg);
        }

        public void Verbose(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Verbose) return;

            string entry = $"Exception -> {exc.Message}";
            Log.Verbose(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Verbose(ISerializable obj)
        {
            if (!Enabled || Level < LoggingLevel.Verbose) return;

            string entry = $"Serialized -> {obj.SerializedOutput}";

            Log.Verbose(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Verbose(string msg, Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Verbose) return;

            string entry = $"{msg} | Exception -> {exc}";

            Log.Verbose(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Warn(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Warn) return;

            Log.Warn(TAG_NAME, msg);

            FireLogEntered(LoggingLevel.Warn, msg);
        }

        public void Warn(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Warn) return;

            string entry = $"Exception -> {exc.Message}";

            Log.Warn(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        public void Warn(ISerializable obj)
        {
            if (!Enabled || Level < LoggingLevel.Warn) return;

            string entry = $"Serialized -> {obj.SerializedOutput}";

            Log.Warn(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        public void Warn(string msg, Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Warn) return;

            string entry = $"{msg} | Exception -> {exc}";

            Log.Warn(TAG_NAME, entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        private void FireLogEntered(LoggingLevel level, string msg)
        {
            try
            {
                LogEntered?.Invoke(level, msg);
            }
            catch { }
        }
        #endregion

        #endregion
    }
}

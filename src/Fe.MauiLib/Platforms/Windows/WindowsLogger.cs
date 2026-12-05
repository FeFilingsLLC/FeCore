using Fe.Core;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Logging;

namespace Fe.MauiLib.Windows
{
    public class WindowsLogger : IdentifiableBase, ILogger
    {
        #region Events
        public event LogEntry LogEntered;
        #endregion

        #region Properties
        public LoggingLevel Level { get; set; } = LoggingLevel.Info;

        public bool Enabled { get; set; } = true;
        #endregion

        #region Methods
        public void Debug(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            string entry = $"DEBUG | {msg}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Debug(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            string entry = $"DEBUG | {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Debug(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            string entry = $"DEBUG | {obj.SerializedOutput}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Debug(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            string entry = $"DEBUG | {msg} - {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Debug, entry);
        }

        public void Error(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            string entry = $"ERROR | {msg}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Error(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            string entry = $"ERROR | {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Error(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            string entry = $"ERROR | {obj.SerializedOutput}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Error, entry);

        }

        public void Error(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            string entry = $"ERROR | {msg} - {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Error, entry);
        }

        public void Info(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            string entry = $"INFO | {msg}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Info, msg);
        }

        public void Info(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            string entry = $"INFO | {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Info(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Info) return;

            string entry = $"INFO | {obj.SerializedOutput}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Info(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Info) return;

            string entry = $"INFO | {msg} - {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Info, entry);
        }

        public void Verbose(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            string entry = $"VERBOSE | {msg}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Verbose(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            string entry = $"VERBOSE | {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Verbose(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            string entry = $"VERBOSE | {obj.SerializedOutput}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Verbose(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            string entry = $"VERBOSE | {msg} - {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Verbose, entry);
        }

        public void Warn(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            string entry = $"WARN | {msg}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        public void Warn(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            string entry = $"WARN | {exc.Message}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        public void Warn(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            string entry = $"WARN | {obj.SerializedOutput}";

            Console.WriteLine(entry);

            FireLogEntered(LoggingLevel.Warn, entry);
        }

        public void Warn(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            string entry = $"WARN | {msg} - {exc.Message}";

            Console.WriteLine(entry);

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
    }
}

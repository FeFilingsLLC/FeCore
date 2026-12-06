using Fe.Core;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Logging;
using System;

namespace Fe.MachineLearning.UnitTests
{
    public class WindowsLogger : IdentifiableBase, ILogger
    {
        #region Properties
        public LoggingLevel Level { get; set; } = LoggingLevel.Info;

        public bool Enabled { get; set; } = true;
        #endregion

        public void Debug(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            Console.WriteLine($"DEBUG | {msg}");
        }

        public void Debug(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            Console.WriteLine($"DEBUG | {exc.Message}");
        }

        public void Debug(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            Console.WriteLine($"DEBUG | {obj.SerializedOutput}");
        }

        public void Debug(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Debug) return;

            Console.WriteLine($"DEBUG | {msg} - {exc.Message}");
        }

        public void Error(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            Console.WriteLine($"ERROR | {msg}");
        }

        public void Error(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            Console.WriteLine($"ERROR | {exc.Message}");
        }

        public void Error(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            Console.WriteLine($"ERROR | {obj.SerializedOutput}");

        }

        public void Error(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Error) return;

            Console.WriteLine($"ERROR | {msg} - {exc.Message}");

        }

        public void Info(string msg)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            Console.WriteLine($"INFO | {msg}");
        }

        public void Info(Exception exc)
        {
            if (!Enabled || Level < LoggingLevel.Info) return;

            Console.WriteLine($"INFO | {exc.Message}");
        }

        public void Info(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Info) return;

            Console.WriteLine($"INFO | {obj.SerializedOutput}");
        }

        public void Info(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Info) return;

            Console.WriteLine($"INFO | {msg} - {exc.Message}");
        }

        public void Verbose(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            Console.WriteLine($"VERBOSE | {msg}");
        }

        public void Verbose(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            Console.WriteLine($"VERBOSE | {exc.Message}");
        }

        public void Verbose(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            Console.WriteLine($"VERBOSE | {obj.SerializedOutput}");
        }

        public void Verbose(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Verbose) return;

            Console.WriteLine($"VERBOSE | {msg} - {exc.Message}");
        }

        public void Warn(string msg)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            Console.WriteLine($"WARN | {msg}");
        }

        public void Warn(Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            Console.WriteLine($"WARN | {exc.Message}");
        }

        public void Warn(ISerializable obj)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            Console.WriteLine($"WARN | {obj.SerializedOutput}");
        }

        public void Warn(string msg, Exception exc)
        {
            if (!Enabled || Level >= LoggingLevel.Warn) return;

            Console.WriteLine($"WARN | {msg} - {exc.Message}");
        }
    }
}

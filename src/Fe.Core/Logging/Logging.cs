using Fe.Core.ClassFactory;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core
{
    public static class Logging
    {

        #region Members
        private static ILogger _logger;
        #endregion

        #region Properties
        public static LoggingLevel Level { get => Logger.Level; set => Logger.Level = value; }
        public static bool Enabled { get => Logger.Enabled; set => Logger.Enabled = value; }
        public static string Identifier { get => Logger.Identifier; }

        private static ILogger Logger
        {
            get
            {
                if (!TryLoadLogger())
                    throw new Exception("Failed to load logger");

                return _logger;
            }
        }
        #endregion

        #region Methods
        public static void Throw(Exception exc)
        {
            Throw("", exc);
        }

        public static void Throw(string msg, Exception exc)
        {
            Error(msg, exc);

            throw exc;
        }

        public static void Debug(string msg)
        {
            Logger.Debug(msg);
        }

        public static void Debug(Exception exc)
        {
            Logger.Debug(exc);
        }

        public static void Debug(ISerializable obj)
        {
            Logger.Debug(obj);
        }

        public static void Debug(string msg, Exception exc)
        {
            Logger.Debug(msg, exc);
        }

        public static void Error(string msg)
        {
            Logger.Error(msg);
        }

        public static void Error(Exception exc)
        {
            Logger.Error(exc);
        }

        public static void Error(ISerializable obj)
        {
            Logger.Error(obj);
        }

        public static void Error(string msg, Exception exc)
        {
            Logger.Error(msg, exc);
        }

        public static void Info(string msg)
        {
            Logger.Info(msg);
        }

        public static void Info(Exception exc)
        {
            Logger.Info(exc);
        }

        public static void Info(ISerializable obj)
        {
            Logger.Info(obj);
        }

        public static void Info(string msg, Exception exc)
        {
            Logger.Info(msg, exc);
        }

        public static void Verbose(string msg)
        {
            Logger.Verbose(msg);
        }

        public static void Verbose(Exception exc)
        {
            Logger.Verbose(exc);
        }

        public static void Verbose(ISerializable obj)
        {
            Logger.Verbose(obj);
        }

        public static void Verbose(string msg, Exception exc)
        {
            Logger.Verbose(msg, exc);
        }

        public static void Warn(string msg)
        {
            Logger.Warn(msg);
        }

        public static void Warn(Exception exc)
        {
            Logger.Warn(exc);
        }

        public static void Warn(ISerializable obj)
        {
            Logger.Warn(obj);
        }

        public static void Warn(string msg, Exception exc)
        {
            Logger.Warn(msg, exc);
        }

        /// <summary>
        /// Throw exception if no logger
        ///  is a available
        /// </summary>
        /// <exception cref="Exception"></exception>
        private static void CheckLogger()
        {
            if (Logger == null)
                throw new Exception("No logger available");
        }

        /// <summary>
        /// Try to load the logger
        ///  from the class registry
        /// </summary>
        /// <returns></returns>
        private static bool TryLoadLogger()
        {
            if (_logger != null)
                return true;

            try
            {
                _logger = ClassRegistry.GetStaticInstance<ILogger>();

#if DEBUG
                _logger.Level = LoggingLevel.Debug;
#endif
            }
            catch (Exception exc) 
            {
                Console.WriteLine($"Failed to load logger: {exc.Message}");

                return false;
            }

            return true;
        }
        #endregion

    }
}

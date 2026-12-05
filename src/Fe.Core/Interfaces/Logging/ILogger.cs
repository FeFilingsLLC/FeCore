using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Logging
{
    public delegate void LogEntry(LoggingLevel level, string message);
    public enum LoggingLevel
    {
        Debug = 1,
        Verbose = 2,
        Warn = 3,
        Error = 4,
        Info = 5,
        None = 6
    }
    public interface ILogger : IIdentifiable
    {
        #region Properties
        LoggingLevel Level { get; set; }
        bool Enabled { get; set; }
        #endregion

        #region Events
        event LogEntry LogEntered; 
        #endregion

        #region Methods
        void Debug(string msg);
        void Debug(Exception exc);
        void Debug(ISerializable obj);
        void Debug(string msg, Exception exc);

        void Verbose(string msg);
        void Verbose(Exception exc);
        void Verbose(ISerializable obj);
        void Verbose(string msg, Exception exc);

        void Warn(string msg);
        void Warn(Exception exc);
        void Warn(ISerializable obj);
        void Warn(string msg, Exception exc);

        void Error(string msg);
        void Error(Exception exc);
        void Error(ISerializable obj);
        void Error(string msg, Exception exc);

        void Info(string msg);
        void Info(Exception exc);
        void Info(ISerializable obj);
        void Info(string msg, Exception exc);
        #endregion
    }
}

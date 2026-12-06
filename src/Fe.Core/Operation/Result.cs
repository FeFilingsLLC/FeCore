using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Operation
{
    public class Result<T> : IdentifiableBase, IIdentifiable
        where T : class
    {
        #region Properties
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        #endregion

        #region Constructors
        public Result()
        {
            Success = false;
            Message = string.Empty;
            Data = null;
        }
        public Result(bool success, string message, T data)
        {
            Success = success;
            Message = message;
            Data = data;
        }
        #endregion
    }
}

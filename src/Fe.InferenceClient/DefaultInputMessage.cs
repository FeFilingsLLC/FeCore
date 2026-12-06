using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.InferenceClient
{
    public class DefaultInputMessage
    {
        #region Members
        public string Message { get; set; } = "Default message";
        #endregion

        #region Properties

        #endregion

        #region Constructors
        public DefaultInputMessage()
        {
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return Message;
        }
        #endregion
    }
}

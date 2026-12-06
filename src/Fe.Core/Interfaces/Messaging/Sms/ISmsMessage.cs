using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging.Sms
{
    public interface ISmsMessage : IBrokeredMessage
    {
        #region Properties
        DateTime Timestamp { get; }
        #endregion

        #region Methods

        #endregion
    }
}

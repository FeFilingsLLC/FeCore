using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging
{
    public interface IBrokeredMessage : ISerializable
    {
        #region Properties
        ISerializable Message { get; }
        string Recipient { get; }
        string Sender { get; }
        #endregion
    }
}

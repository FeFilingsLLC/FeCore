using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Messaging;
using Fe.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Messaging
{
    public abstract class BrokeredMessageBase : SerializableBase, IBrokeredMessage
    {
        #region Properties
        public ISerializable Message { get; protected set; } = null;

        public string Recipient { get; protected set; } = null;
        public string Sender { get; protected set; } = null;
        #endregion

        #region Methods

        #endregion
    }
}

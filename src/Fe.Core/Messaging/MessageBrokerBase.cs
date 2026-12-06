using Fe.Core.Interfaces.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.Core.Messaging
{
    public abstract class MessageBrokerBase : UniqueBase, IMessageBroker
    {
        #region Properties
        public string DestinationUri { get; private set; } = string.Empty;
        #endregion

        #region Constructor
        public MessageBrokerBase(string destinationUri)
        {
            DestinationUri = destinationUri;
        }
        #endregion

        #region Methods
        public async Task<IDictionary<string, IList<IBrokeredMessage>>> GetMessageCache(DateTime startTime, DateTime endTime, int maxCount)
        {
            try
            {
                return await _getMessageCache(startTime, endTime, maxCount);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to get message cache", exc);
            }

            return new Dictionary<string, IList<IBrokeredMessage>>();
        }

        public async Task<bool> SendMessage(string message)
        {
            try
            {
                return await _sendMessage(message);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to send message", exc);

                return false;
            }
        }
        #endregion

        #region Abstract
        protected abstract Task<bool> _sendMessage(string message);
        protected abstract Task<IDictionary<string, IList<IBrokeredMessage>>> _getMessageCache(DateTime startTime, DateTime endTime, int maxCount);
        #endregion
    }
}

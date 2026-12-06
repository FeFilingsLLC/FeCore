using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.Core.Interfaces.Messaging
{
    public interface IMessageBroker : IUnique
    {
        #region Properties
        string DestinationUri { get; }
        #endregion

        #region Methods
        /// <summary>
        /// Send a message to the specified destination.
        /// </summary>
        Task<bool> SendMessage(string message);

        /// <summary>
        /// Get the message cache for a specific time range.
        /// </summary>
        Task<IDictionary<string, IList<IBrokeredMessage>>> GetMessageCache(DateTime startTime, DateTime endTime, int maxCount);
        #endregion
    }
}

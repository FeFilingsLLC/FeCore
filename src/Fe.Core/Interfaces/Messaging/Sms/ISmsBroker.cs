using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Fe.Core.Interfaces.Messaging.Sms
{
    public interface ISmsBroker : IMessageBroker
    {
        #region Properties

        #endregion

        #region Methods
        /// <summary>
        /// Send an SMS message to the specified recipient.
        /// </summary>
        Task SendSmsAsync(string message);

        /// <summary>
        /// Read SMS messages from the device.
        /// </summary>
        Task<IDictionary<string, ISmsHistory>> ReadSmsAsync(string recipient);
        #endregion
    }
}

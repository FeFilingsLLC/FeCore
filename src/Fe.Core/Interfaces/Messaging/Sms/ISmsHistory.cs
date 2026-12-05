using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging.Sms
{
    public interface ISmsHistory : IList<ISmsMessage>
    {
        IEnumerable<string> Participants { get; }
    }
}

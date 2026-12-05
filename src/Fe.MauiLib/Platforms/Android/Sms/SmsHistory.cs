using Fe.Core.Interfaces.Messaging.Sms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.MauiLib.Platforms.Android.Sms
{
    public class SmsHistory : List<ISmsMessage>, ISmsHistory
    {
        private IList<string> _cachedParts = null;
        public IEnumerable<string> Participants
        {
            get
            {
                if (_cachedParts != null)
                    return _cachedParts;

                _cachedParts = new List<string>();

                foreach (var message in this)
                {
                    if (!_cachedParts.Contains(message.Recipient))
                        _cachedParts.Add(message.Recipient);
                }

                return _cachedParts;
            }
        }
    }
}

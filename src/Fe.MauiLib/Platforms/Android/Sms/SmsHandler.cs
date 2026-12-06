using Fe.Core;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fe.Core.Interfaces.Messaging;
using MMAC = Microsoft.Maui.ApplicationModel.Communication;
using AN = Android.Net;
using AA = Android.App;
using Fe.Core.Messaging;
using Fe.MauiLib.Platforms.Android.Sms;
using Fe.Core.Serialization.Primatives;
using Fe.Core.Interfaces.Messaging.Sms;

namespace Fe.MauiLib.Android.Sms
{
    public class SmsHandler : MessageBrokerBase, ISmsBroker
    {
        // Format for a row in the SMS database
        string[] reqCols = { "_id", "thread_id", "address", "person", "date", "body", "type" };

        #region Constants
        private const string SMS_URI = "content://sms/inbox";
        #endregion

        #region Members
        private string _recipient = string.Empty;
        #endregion

        #region Constructor
        public SmsHandler() : base(SMS_URI)
        {

        }
        #endregion

        #region Methods
        public void SetReciever(string recipient)
        {
            _recipient = recipient;
        }

        public async Task SendSmsAsync(string smsMessage)
        {
            string message = smsMessage;

            var request = new SmsMessage(message, _recipient);

            await MMAC.Sms.ComposeAsync(request);
        }

        public async Task<IDictionary<string, ISmsHistory>> ReadSmsAsync(string recipient = null)
        {
            IDictionary<string, ISmsHistory> result = new Dictionary<string, ISmsHistory>();

            var messages = new List<string>();

            var uriSms = AN.Uri.Parse(DestinationUri);

            var cursor = Platform.CurrentActivity.ContentResolver.Query(uriSms, reqCols, null, null, null);

            bool filtered = !string.IsNullOrEmpty(recipient);
            if (cursor != null)
            {
                while (cursor.MoveToNext())
                {
                    string reciever = cursor.GetString(cursor.GetColumnIndex("address"));

                    if (filtered && !reciever.StartsWith(recipient ?? _recipient))
                        continue;

                    string body = cursor.GetString(cursor.GetColumnIndex("body"));
                    string id = cursor.GetString(cursor.GetColumnIndex("_id"));
                    string timeString = cursor.GetString(cursor.GetColumnIndex("date"));
                    int type = cursor.GetInt(cursor.GetColumnIndex("type"));

                    DateTime time = DateTime.Now;
                    if (long.TryParse(timeString, out long timeLong))
                        time = DateTimeOffset.FromUnixTimeMilliseconds(timeLong).DateTime;

                    BrokeredSmsMessage newMsg = null;
                    switch (type)
                    {
                        case 1: // Received
                            newMsg = new BrokeredSmsMessage(reciever, _recipient, new FeString(body), id, time);
                            break;
                        case 2: // Sent
                            newMsg = new BrokeredSmsMessage(_recipient, reciever, new FeString(body), id, time);
                            break;
                        default: // 
                            continue;
                    }

                    if (!result.ContainsKey(reciever))
                        result.Add(reciever, new SmsHistory());

                    result[reciever].Add(newMsg);
                }

                cursor.Close();
            }

            return result;
        }
        #endregion

        #region Abstract
        protected override Task<bool> _sendMessage(string message)
        {
            throw new NotImplementedException();
        }

        protected override Task<IDictionary<string, IList<IBrokeredMessage>>> _getMessageCache(DateTime startTime, DateTime endTime, int maxCount)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

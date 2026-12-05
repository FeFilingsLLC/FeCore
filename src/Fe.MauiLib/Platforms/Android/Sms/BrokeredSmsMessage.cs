using Fe.Core;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Messaging.Sms;
using Fe.Core.Messaging;
using Fe.Core.Serialization;
using System.Text;

namespace Fe.MauiLib.Platforms.Android.Sms
{
    public class BrokeredSmsMessage : BrokeredMessageBase, ISmsMessage
    {
        #region Members
        private DateTime _timestamp = DateTime.Now;
        #endregion

        #region Properties
        public DateTime Timestamp
        {
            get => _timestamp;
            private set => _timestamp = value;
        }
        #endregion

        #region Constructor
        public BrokeredSmsMessage(string recipient,
            string sender,
            ISerializable message,
            string id,
            DateTime stamp)
        {
            Recipient = recipient;
            Sender = sender;
            Message = message;
            Timestamp = stamp;

            if (!string.IsNullOrEmpty(id))
                Identifier = id;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Deserialize the input into this instance
        /// "[Recipient]|[Sender]|[Identifier]|[Timestamp]|[ISerializable Message]"
        /// </summary>
        protected override bool _deserialize(string input)
        {
            try
            {
                string[] parts = input.Split(['|'], StringSplitOptions.RemoveEmptyEntries);

                // Minimum parts required
                if (parts.Length < 5)
                    throw new Exception("Invalid input format");

                Recipient = parts[0];

                Sender = parts[1];

                Identifier = parts[2];

                Timestamp = DateTime.Parse(parts[3]);

                StringBuilder bldr = new StringBuilder();

                for (int i = 4; i < parts.Length; i++)
                {
                    bldr.Append(parts[i]);

                    if (i < parts.Length - 1)
                        bldr.Append("|");
                }

                string message = bldr.ToString();

                if (!CrossPlatSerializer.TryDeserialize(message, out object obj))
                    throw new Exception("Failed to deserialize message");

                if (obj is ISerializable serializable)
                    Message = serializable;
                else
                    throw new Exception("Deserialized object is not serializable");
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to deserialize: {exc.Message}\n{exc.StackTrace}");

                return false;
            }
            
            return true;
        }

        protected override bool _getSerializedOutput(out string output)
        {
            output = string.Empty;

            try
            {
                if (!CrossPlatSerializer.TrySerialize(Message, out string message))
                    throw new Exception("Failed to serialize message");

                output = $"{Recipient}|{Sender}|{Identifier}|{Timestamp}|{message}";
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to serialize", exc);

                return false;
            }

            return true;
        }
        #endregion
    }
}

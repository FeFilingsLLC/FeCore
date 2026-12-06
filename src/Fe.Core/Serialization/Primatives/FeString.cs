using System;
using System.Runtime.Serialization;

namespace Fe.Core.Serialization.Primatives
{
    public class FeString : SerializableBase
    {
        #region Members
        private string _value = null;
        #endregion

        #region Properties
        public string Value
        {
            get => _value ?? "";
            set => _value = value ?? "";
        }
        #endregion

        #region Constructor
        public FeString(string value) : base()
        {
            Value = value;
        }
        #endregion

        #region Methods
        protected override bool _deserialize(string input)
        {
            try
            {
                string[] parts = input.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2)
                    throw new SerializationException($"Invalid input format: {input}");

                Value = parts[0];

                Identifier = parts[1];
            }
            catch (Exception exc)
            {
                Logging.Error("Unable to deserialize string", exc);

                return false;
            }

            return true;
        }

        protected override bool _getSerializedOutput(out string output)
        {
            if (Value == null)
                Value = "";

            output =  $"{Value}|{Identifier}";

            return true;
        }

        public override string ToString()
        {
            return Value;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            if (obj is FeString other)
                return string.Equals(Value, other.Value);

            if (obj is string str)
                return string.Equals(Value, str);

            return false;
        }
        #endregion
    }
}

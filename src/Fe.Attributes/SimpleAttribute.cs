using Fe.Core;
using Fe.Core.Interfaces.Attributes;
using Fe.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Attributes
{
    internal class SimpleAttribute : ISBAttribute
    {
        #region Properties
        public Type DataType
        {
            get; private set;
        }

        public string Key
        {
            get; private set;
        }

        public object Value
        {
            get; private set;
        }

        public string SerializedOutput => Serialze();
        #endregion

        #region Constructor
        public SimpleAttribute(string key, object value)
        {
            Key = key;
            DataType = value?.GetType() ?? null;
        }
        #endregion

        #region Methods
        public object Clone()
        {
            throw new NotImplementedException();
        }

        public bool Deserialize(string input)
        {
            try
            {
                if (!CrossPlatSerializer.TryDeserialize(input, out object result))
                    throw new Exception("Cross plat serialization failed");

                if ((result == null && DataType != null) || result.GetType() != DataType)
                    throw new Exception("Original and deserialized data types do not match");

                Value = result;
                DataType = result.GetType();

                return true;
            }
            catch (Exception exc)
            {
                Logging.Warn("Trouble deserializing input for simple attribute", exc);

                return false;
            }
        }

        private string Serialze()
        {
            try
            {
                if (!CrossPlatSerializer.TrySerialize(Value, out string output))
                    throw new Exception("Cross platform serialization failed");

                return output;
            }
            catch (Exception exc)
            {
                Logging.Warn("Trouble serializing simple Value", exc);
            }

            return "";
        }
        #endregion
    }
}

using Fe.Core;
using Fe.Core.Interfaces.Attributes;
using Fe.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Attributes
{
    public class LocalAttribute : SerializableBase, ISBAttribute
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
        #endregion

        #region Constructor
        public LocalAttribute(string key, object value)
        {
            Key = key;
            DataType = value?.GetType() ?? null;
            Value = value;
        }
        #endregion

        #region Methods
        public object Clone()
        {
            return new LocalAttribute(Key, Value);
        }

        protected override bool _deserialize(string input)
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

        protected override bool _getSerializedOutput(out string result)
        {
            result = null;

            try
            {
                if (!CrossPlatSerializer.TrySerialize(Value, out result))
                    throw new Exception("Cross platform serialization failed");

                return true;
            }
            catch (Exception exc)
            {
                Logging.Warn("Trouble serializing simple Value", exc);
            }

            return false;
        }
        #endregion
    }
}

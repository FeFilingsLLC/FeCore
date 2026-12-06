using Fe.Core;
using Fe.Core.Interfaces.Attributes;
using Fe.Core.Serialization;
using Fe.Proto.Attributes;
using System;
using System.Collections.Generic;

namespace Fe.Attributes
{
    public class LocalAttributeMap : AttributeMapBase
    {
        #region Members
        private readonly IDictionary<string, ISBAttribute> _attributes = new Dictionary<string, ISBAttribute>();
        #endregion

        #region Methods
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            if (!(obj is IAttributeMap))
                return false;

            var other = (IAttributeMap)obj;

            foreach (string key in _attributes.Keys)
            {
                if (!other.AttMap.ContainsKey(key))
                    return false;

                if (!other.AttMap[key].Equals(_attributes[key]))
                    return false;
            }

            return true;
        }
        #endregion

        #region Abstract
        protected override bool _buildFromProto(AttributeMap map)
        {
            if (map == null)
                return false;

            foreach (var att in map.Pairs)
            {
                if (!CrossPlatSerializer.TryDeserialize(att.Value, out object deserializedValue))
                {
                    Logging.Warn($"Failed to deserialize value for attribute {att.Key}");

                    continue;
                }

                _attributes[att.Key] = new LocalAttribute(att.Key, deserializedValue);
            }

            return true;
        }

        protected override bool _buildProto(out AttributeMap map)
        {
            map = new AttributeMap();

            foreach (ISBAttribute att in _attributes.Values)
            {
                if (!CrossPlatSerializer.TrySerialize(att.Value, out string serializedText))
                {
                    Logging.Warn($"Failed to serialize attribute with key {att.Key}");

                    continue;
                }

                map.Pairs.Add(new Proto.Attributes.Attribute() { Key = att.Key, Value = serializedText });
            }
                
            return true;
        }

        protected override bool _deserialize(string input)
        {
            AttributeMap protoMap = AttributeMap.Parser.ParseJson(input);

            if (protoMap == null)
                throw new Exception("Parsing failed, null map returned");

            _attributes.Clear();

            foreach (var attr in protoMap.Pairs)
            {
                object res;

                if (!CrossPlatSerializer.TryDeserialize(attr.Value, out res))
                {
                    Logging.Warn($"Failed to deserialize object {attr.Key}");

                    continue;
                }

                _attributes.Add(attr.Key, new CoreAttribute(attr.Key, res, res.GetType()));
            }

            return true;
        }

        protected override bool _getAttribute(string attId, out ISBAttribute value)
        {
            value = null;

            try
            {
                value = (ISBAttribute)_attributes[attId].Clone();
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to get attribute from dictionary", exc);

                return false;
            }

            return true;
        }

        protected override IDictionary<string, ISBAttribute> _getAttributes()
        {
            return _attributes;
        }

        protected override bool _getSerializedOutput(out string output)
        {
            AttributeMap protoMap = new AttributeMap();

            output = "";

            foreach (var attr in _attributes)
            {
                if (!CrossPlatSerializer.TrySerialize(attr.Value, out output))
                {
                    Logging.Warn($"Failed to serialize attribute {attr.Key}");

                    continue;
                }

                var newAtt = new Proto.Attributes.Attribute()
                {
                    Key = attr.Key,
                    Value = output
                };

                protoMap.Pairs.Add(newAtt);
            }

            output = protoMap.ToString();

            return true;
        }

        protected override bool _setAttribute(string attId, ISBAttribute value)
        {
            try
            {
                _attributes[attId] = value;
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to set attribute in dictionary", exc);

                return false;
            }

            return true;
        }
        #endregion
    }
}

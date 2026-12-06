using Fe.Core.Interfaces;
using Fe.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Attributes
{
    /// <summary>
    /// Attribute changed event args
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AttributeChangedEventArgs : EventArgs, ISerializable
    {
        #region Properties
        /// <summary>
        /// Attribute name
        /// </summary>
        public string AttributeName { get; private set; }

        /// <summary>
        /// Attribute value
        /// </summary>
        public ISBAttribute AttributeValue { get; private set; }

        public string SerializedOutput
        {
            get
            {
                if (!CrossPlatSerializer.TrySerialize(AttributeValue, out string output))
                    throw new Exception("Failed to serialize attribute value");

                return $"{AttributeName}|{output}";
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        public AttributeChangedEventArgs(string attName, ISBAttribute value)
        {
            AttributeName = attName;
            AttributeValue = value;
        }

        public bool Deserialize(string input)
        {
            string[] parts = input.Split('|');

            if (parts.Length != 2)
                throw new Exception("Malformed attribute changed event args input string");

            if (!CrossPlatSerializer.TryDeserialize(parts[1], out object sbAttribute))
                throw new Exception("Unable to deserialize SB attribute");

            AttributeName = parts[0];
            AttributeValue = (ISBAttribute)sbAttribute;

            return true;
        }
        #endregion

        #region Events

        #endregion

        #region Methods

        #endregion
    }

    /// <summary>
    /// Delegate function for an
    ///  attribute changed event
    ///  handler
    /// </summary>
    public delegate void AttributeChangedEventHandler(object sender, AttributeChangedEventArgs args);

    /// <summary>
    /// Attribute map interface
    /// </summary>
    public interface IAttributeMap
    {
        #region Properties
        /// <summary>
        /// Map of attribute names
        ///  and types
        /// </summary>
        IDictionary<string, ISBAttribute> AttMap { get; }
        #endregion

        #region Events
        /// <summary>
        /// Attribute changed event
        /// </summary>
        event AttributeChangedEventHandler AttributeChanged;
        #endregion

        #region Methods
        /// <summary>
        /// Try to set an attribute value
        /// </summary>
        bool TrySetAttribute(string attId, ISBAttribute value);

        /// <summary>
        /// Try to get an attribute value
        /// </summary>
        bool TryGetAttribute(string attId, out ISBAttribute value);
        #endregion
    }
}

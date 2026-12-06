using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Attributes;
using Fe.Core.Interfaces.Types;
using Fe.Core.Serialization;
using Fe.Proto.Attributes;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Fe.Attributes
{
    /// <summary>
    /// Core attribute
    ///  Supports serialization
    ///   via Xml and Json
    /// </summary>
    public class CoreAttribute : ISBAttribute
    {
        #region Properties
        public Type DataType { get; private set; }

        public string Key { get; private set; }

        public object Value { get; private set; }

        public string SerializedOutput
        {
            get
            {
                if (!TypeResolver.TryGetIdForType(DataType, out string dataTypeId))
                    throw new Exception($"No data type id available for type: {DataType.FullName}");

                Fe.Proto.TypeResolution.CoreAttribute coreAttProto = new Proto.TypeResolution.CoreAttribute()
                {
                    Datatypeid = dataTypeId,
                    Key = Key,
                    Value = GetValueAsString()
                };

                return coreAttProto.ToString();
            }
        }

        private static ITypeResolver _cachedResolver;
        private static ITypeResolver TypeResolver
        {
            get
            {
                if (_cachedResolver == null)
                    _cachedResolver = ClassRegistry.GetStaticInstance<ITypeResolver>();

                return _cachedResolver;
            }
        }
        #endregion

        #region Constructor
        public CoreAttribute(string keyName, object value, Type type)
        {
            Key = keyName;
            Value = value;
            DataType = type;
        }
        #endregion

        #region Methods
        public object Clone()
        {
            // Get the held values
            //  type
            Type valueType = Value.GetType();

            // Primitive base case
            if (valueType.IsPrimitive)
                return new CoreAttribute(Key, Value, DataType);

            // Cloneable interface
            if (Value is ICloneable)
                return new CoreAttribute(Key, ((ICloneable)Value).Clone(), DataType);

            // Serialize, Deserialize
            else if (Value is ISerializable)
            {
                // Get the serialized output
                string serializedOutput = ((ISerializable)Value).SerializedOutput;

                // Get the held value's type
                ConstructorInfo constructorInfo = valueType.GetConstructor(new Type[0]);

                // No parameterless constructor
                //  available for clone
                if (constructorInfo == null)
                    throw new Exception($"No paramaterless constructor available for type: {valueType.Name}");

                // invoke the constructor
                ISerializable instantiated = (ISerializable)constructorInfo.Invoke(new object[0]);

                // Null value returned
                if (instantiated == null)
                    throw new Exception($"Null value returned for invoked constructor for type: {valueType.Name}");

                // Deserialized the serialized output
                if (!instantiated.Deserialize(serializedOutput))
                    throw new Exception("Failed to deserialize for clone");

                // Return result
                return new CoreAttribute(Key, instantiated, DataType);
            }

            throw new Exception($"No serialization pathway for value of type {Value.GetType().FullName}");
        }

        private string GetValueAsString()
        {
            if (Value == null)
                return string.Empty;

            if (!CrossPlatSerializer.TrySerialize(Value, out string serializedOutput))
                throw new Exception($"Value of type {Value.GetType()} is not serializable");

            return serializedOutput;
        }

        /// <summary>
        /// Deserializes text into value
        ///  and type
        /// </summary>
        public bool Deserialize(string input)
        {
            try
            {
                ProcessInputIntoFields(input);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to deserialize input [ {input} ]: {exc.Message}");

                return false;
            }

            return true;
            
        }

        private void ProcessInputIntoFields(string input)
        {
            string[] parts = input.Split(';');

            if (parts.Length < 3)
                throw new Exception($"Invalid input string for deserialization: {input}");

            if (!TypeResolver.TryResolveById(parts[0], out Type dataType))
                throw new Exception($"Unable to resolve type for id {parts[0]}");

            DataType = dataType;

            Key = parts[1];

            if (!CrossPlatSerializer.TryDeserialize(parts[2], out object val))
                throw new Exception($"Failed to deserialize [ {parts[2]} ]");

            Value = val;
        }
        #endregion
    }

    public abstract class AttributeMapBase : SerializableBase, IAttributeMap
    {
        #region Properties
        public IDictionary<string, ISBAttribute> AttMap => _getAttributes();
        #endregion

        #region Events
        public event AttributeChangedEventHandler AttributeChanged;
        #endregion

        #region Methods
        public bool TryGetAttribute(string attId, out ISBAttribute value)
        {
            value = null;

            try
            {
                return _getAttribute(attId, out value);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to get attribute by name {attId}: {exc.Message}\n{exc.StackTrace}");

                return false;
            }
        }

        public bool TrySetAttribute(string name, ISBAttribute value)
        {
            try
            {
                return _setAttribute(name, value);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to set attribute", exc);
            }

            return false;
        }

        public bool BuildFromProto(AttributeMap map)
        {
            try
            {
                return _buildFromProto(map);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to build from protobuf", exc);

                return false;
            }
        }

        public bool BuildProto(out AttributeMap map)
        {
            map = null;

            try
            {
                return _buildProto(out  map);
            }
            catch (Exception exc)
            {
                Logging.Error($"AttributeMapBase Failure to build protobuf", exc);

                return false;
            }
        }
        #endregion

        #region Abstract
        protected abstract bool _setAttribute(string name, ISBAttribute value);
        protected abstract bool _getAttribute(string attId, out ISBAttribute value);
        protected abstract IDictionary<string, ISBAttribute> _getAttributes();
        protected abstract bool _buildFromProto(AttributeMap map);
        protected abstract bool _buildProto(out AttributeMap map);
        #endregion
    }
}

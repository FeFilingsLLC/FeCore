using Fe.Core.ClassFactory;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Types;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Fe.Core.Serialization
{
    public static class CrossPlatSerializer
    {
        #region Constants
        private const string NO_TYPE_RESOLVER_MSG = "No type resolver available";
        private const char TYPE_VALUE_DELIM = ';';
        #endregion

        #region Members
        private static ITypeResolver _typeResolver;
        #endregion

        #region Properties
        /// <summary>
        /// Type resolver, pulled from ClassRegistry
        /// </summary>
        public static ITypeResolver TypeResolver
        {
            get
            {
                if (!LoadTypeResolver())
                    throw new Exception(NO_TYPE_RESOLVER_MSG);

                return _typeResolver;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Try to deserialize a type
        /// </summary>
        public static bool TryDeserialize(Type type, string source, out object result)
        {
            result = null;

            try
            {
                // Null case
                if (type == null)
                    return true;

                // String
                if (type == typeof(string))
                    result = source;

                // Decimal
                else if (type == typeof(decimal))
                    result = decimal.Parse(source, System.Globalization.CultureInfo.InvariantCulture);

                // ISerialiable
                else if (type.GetInterfaces().Contains(typeof(ISerializable)))
                {
                    foreach (ConstructorInfo info in type.GetConstructors())
                    {
                        // Continue if null
                        if (info == null)
                            continue;

                        // Only use the default constructor
                        if (info.GetParameters().Length != 0)
                            continue;

                        // Instantiate
                        result = info.Invoke(new object[0]);
                        
                        // Deserialize
                        ((ISerializable)result).Deserialize(source);

                        break;
                    }

                    if (result == null)
                        throw new Exception($"No default constructor available for type {type}");
                }

                // Primative
                else if (type.IsPrimitive)
                    result = DeserializePrimitive(type, source);

                // Failed
                else
                    throw new Exception($"No serialization options available for type {type}");
            }
            catch (Exception exc)
            {
                Logging.Error($"Error deserializing type {type.FullName}", exc);

                return false;
            }

            return true;
        }

        /// <summary>
        /// Try to deserialize a type
        /// </summary>
        public static bool TryDeserialize(string source, out object result)
        {
            Logging.Debug($"TryDeserialize({source} ...)");
            // Set the output result
            result = null;

            try
            {
                // The input string should contain the
                //  type information for the object
                //  Remove it before instantiating and
                //  deserializing
                string[] parts = source.Split(TYPE_VALUE_DELIM);

                // The input source should have 2 entries
                if (parts.Length < 2)
                    throw new ArgumentException($"Input source data for deserialization does not match paradigm: {source}");

                // Join the rest
                if (parts.Length > 2)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 1; i < parts.Length - 1; i++)
                        sb.Append(parts[i]).Append(TYPE_VALUE_DELIM);

                    sb.Append(parts[parts.Length - 1]);

                    parts[1] = sb.ToString();
                }
                
                // Resolve the type using core type resolver
                if (!TypeResolver.TryResolveById(parts[0], out Type objectType))
                    throw new Exception($"Unable to obtain type from source string { parts[0] }");

                // No type found
                if (objectType == null && !parts[0].Equals("NULL"))
                    throw new Exception("Unknown type");

                // Return result of overloaded method
                return TryDeserialize(objectType, parts[1], out result);

            }
            catch (Exception exc)
            {
                Logging.Error($"Error deserializing", exc);

                return false;
            }
        }

        public static bool TrySerialize(object obj, out string output)
        {
            // Set output to empty result
            output = "";

            try
            {
                // Serialized output builder
                StringBuilder bldr = new StringBuilder();

                // Resolve the type using core type resolver
                if (!TypeResolver.TryGetIdForType(obj?.GetType() ?? null, out string typeId))
                    throw new Exception($"Unable to obtain type id for type: {obj.GetType()}");

                // Type info in front
                bldr.Append(typeId);
                bldr.Append(TYPE_VALUE_DELIM);

                // Object type
                Type objType = obj?.GetType();

                // Null case
                if (objType == null)
                    bldr.Append("NULL");

                // String
                else if (objType == typeof(string))
                    bldr.Append(obj);

                // Decimal
                else if (objType == typeof(decimal))
                    bldr.Append(((decimal)obj).ToString(System.Globalization.CultureInfo.InvariantCulture));

                // ISerializable interface
                else if (objType.GetInterfaces().Contains(typeof(ISerializable)))
                    bldr.Append(((ISerializable)obj).SerializedOutput);

                // Primitives
                else if (objType.IsPrimitive)
                    bldr.Append(obj.ToString());

                // No serialization options
                else
                    throw new Exception($"Object of type {obj.GetType()} has no serialization options");

                // Serialized output from bldr
                output = bldr.ToString();

            }
            catch (Exception exc)
            {
                if (obj == null)
                    Logging.Error($"Error serializing object of type NULL", exc);
                else
                    Logging.Error($"Error serializing object of type {obj.GetType()}", exc);
                
                return false;
            }

            return true;
        }

        /// <summary>
        /// Load the type resolver from
        ///  the class registry
        /// </summary>
        private static bool LoadTypeResolver()
        {
            // Return true if it already loaded
            if (_typeResolver != null)
                return true;

            try
            {
                // Get the resolver implementation from
                //  the class registry
                _typeResolver = ClassRegistry.GetStaticInstance<ITypeResolver>();
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to load type resolver from class factory: {exc.Message}");

                return false;
            }

            // Return true on success
            return true;
        }

        /// <summary>
        /// Deserialize a primitive from
        ///  source text
        /// </summary>
        private static object DeserializePrimitive(Type type, string source)
        {
            try
            {
                if (type == typeof(double))
                    return Convert.ToDouble(source);

                if (type == typeof(float))
                    return (float)Convert.ToDouble(source);

                if (type == typeof(int))
                    return Convert.ToInt32(source);

                if (type == typeof(long))
                    return Convert.ToInt64(source);

                if (type == typeof(string))
                    return source;

                if (type == typeof(bool))
                    return Convert.ToBoolean(source);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to deserialize primitive: {exc.Message}");
            }

            return null;
        }
        #endregion
    }
}

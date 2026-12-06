using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.ClassFactory
{
    public static class ClassRegistry
    {
        #region Members
        /// <summary>
        /// Dictionary of registered implementations
        /// </summary>
        private static IDictionary<Type, Tuple<Type, object>> _registeredSingletons = new Dictionary<Type, Tuple<Type, object>>();
        private static IDictionary<Type, List<object>> _registeredMultiple = new Dictionary<Type, List<object>>();
        #endregion

        #region Methods
        public static IList<T> GetAllInstances<T>()
        {
            var theType = typeof(T);
            if (!_registeredMultiple.ContainsKey(theType))
                throw new Exception($"No registered implementations for interface: { theType.FullName }");

            List<T> instances = new List<T>();

            foreach (object obj in _registeredMultiple[theType])
                instances.Add((T)obj);

            return instances;
        }
        public static void RegisterImplementation<T>(Type impl)
        {
            // Cannot be registered as a singleton as well
            if (_registeredSingletons.ContainsKey(typeof(T)))
                throw new Exception($"Type { typeof(T) } is already registered as a singleton");

            if (!_registeredMultiple.ContainsKey(typeof(T)))
                _registeredMultiple.Add(typeof(T), new List<object>());

            _registeredMultiple[typeof(T)].Add(Instantiate<T>(impl));
        }

        /// <summary>
        /// Register an implementation
        /// </summary>
        public static void RegisterSingleton<T>(Type impl, bool instantiate=true)
        {
            // Cannot be registered as multiple
            if (_registeredMultiple.ContainsKey(typeof(T)))
                throw new Exception($"Type { typeof(T) } is already registered as multiple implementations");

            // Throw exception if type
            //  is already registered
            if (_registeredSingletons.ContainsKey(typeof(T)))
                throw new Exception($"Implementation already registered for type: { typeof(T) }");

            // Value for the second
            //  position in the tuple
            object intermediate = null;

            // Instantiate
            if (instantiate)
                intermediate = Instantiate<T>(impl);

            // Check for given interface
            //  presence in impl's interface
            //  implementations
            bool isImpl = false;
            Type[] implementedInterfaces = impl.GetInterfaces();
            foreach (Type t in implementedInterfaces)
                if (typeof(T).IsAssignableFrom(t))
                    isImpl = true;
            
            // Throw exception if this impl does
            //  not implement given interface
            if (!isImpl)
                throw new Exception($"Given impl of type { impl } does not implement interface { typeof(T) }");

            // Add to registry if all is well
            _registeredSingletons.Add(typeof(T), Tuple.Create(typeof(T), intermediate));
        }

        /// <summary>
        /// Get an implementation of the
        ///  given interface
        /// </summary>
        public static T GetStaticInstance<T>()
        {
            // Throw exception if there is no
            //  implementation
            if (!_registeredSingletons.ContainsKey(typeof(T)))
                throw new Exception($"No registered implementation for interface: { typeof(T).FullName }");
            
            // Get the type from the registry
            T instance = (T)_registeredSingletons[typeof(T)].Item2;

            // Instantiate if null
            if (instance == null)
            {
                try
                {
                    // Intermediate object
                    object intermediate = Instantiate<T>(_registeredSingletons[typeof(T)].Item1);

                    // Return value
                    instance = (T) intermediate;

                    // Save back into registered
                    //  singletons
                    _registeredSingletons[typeof(T)] = Tuple.Create(intermediate.GetType(), intermediate);
                }
                catch (Exception exc)
                {
                    Logging.Error($"Failed to instantiate object for type: {typeof(T).FullName}", exc);

                    return default;
                }
            }

            return instance;
        }

        private static object Instantiate<T>(Type type)
        {
            // Call constructor
            object intermediate = type.GetConstructors()[0].Invoke(null);

            if (intermediate == null)
                throw new Exception($"Constructor failed for type: {typeof(T)}");

            // Type mismatch
            if (!(intermediate is T))
                throw new Exception("Type mismatch between registered implementation instance and requested type");

            return (T)intermediate;
        }
        #endregion
    }
}

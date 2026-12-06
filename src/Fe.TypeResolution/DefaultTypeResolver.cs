using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Types;
using Fe.Data.Interfaces;
using System;
using System.Collections.Generic;

namespace Fe.TypeResolution
{
    public class DefaultTypeResolver : IdentifiableBase, ITypeResolver
    {
        #region Members
        private IDataSource _activeDataSource = null;
        private static IDictionary<Type, string> _cachedIds = new Dictionary<Type, string>();
        #endregion

        #region Properties
        private IDataSource DataSource
        {
            get
            {
                if (!OpenDataSource())
                    throw new Exception("Unable to acquire data source");

                return _activeDataSource;
            }
        }

        public bool TryGetIdForType(Type type, out string id)
        {
            id = null;

            try
            {
                if (!GetIdForType(type, out id))
                    throw new Exception("Not id exists");
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed getting id for type: {type.FullName}: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }
        #endregion

        #region Constructor

        #endregion

        #region Methods
        private bool GetIdForType(Type type, out string id)
        {
            if (type == null)
            {
                id = "NULL";
                return true;
            }

            if (_cachedIds.ContainsKey(type))
            {
                id = _cachedIds[type];

                return true;
            }

            if (!DataSource.TryGetDataObjects(typeof(ITypeName), out IList<IDataObject> res))
                throw new Exception("DataSource unable to get objects");

            foreach (IDataObject obj in res)
            {
                ITypeName tn = obj.Value as ITypeName;

                if (!tn.TypeNameMapping.Equals(type.FullName, StringComparison.OrdinalIgnoreCase) &&
                    !tn.TypeNameMapping.Equals(type.AssemblyQualifiedName, StringComparison.OrdinalIgnoreCase))
                    continue;

                id = tn.TypeNameID;

                return true;
            }

            id = null;

            return false;
        }

        /// <summary>
        /// Attempt to resolve a type
        ///  by string ID
        /// </summary>
        public bool TryResolveById(string typeId, out Type result)
        {
            result = null;

            try
            {
                if (!DataSource.TryGetDataObject(typeof(ITypeName), typeId, out IDataObject res))
                    return false;

                ITypeName typeName = (ITypeName)res.Value;

                if (typeName.TypeNameID.Equals("NULL"))
                    result = null;
                else
                    result = Type.GetType(typeName.TypeNameMapping, true, true);

            }
            catch (BadImageFormatException bife)
            {
                Logging.Error($"BadImageFormat exception while getting type {typeId}", bife);

                return false;
            }
            catch (TypeLoadException typeLoadExc)
            {
                Logging.Error($"Type load exception while getting type {typeId}", typeLoadExc);

                return false;
            }
            catch (Exception exc)
            {
                Logging.Error($"Error while getting type {typeId}", exc);

                return false;
            }

            return true;
        }

        /// <summary>
        /// Opens a local reference to
        ///  the registered data source
        /// </summary>
        /// <returns></returns>
        private bool OpenDataSource()
        {
            try
            {
                _activeDataSource = ClassRegistry.GetStaticInstance<IDataSource>();
            }
            catch (Exception exc)
            {
                Logging.Error($"Error while attempting to get data source: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }
        #endregion
    }
}

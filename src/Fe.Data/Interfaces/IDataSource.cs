using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Data.Interfaces
{
    public interface IDataSource : IIdentifiable
    {
        #region Properties
        string SourceName { get; }
        #endregion

        #region Methods
        bool TryGetDataObject(Type type, string id, out IDataObject result);
        bool TryGetDataObjects(Type type, IDictionary<string, Func<object, bool>> criteria, out IEnumerable<IDataObject> results);
        bool TryGetDataObjects(Type type, out IList<IDataObject> res);
        bool TrySaveDataObject(IDataObject newObject);

        bool TryDeleteDataObjectById(Type dataObjectType, string id);
        bool TryResolveDataObject(IDataObject source, out object result);
        #endregion
    }
}

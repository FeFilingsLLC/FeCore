using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Collections
{
    internal interface IColl<T> where T : IIdentifiable
    {
        #region Properties
        bool TryGetById(string id, out T obj);
        bool TryRemove(string id, out T obj);
        bool TryAddExisting(T obj);
        bool TryAddNew(out T obj);
        #endregion
    }
}

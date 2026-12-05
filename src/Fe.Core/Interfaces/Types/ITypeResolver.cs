using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Types
{
    public interface ITypeResolver : IIdentifiable
    {
        #region Properties

        #endregion

        #region Methods
        /// <summary>
        /// Get the type by id
        /// </summary>
        bool TryResolveById(string typeId, out Type result);

        bool TryGetIdForType(Type type, out string id);
        #endregion
    }
}

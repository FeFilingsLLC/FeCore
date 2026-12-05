using Fe.Core.Interfaces;
using System;

namespace Fe.Core
{
    public abstract class IdentifiableBase : UniqueBase, IIdentifiable
    {
        #region Properties
        private string _id = Guid.NewGuid().ToString();
        public string Identifier
        {
            get => _id;
            set => _id = value;
        }
        #endregion
    }
}

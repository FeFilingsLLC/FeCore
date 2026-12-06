using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging.Contacts
{
    public interface IContactBroker : IUnique
    {
        #region Properties
        IContactDictionary Contacts { get; }
        #endregion

        #region Methods

        #endregion
    }
}

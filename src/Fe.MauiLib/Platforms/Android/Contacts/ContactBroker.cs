using Fe.Core;
using Fe.Core.Interfaces.Messaging.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.MauiLib.Platforms.Android.Contacts
{
    public class ContactBroker : IdentifiableBase, IContactBroker
    {
        #region Properties
        public IContactDictionary Contacts => throw new NotImplementedException();
        #endregion

        #region Constructor

        #endregion

        #region Methods

        #endregion
    }
}

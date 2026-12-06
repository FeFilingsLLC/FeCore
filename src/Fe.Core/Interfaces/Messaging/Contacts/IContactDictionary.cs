using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging.Contacts
{
    public interface IContactDictionary : IDictionary<string, IContactInfo>, IIdentifiable
    {
    }
}

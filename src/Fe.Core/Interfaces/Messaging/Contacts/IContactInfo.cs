using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Messaging.Contacts
{
    public interface IContactInfo : IIdentifiable, ISerializable
    {
        #region Properties
        string Name { get; set; }
        string PhoneNumber { get; set; }
        string Email { get; set; }
        string Address { get; set; }
        string Company { get; set; }
        string JobTitle { get; set; }
        string Description { get; set; }
        #endregion

        #region Methods

        #endregion
    }
}

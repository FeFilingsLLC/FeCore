using Fe.Core;
using Fe.Core.Interfaces.Messaging.Contacts;
using Fe.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.MauiLib.Platforms.Android.Contacts
{
    public class ContactInfo : SerializableBase, IContactInfo
    {
        #region Properties
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Company { get; set; }
        public string JobTitle { get; set; }
        public string Description { get; set; }

        protected override bool _deserialize(string input)
        {
            throw new NotImplementedException();
        }

        protected override bool _getSerializedOutput(out string output)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}

using Fe.Core;
using Fe.Core.Interfaces.Messaging.Contacts;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Fe.MauiLib.Platforms.Android.Contacts
{
    public class ContactDictionary : IdentifiableBase, IContactDictionary
    {
        #region Members
        private IDictionary<string, IContactInfo> _contacts = new Dictionary<string, IContactInfo>();
        #endregion

        #region Properties

        #endregion

        #region Constructor
        public ContactDictionary()
        {

        }

        public IContactInfo this[string key]
        {
            get
            {
                if (_contacts.TryGetValue(key, out var contactInfo))
                    return contactInfo;

                Logging.Warn($"Request for key {key} not found in ContactDictionary.");

                return null;
            }
            set
            {
                _contacts[key] = value ?? throw new ArgumentNullException(nameof(value), "ContactInfo cannot be null.");
            }
        }

        public ICollection<string> Keys => _contacts.Keys;

        public ICollection<IContactInfo> Values => _contacts.Values;

        public int Count => _contacts.Count;

        public bool IsReadOnly => _contacts.IsReadOnly;

        public void Add(string key, IContactInfo value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            if (value == null)
                throw new ArgumentNullException(nameof(value), "ContactInfo cannot be null.");

            _contacts[key] = value;
        }

        public void Add(KeyValuePair<string, IContactInfo> item)
        {
            if (item.Key == null)
                throw new ArgumentNullException(nameof(item.Key), "Key cannot be null.");

            if (item.Value == null)
                throw new ArgumentNullException(nameof(item.Value), "ContactInfo cannot be null.");

            _contacts[item.Key] = item.Value;
        }

        public void Clear()
        {
            _contacts.Clear();
        }

        public bool Contains(KeyValuePair<string, IContactInfo> item)
        {
            return _contacts.TryGetValue(item.Key, out var value) && item.Value.LLID.Equals(value.LLID);
        }

        public bool ContainsKey(string key)
        {
            return _contacts.ContainsKey(key);
        }

        public void CopyTo(KeyValuePair<string, IContactInfo>[] array, int arrayIndex)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array), "Array cannot be null.");

            if (arrayIndex < 0 || arrayIndex >= array.Length)
                throw new ArgumentOutOfRangeException(nameof(arrayIndex), "Array index is out of range.");
                
            if (array.Length - arrayIndex < _contacts.Count)
                throw new ArgumentException("Not enough space in the target array.");

            foreach (var kvp in _contacts)
                array[arrayIndex++] = kvp;

        }

        public IEnumerator<KeyValuePair<string, IContactInfo>> GetEnumerator()
        {
            return _contacts.GetEnumerator();
        }

        public bool Remove(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            return _contacts.Remove(key);
        }

        public bool Remove(KeyValuePair<string, IContactInfo> item)
        {
            if (item.Key == null)
                throw new ArgumentNullException(nameof(item.Key), "Key cannot be null.");

            return _contacts.Remove(item.Key);
        }

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out IContactInfo value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            return _contacts.TryGetValue(key, out value);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        #region Methods

        #endregion
    }
}

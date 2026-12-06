using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Fe.Core
{
    public class PropertyChangeBase : IdentifiableBase, INotifyPropertyChanged
    {
        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Methods
        protected void SetProperty<T>(ref T member, T value, [CallerMemberName] string callerName = "")
        {
            try
            {
                var args = new PropertyChangedEventArgs(callerName);

                if (member == null)
                {
                    if (value == null)
                        return;
                    else
                    {
                        member = value;
                        PropertyChanged?.Invoke(this, args);
                        return;
                    }
                }

                if (member.Equals(value))
                    return;

                member = value;

                PropertyChanged?.Invoke(this, args);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to set property {callerName}", exc);
            }
        }
        #endregion
    }
}

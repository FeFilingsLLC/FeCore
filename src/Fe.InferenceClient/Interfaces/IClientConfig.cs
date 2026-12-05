using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.InferenceClient.Interfaces
{
    public interface IClientConfig
    {
        #region Properties
        IDictionary<string, object> Params { get; set; }
        #endregion

        #region Methods
        bool Save();
        bool Save(string destination);
        #endregion
    }
}

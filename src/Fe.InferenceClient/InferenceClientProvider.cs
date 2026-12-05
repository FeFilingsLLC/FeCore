using Fe.InferenceClient.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.InferenceClient
{
    public abstract class InferenceClientProvider : IInferenceClientProvider
    {
        #region Members

        #endregion

        #region Properties

        #endregion

        #region Constructors
        protected InferenceClientProvider()
        {
        }
        #endregion

        #region Methods
        public abstract IInferenceClient CreateInferenceClient(string clientTypeId, object[] config);
        #endregion
    }
}

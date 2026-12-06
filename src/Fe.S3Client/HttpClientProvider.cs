using Amazon.Runtime;
using Amazon.S3.Transfer;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Fe.S3Client
{
    internal class HttpClientProvider : HttpClientFactory
    {
        #region Members
        private string _baseUrl;
        private double _timeout;
        #endregion

        #region Constructor
        public HttpClientProvider(string baseUrl, double timout)
        {
            _baseUrl = baseUrl;
            _timeout = timout;
        }
        #endregion

        #region Methods
        public override HttpClient CreateHttpClient(IClientConfig clientConfig)
        {
            HttpClient newClient = new HttpClient()
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromSeconds(_timeout),
            };

            return newClient;
        }
        #endregion
    }
}

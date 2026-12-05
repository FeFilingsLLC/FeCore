using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.S3Client
{
    public class S3Config
    {
        #region Properties
        public string ServiceURL { get; set; }
        public string ServiceName { get; set; }
        public string APIKey { get; set; }
        public string GatewaySecret { get; set; }

        /// <summary>How long one request may take. 0 or less takes the client's own default.
        /// ⚠️ This client carries DOCUMENTS now, not metadata, so the old hard-coded 10 seconds
        /// cancelled a large upload mid-flight and reported it as a store that would not answer.</summary>
        public int TimeoutSeconds { get; set; }
        #endregion
    }
}

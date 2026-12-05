using Fe.Core;
using Fe.Core.Interfaces.S3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.S3Client
{
    public static class S3ClientFactory
    {
        #region Members

        #endregion

        #region Properties

        #endregion

        #region Methods
        public static IS3Client GetClient(S3Config config)
        {
            try
            {
                return new S3Client(config);
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to create S3 client", exc);
            }

            return null;
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Fe.Core.Interfaces.S3
{
    public interface IS3Client
    {
        #region Properties

        #endregion

        #region Methods
        /// <summary>
        /// Get a list of the available file keys
        ///  for the given bucket
        /// </summary>
        IList<string> GetAvailableFileKeys(string bucketName);

        /// <summary>
        /// Get an object from a bucket and write
        ///  to output file
        /// </summary>
        bool GetObject(string fileKey, string destinationPath, string bucketName);

        /// <summary>
        /// Get an object from a bucket
        ///  as an open stream. Using the
        ///  stream in a using block is recommended
        /// </summary>
        bool GetObject(string fileKey, string bucketName, out Stream result);

        /// <summary>
        /// Upload an object from file
        ///  to a bucket
        bool PutObject(string fileKey, string sourceFileLocation, string bucketName);

        /// <summary>
        /// Upload an object from stream
        ///  to a bucket
        /// </summary>
        bool PutObject(string fileKey, string bucketName, Stream sourceStream, bool closeWhenDone);

        // ---------------------------------------------------------------------------------------
        // The calls a UI needs. The bool returns above cannot say WHICH failure happened — a wrong
        // key, a refused credential, an unreachable host and a missing bucket all arrive as `false`
        // — and the store's own listing carries the size and date of every object, which is most of
        // what makes a bucket browsable.
        // ---------------------------------------------------------------------------------------

        /// <summary>
        /// What the bucket holds, with each object's size and date.
        ///
        /// ⚠️ This is the corrected form of <see cref="GetAvailableFileKeys"/>, which answered with an
        /// EMPTY list for every bucket: it called the store, checked the status, and returned the
        /// empty list it had created without ever copying the response's objects into it. The old
        /// signature is kept so existing callers keep compiling; both now run this one code path.
        /// </summary>
        IList<S3ObjectInfo> ListObjects(string bucketName);

        /// <summary>Store an object from a stream, and say why if it cannot.</summary>
        S3Result Put(string fileKey, string bucketName, Stream sourceStream, string contentType);

        /// <summary>Fetch an object into a stream. The destination is left OPEN for the caller to close.</summary>
        S3Result Get(string fileKey, string bucketName, Stream destination);

        /// <summary>
        /// Remove an object. DELETING A KEY THAT IS NOT THERE SUCCEEDS (204) — the store is
        /// idempotent by design, so a caller that needs to know whether anything was removed must
        /// list first. What this returns otherwise is why a removal did not happen.
        /// </summary>
        S3Result Delete(string fileKey, string bucketName);
        #endregion
    }
}

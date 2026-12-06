using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Fe.Core;
using Fe.Core.Interfaces.S3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Fe.S3Client
{
    /// <summary>
    /// An S3 client for an S3-compatible object store (SeaweedFS, MinIO, AWS S3).
    ///
    /// ⚠️ Three defects were found and fixed here on 2026-10-19, all of which made a call fail while
    /// looking like the STORE was at fault:
    ///
    ///   * **The listing returned nothing, always.** `GetAvailableFileKeys` called the store, checked
    ///     the status, and returned the empty list it had built — it never copied the response's
    ///     objects into it. A bucket full of documents listed as an empty bucket.
    ///   * **The streamed get could never succeed.** It sized its buffer with
    ///     `response.ResponseStream.Length`, and that stream is not seekable, so the property throws
    ///     and every call returned false.
    ///   * **A download did not truncate.** Writing with `File.OpenWrite` over an existing file keeps
    ///     any TAIL of it, so re-fetching a shorter object left stale bytes on the end of the file.
    ///
    /// The bool-returning methods are all still here and now delegate to the richer ones, so there is
    /// one implementation of each operation rather than two that can disagree.
    /// </summary>
    internal class S3Client : IS3Client
    {
        #region Constants
        /// <summary>⚠️ Raised from 10s on 2026-10-19: this client carries DOCUMENTS now, and a 10-second
        /// budget is a metadata call's, not an upload's.</summary>
        const int DEFAULT_TIMEOUT_IN_SECONDS = 100;
        #endregion

        #region Members
        AmazonS3Client _s3Client = null;
        #endregion

        #region Properties

        #endregion

        #region Constructor
        public S3Client(S3Config config)
        {
            int timeoutSeconds = config.TimeoutSeconds > 0 ? config.TimeoutSeconds : DEFAULT_TIMEOUT_IN_SECONDS;

            AmazonS3Config s3Config = new AmazonS3Config()
            {
                ServiceURL = config.ServiceURL,
                HttpClientFactory = new HttpClientProvider(config.ServiceURL, timeoutSeconds),
                Timeout = TimeSpan.FromSeconds(timeoutSeconds),

                // ⚠️ Path-style, because the endpoint is: SeaweedFS serves `/<bucket>/<key>` and does
                // not resolve `bucket.<host>`. Without this the SDK builds a virtual-host address and
                // every call against a non-AWS store fails as though the bucket were missing.
                ForcePathStyle = true,
            };

            AWSCredentials creds = new BasicAWSCredentials(config.APIKey, config.GatewaySecret);

            _s3Client = new AmazonS3Client(creds, s3Config);
        }
        #endregion

        #region Methods

        // ------------------------------------------------ the calls a UI needs

        public IList<S3ObjectInfo> ListObjects(string bucketName)
        {
            List<S3ObjectInfo> result = new List<S3ObjectInfo>();

            try
            {
                string token = null;

                // ⚠️ Paginated. One response carries at most 1000 keys, and a bucket that has outgrown
                // a page would otherwise show its first 1000 as though that were everything in it.
                do
                {
                    ListObjectsV2Request request = new ListObjectsV2Request()
                    {
                        BucketName = bucketName,
                        ContinuationToken = token,
                    };

                    ListObjectsV2Response response = _s3Client.ListObjectsV2Async(request).Result;

                    foreach (S3Object entry in response.S3Objects)
                    {
                        result.Add(new S3ObjectInfo()
                        {
                            Key = entry.Key,
                            Size = entry.Size ?? 0,
                            LastModified = entry.LastModified.HasValue
                                ? new DateTimeOffset(entry.LastModified.Value.ToUniversalTime())
                                : default(DateTimeOffset),
                            ETag = entry.ETag ?? "",
                        });
                    }

                    token = response.IsTruncated == true ? response.NextContinuationToken : null;
                }
                while (!string.IsNullOrEmpty(token));
            }
            catch (Exception exc)
            {
                Logging.Error($"Failed to list objects in bucket {bucketName}", exc);
            }

            return result;
        }

        public S3Result Put(string fileKey, string bucketName, Stream sourceStream, string contentType)
        {
            try
            {
                PutObjectRequest request = new PutObjectRequest()
                {
                    BucketName = bucketName,
                    Key = fileKey,
                    InputStream = sourceStream,

                    // ⚠️ The SDK closes the source stream by default. The CALLER owns it here, and a
                    // closed stream cannot be retried with the data still in hand.
                    AutoCloseStream = false,
                };

                if (!string.IsNullOrWhiteSpace(contentType))
                    request.ContentType = contentType;

                PutObjectResponse response = _s3Client.PutObjectAsync(request).Result;

                return S3Result.Success((int)response.HttpStatusCode);
            }
            catch (Exception exc)
            {
                return Describe("put", fileKey, exc);
            }
        }

        public S3Result Get(string fileKey, string bucketName, Stream destination)
        {
            try
            {
                GetObjectRequest request = new GetObjectRequest()
                {
                    BucketName = bucketName,
                    Key = fileKey,
                };

                using (GetObjectResponse response = _s3Client.GetObjectAsync(request).Result)
                {
                    response.ResponseStream.CopyTo(destination);

                    destination.Flush();

                    return S3Result.Success((int)response.HttpStatusCode);
                }
            }
            catch (Exception exc)
            {
                return Describe("get", fileKey, exc);
            }
        }

        public S3Result Delete(string fileKey, string bucketName)
        {
            try
            {
                DeleteObjectRequest request = new DeleteObjectRequest()
                {
                    BucketName = bucketName,
                    Key = fileKey,
                };

                DeleteObjectResponse response = _s3Client.DeleteObjectAsync(request).Result;

                return S3Result.Success((int)response.HttpStatusCode);
            }
            catch (Exception exc)
            {
                return Describe("delete", fileKey, exc);
            }
        }

        // ------------------------------------------------ the original surface, over the same paths

        public IList<string> GetAvailableFileKeys(string bucketName)
        {
            IList<string> keys = new List<string>();

            foreach (S3ObjectInfo info in ListObjects(bucketName))
                keys.Add(info.Key);

            return keys;
        }

        public bool GetObject(string fileKey, string destinationPath, string bucketName)
        {
            try
            {
                // ⚠️ Create, not OpenWrite: OpenWrite leaves the tail of a longer file that used to be
                // at this path, so re-fetching a SHORTER object keeps stale bytes on the end of it.
                using (FileStream file = File.Create(destinationPath))
                {
                    return Get(fileKey, bucketName, file).Ok;
                }
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to get object from S3 storage", exc);

                return false;
            }
        }

        public bool GetObject(string fileKey, string bucketName, out Stream result)
        {
            MemoryStream buffer = new MemoryStream();

            S3Result outcome = Get(fileKey, bucketName, buffer);

            if (!outcome.Ok)
            {
                buffer.Dispose();

                result = null;

                return false;
            }

            buffer.Position = 0;

            result = buffer;

            return true;
        }

        public bool PutObject(string fileKey, string sourceFileLocation, string bucketName)
        {
            try
            {
                using (FileStream source = File.OpenRead(sourceFileLocation))
                {
                    return Put(fileKey, bucketName, source, ContentTypeFor(sourceFileLocation)).Ok;
                }
            }
            catch (Exception exc)
            {
                Logging.Error("Failed to put object to S3 storage", exc);

                return false;
            }
        }

        public bool PutObject(string fileKey, string bucketName, Stream sourceStream, bool closeWhenDone)
        {
            try
            {
                return Put(fileKey, bucketName, sourceStream, null).Ok;
            }
            finally
            {
                // ⚠️ Closed AFTER the attempt. Closing first — which is what this did — means a failed
                // upload has already thrown the data away.
                if (closeWhenDone && sourceStream != null)
                {
                    try { sourceStream.Close(); }
                    catch (Exception) { /* nothing useful to do about a stream that will not close */ }
                }
            }
        }

        // ------------------------------------------------ helpers

        /// <summary>
        /// The content type for a file, so a browser DOWNLOADS a document sensibly instead of being
        /// handed everything as an opaque octet-stream. Deliberately a short list: an unknown
        /// extension gets no type at all rather than a wrong one.
        /// </summary>
        internal static string ContentTypeFor(string fileName)
        {
            string extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();

            switch (extension)
            {
                case ".pdf": return "application/pdf";
                case ".txt": return "text/plain";
                case ".md": return "text/markdown";
                case ".csv": return "text/csv";
                case ".json": return "application/json";
                case ".xml": return "application/xml";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".webp": return "image/webp";
                case ".svg": return "image/svg+xml";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".zip": return "application/zip";
                case ".7z": return "application/x-7z-compressed";
                default: return "";
            }
        }

        /// <summary>
        /// Turn an exception into something an operator can act on.
        ///
        /// ⚠️ The distinction that matters: an <see cref="AmazonS3Exception"/> means the request
        /// REACHED the store and was refused (403 wrong key, 404 wrong object, 409 …), while any other
        /// exception means it never got there at all (DNS, refused socket, timeout). Those need
        /// opposite fixes, and both used to arrive as a bare `false`.
        /// </summary>
        private static S3Result Describe(string operation, string fileKey, Exception exc)
        {
            Logging.Error($"Failed to {operation} object [{fileKey}] in the S3 store", exc);

            AmazonS3Exception s3 = exc as AmazonS3Exception;

            if (s3 != null)
            {
                return S3Result.Failure(
                    $"{operation} '{fileKey}': {s3.Message}",
                    (int)s3.StatusCode,
                    s3.ErrorCode);
            }

            return S3Result.Failure($"{operation} '{fileKey}': the store was not reached — {exc.Message}", 0, "");
        }
        #endregion
    }
}

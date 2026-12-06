using System;

namespace Fe.Core.Interfaces.S3
{
    /// <summary>
    /// The outcome of one object-store operation, with enough detail to SHOW someone.
    ///
    /// ⚠️ The bool returns on <see cref="IS3Client"/> are not enough to build a UI on: every failure —
    /// a wrong key, a refused credential, an unreachable host, a bucket that does not exist — arrives
    /// as `false` with the reason only in a log the operator cannot see. A file manager has to say
    /// which of those happened, so the richer calls return this instead.
    /// </summary>
    public sealed class S3Result
    {
        public bool Ok { get; set; }

        /// <summary>The HTTP status, or 0 when the request never got that far (DNS, socket, timeout).</summary>
        public int StatusCode { get; set; }

        /// <summary>The provider's own error code when it gave one, e.g. `NoSuchKey`, `AccessDenied`.</summary>
        public string ErrorCode { get; set; } = "";

        /// <summary>A sentence fit to put in front of an operator.</summary>
        public string Message { get; set; } = "";

        public static S3Result Success(int statusCode = 200)
            => new S3Result { Ok = true, StatusCode = statusCode, Message = "ok" };

        public static S3Result Failure(string message, int statusCode = 0, string errorCode = "")
            => new S3Result { Ok = false, StatusCode = statusCode, ErrorCode = errorCode ?? "", Message = message ?? "failed" };

        public override string ToString()
            => Ok ? $"ok ({StatusCode})" : $"{Message} (HTTP {StatusCode}{(string.IsNullOrEmpty(ErrorCode) ? "" : ", " + ErrorCode)})";
    }
}

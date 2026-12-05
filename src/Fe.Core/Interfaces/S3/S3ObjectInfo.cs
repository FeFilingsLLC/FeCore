using System;

namespace Fe.Core.Interfaces.S3
{
    /// <summary>
    /// One stored object, as the store describes it.
    ///
    /// ⚠️ Keys alone are not a listing. A file manager needs the size and the date to be usable at
    /// all — "which of these is the EIN letter" is answered by the name and the date, and "how much
    /// is in here" by the sizes — and the store already sends all of it in the listing it was asked
    /// for, so fetching only the keys throws away what cost nothing to keep.
    /// </summary>
    public sealed class S3ObjectInfo
    {
        public string Key { get; set; } = "";

        public long Size { get; set; }

        public DateTimeOffset LastModified { get; set; }

        public string ETag { get; set; } = "";

        public override string ToString() => $"{Key} ({Size:N0} bytes, {LastModified:yyyy-MM-dd HH:mm})";
    }
}

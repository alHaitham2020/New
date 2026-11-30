using System;

namespace ISoft.RichEdit.Packaging
{
    /// <summary>A successfully read package: parsed metadata plus the raw document bytes.</summary>
    public sealed class ZipPackage<TMetadata> where TMetadata : class
    {
        public TMetadata Metadata { get; }

        public byte[] Document { get; }

        public ZipPackage(TMetadata metadata, byte[] document)
        {
            Metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
            Document = document ?? throw new ArgumentNullException(nameof(document));
        }
    }
}

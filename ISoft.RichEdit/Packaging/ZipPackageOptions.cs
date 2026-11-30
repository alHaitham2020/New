using System;
using System.IO.Compression;
using System.Text.Json;

namespace ISoft.RichEdit.Packaging
{
    /// <summary>
    /// Configuration for a <see cref="ZipPackageSerializer"/>. One options instance describes one package format.
    /// Immutable and safe to share across threads.
    /// </summary>
    public sealed class ZipPackageOptions
    {
        /// <summary>Entry name used for the JSON metadata.</summary>
        public string MetadataEntryName { get; init; } = "metadata.json";

        /// <summary>Entry name used for the opaque document payload.</summary>
        public string DocumentEntryName { get; init; } = "document.bin";

        /// <summary>Compression level for the metadata entry.</summary>
        public CompressionLevel MetadataCompression { get; init; } = CompressionLevel.Optimal;

        /// <summary>Compression level for the document entry.</summary>
        public CompressionLevel DocumentCompression { get; init; } = CompressionLevel.NoCompression;

        /// <summary>JSON options used for the metadata entry.</summary>
        public JsonSerializerOptions JsonOptions { get; init; } = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Highest schema version this application understands. Packages with a higher version are rejected
        /// (only checked when the metadata type implements <see cref="IVersionedPackageMetadata"/>).
        /// </summary>
        public int CurrentSchemaVersion { get; init; } = 1;

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(MetadataEntryName))
                throw new ArgumentException("MetadataEntryName must not be empty.", nameof(MetadataEntryName));
            if (string.IsNullOrWhiteSpace(DocumentEntryName))
                throw new ArgumentException("DocumentEntryName must not be empty.", nameof(DocumentEntryName));
            if (string.Equals(MetadataEntryName, DocumentEntryName, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Metadata and document entry names must differ.");
            if (CurrentSchemaVersion < 0)
                throw new ArgumentOutOfRangeException(nameof(CurrentSchemaVersion));
        }
    }
}

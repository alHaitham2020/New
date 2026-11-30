using System;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Packaging
{
    /// <summary>
    /// Thread-safe, instance-based serializer for zip packages. Holds no mutable state; a single instance
    /// may be used across an entire application (register it as a singleton).
    /// </summary>
    public sealed class ZipPackageSerializer : IZipPackageSerializer
    {
        private const int CopyBufferSize = 81920;

        public ZipPackageOptions Options { get; }

        public ZipPackageSerializer(ZipPackageOptions? options = null)
        {
            Options = options ?? new ZipPackageOptions();
            Options.Validate();
        }

        // ---------- Serialize ----------

        public byte[] Serialize<TMetadata>(TMetadata metadata, byte[] document) where TMetadata : class
        {
            if (document is null) throw new ArgumentNullException(nameof(document));
            using var docStream = new MemoryStream(document, writable: false);
            return Serialize(metadata, docStream);
        }

        public byte[] Serialize<TMetadata>(TMetadata metadata, Stream document) where TMetadata : class
        {
            ValidateArgs(metadata, document);

            using var buffer = new MemoryStream();
            using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
            {
                ZipArchiveEntry metaEntry = archive.CreateEntry(Options.MetadataEntryName, Options.MetadataCompression);
                using (Stream metaStream = metaEntry.Open())
                {
                    JsonSerializer.Serialize(metaStream, metadata, Options.JsonOptions);
                }

                ZipArchiveEntry docEntry = archive.CreateEntry(Options.DocumentEntryName, Options.DocumentCompression);
                using (Stream docStream = docEntry.Open())
                {
                    document.CopyTo(docStream);
                }
            }

            return buffer.ToArray();
        }

        public async Task<byte[]> SerializeAsync<TMetadata>(
            TMetadata metadata,
            Stream document,
            CancellationToken cancellationToken = default) where TMetadata : class
        {
            ValidateArgs(metadata, document);

            using var buffer = new MemoryStream();
            using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
            {
                ZipArchiveEntry metaEntry = archive.CreateEntry(Options.MetadataEntryName, Options.MetadataCompression);
                using (Stream metaStream = metaEntry.Open())
                {
                    await JsonSerializer.SerializeAsync(metaStream, metadata, Options.JsonOptions, cancellationToken)
                        .ConfigureAwait(false);
                }

                ZipArchiveEntry docEntry = archive.CreateEntry(Options.DocumentEntryName, Options.DocumentCompression);
                using (Stream docStream = docEntry.Open())
                {
                    await document.CopyToAsync(docStream, CopyBufferSize, cancellationToken).ConfigureAwait(false);
                }
            }

            return buffer.ToArray();
        }

        // ---------- Deserialize ----------

        public ZipPackage<TMetadata> Deserialize<TMetadata>(byte[] packageBytes) where TMetadata : class
        {
            if (packageBytes is null) throw new ArgumentNullException(nameof(packageBytes));
            using var stream = new MemoryStream(packageBytes, writable: false);
            return Deserialize<TMetadata>(stream);
        }

        public ZipPackage<TMetadata> Deserialize<TMetadata>(Stream packageStream) where TMetadata : class
        {
            if (packageStream is null) throw new ArgumentNullException(nameof(packageStream));

            try
            {
                using var archive = new ZipArchive(packageStream, ZipArchiveMode.Read, leaveOpen: true);
                TMetadata metadata = ReadMetadataFromArchive<TMetadata>(archive);
                ZipArchiveEntry docEntry = archive.GetEntry(Options.DocumentEntryName)
                    ?? throw new ZipPackageException(
                        ZipPackageError.MissingEntry,
                        $"The package has no '{Options.DocumentEntryName}' entry.");

                byte[] document;
                using (Stream docStream = docEntry.Open())
                using (var copy = new MemoryStream())
                {
                    docStream.CopyTo(copy);
                    document = copy.ToArray();
                }

                return new ZipPackage<TMetadata>(metadata, document);
            }
            catch (ZipPackageException) { throw; }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException)
            {
                throw new ZipPackageException(ZipPackageError.Damaged, "The package is damaged.", ex);
            }
        }

        public async Task<ZipPackage<TMetadata>> DeserializeAsync<TMetadata>(
            Stream packageStream,
            CancellationToken cancellationToken = default) where TMetadata : class
        {
            if (packageStream is null) throw new ArgumentNullException(nameof(packageStream));

            try
            {
                using var archive = new ZipArchive(packageStream, ZipArchiveMode.Read, leaveOpen: true);
                TMetadata metadata = await ReadMetadataFromArchiveAsync<TMetadata>(archive, cancellationToken)
                    .ConfigureAwait(false);
                ZipArchiveEntry docEntry = archive.GetEntry(Options.DocumentEntryName)
                    ?? throw new ZipPackageException(
                        ZipPackageError.MissingEntry,
                        $"The package has no '{Options.DocumentEntryName}' entry.");

                byte[] document;
                using (Stream docStream = docEntry.Open())
                using (var copy = new MemoryStream())
                {
                    await docStream.CopyToAsync(copy, CopyBufferSize, cancellationToken).ConfigureAwait(false);
                    document = copy.ToArray();
                }

                return new ZipPackage<TMetadata>(metadata, document);
            }
            catch (ZipPackageException) { throw; }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException)
            {
                throw new ZipPackageException(ZipPackageError.Damaged, "The package is damaged.", ex);
            }
        }

        // ---------- Metadata only ----------

        public TMetadata ReadMetadata<TMetadata>(byte[] packageBytes) where TMetadata : class
        {
            if (packageBytes is null) throw new ArgumentNullException(nameof(packageBytes));
            using var stream = new MemoryStream(packageBytes, writable: false);
            return ReadMetadata<TMetadata>(stream);
        }

        public TMetadata ReadMetadata<TMetadata>(Stream packageStream) where TMetadata : class
        {
            if (packageStream is null) throw new ArgumentNullException(nameof(packageStream));

            try
            {
                using var archive = new ZipArchive(packageStream, ZipArchiveMode.Read, leaveOpen: true);
                return ReadMetadataFromArchive<TMetadata>(archive);
            }
            catch (ZipPackageException) { throw; }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException)
            {
                throw new ZipPackageException(ZipPackageError.Damaged, "The package is damaged.", ex);
            }
        }

        public async Task<TMetadata> ReadMetadataAsync<TMetadata>(
            Stream packageStream,
            CancellationToken cancellationToken = default) where TMetadata : class
        {
            if (packageStream is null) throw new ArgumentNullException(nameof(packageStream));

            try
            {
                using var archive = new ZipArchive(packageStream, ZipArchiveMode.Read, leaveOpen: true);
                return await ReadMetadataFromArchiveAsync<TMetadata>(archive, cancellationToken).ConfigureAwait(false);
            }
            catch (ZipPackageException) { throw; }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException)
            {
                throw new ZipPackageException(ZipPackageError.Damaged, "The package is damaged.", ex);
            }
        }

        // ---------- Try* helpers (no exceptions) ----------

        public bool TryDeserialize<TMetadata>(
            byte[] packageBytes,
            out ZipPackage<TMetadata> package,
            out ZipPackageException error) where TMetadata : class
        {
            try
            {
                package = Deserialize<TMetadata>(packageBytes);
                error = null;
                return true;
            }
            catch (ZipPackageException ex)
            {
                package = null;
                error = ex;
                return false;
            }
        }

        public bool TryReadMetadata<TMetadata>(
            byte[] packageBytes,
            out TMetadata metadata,
            out ZipPackageException error) where TMetadata : class
        {
            try
            {
                metadata = ReadMetadata<TMetadata>(packageBytes);
                error = null;
                return true;
            }
            catch (ZipPackageException ex)
            {
                metadata = null;
                error = ex;
                return false;
            }
        }

        // ---------- Internals ----------

        private TMetadata ReadMetadataFromArchive<TMetadata>(ZipArchive archive) where TMetadata : class
        {
            ZipArchiveEntry entry = archive.GetEntry(Options.MetadataEntryName)
                ?? throw new ZipPackageException(
                    ZipPackageError.MissingEntry,
                    $"The package has no '{Options.MetadataEntryName}' entry.");

            using Stream stream = entry.Open();
            TMetadata metadata = JsonSerializer.Deserialize<TMetadata>(stream, Options.JsonOptions)
                ?? throw new ZipPackageException(ZipPackageError.Damaged, "The metadata entry is empty.");

            EnsureVersionSupported(metadata);
            return metadata;
        }

        private async Task<TMetadata> ReadMetadataFromArchiveAsync<TMetadata>(
            ZipArchive archive,
            CancellationToken cancellationToken) where TMetadata : class
        {
            ZipArchiveEntry entry = archive.GetEntry(Options.MetadataEntryName)
                ?? throw new ZipPackageException(
                    ZipPackageError.MissingEntry,
                    $"The package has no '{Options.MetadataEntryName}' entry.");

            using Stream stream = entry.Open();
            TMetadata? metadata = await JsonSerializer
                .DeserializeAsync<TMetadata>(stream, Options.JsonOptions, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new ZipPackageException(ZipPackageError.Damaged, "The metadata entry is empty.");

            EnsureVersionSupported(metadata);
            return metadata;
        }

        private void EnsureVersionSupported<TMetadata>(TMetadata metadata) where TMetadata : class
        {
            if (metadata is IVersionedPackageMetadata versioned &&
                versioned.SchemaVersion > Options.CurrentSchemaVersion)
            {
                throw new ZipPackageException(
                    ZipPackageError.UnsupportedSchemaVersion,
                    "This package was saved by a newer version of the application.");
            }
        }

        private static void ValidateArgs<TMetadata>(TMetadata metadata, Stream document) where TMetadata : class
        {
            if (metadata is null) throw new ArgumentNullException(nameof(metadata));
            if (document is null) throw new ArgumentNullException(nameof(document));
        }
    }
}

using ISoft.RichReports.Core.Templates.Export;
using ISoft.Utils.Helpers;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportTemplatePackageSaver
    {
        RichReportTemplateSaveResult SaveToPayload(RichReportTemplatePackage package);

        Task<RichReportTemplateSaveResult> SaveToFileAsync(
            RichReportTemplatePackage package,
            string filePath,
            bool overwrite = true,
            CancellationToken ct = default);

        Task<RichReportTemplateSaveResult> SaveToStreamAsync(
            RichReportTemplatePackage package,
            Stream stream,
            bool leaveOpen = true,
            CancellationToken ct = default);
    }

    public sealed class RichReportTemplatePackageSaver : IRichReportTemplatePackageSaver
    {
        public RichReportTemplateSaveResult SaveToPayload(RichReportTemplatePackage package)
        {
            if (package is null) throw new ArgumentNullException(nameof(package));

            ValidatePackage(package);

            var payload = JsonSerializationHelper.SerializeToJson(package);
            if (string.IsNullOrEmpty(payload))
            {
                throw new InvalidOperationException(
                    "Template save produced an empty payload. Check the JSON serializer configuration.");
            }

            return new RichReportTemplateSaveResult(
                payload,
                Encoding.UTF8.GetByteCount(payload));
        }

        public async Task<RichReportTemplateSaveResult> SaveToFileAsync(
            RichReportTemplatePackage package,
            string filePath,
            bool overwrite = true,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path must not be empty.", nameof(filePath));

            var fullPath = Path.GetFullPath(filePath);
            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                throw new DirectoryNotFoundException(
                    $"Save directory does not exist: '{directory}'.");

            if (!overwrite && File.Exists(fullPath))
                throw new IOException(
                    $"File already exists and overwrite was set to false: '{fullPath}'.");

            // Build the payload first — if serialization fails, we never touch the disk.
            var result = SaveToPayload(package);

            await Task.Run(() => File.WriteAllText(fullPath, result.Payload, Encoding.UTF8), ct)
                      .ConfigureAwait(false);

            return result;
        }

        public async Task<RichReportTemplateSaveResult> SaveToStreamAsync(
            RichReportTemplatePackage package,
            Stream stream,
            bool leaveOpen = true,
            CancellationToken ct = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (!stream.CanWrite)
                throw new ArgumentException("Stream must be writable.", nameof(stream));

            // Build the payload first — if serialization fails, we never write a byte.
            var result = SaveToPayload(package);

            var writer = new StreamWriter(stream, Encoding.UTF8, bufferSize: 4096, leaveOpen: leaveOpen);
            try
            {
                await writer.WriteAsync(result.Payload).ConfigureAwait(false);
                await writer.FlushAsync().ConfigureAwait(false);
            }
            finally
            {
                // Dispose flushes but respects leaveOpen, so the caller's stream is
                // only closed when they asked for it.
                await writer.DisposeAsync().ConfigureAwait(false);
            }

            return result;
        }

        private static void ValidatePackage(RichReportTemplatePackage package)
        {
            if (package.SchemaVersion <= 0)
                throw new InvalidOperationException(
                    "Cannot save template package: schema version is not set.");

            if (package.Template is null)
                throw new InvalidOperationException(
                    "Cannot save template package: template is missing.");

            if (string.IsNullOrWhiteSpace(package.Template.Name))
                throw new InvalidOperationException(
                    "Cannot save template package: template has no name.");

            if (string.IsNullOrWhiteSpace(package.Template.Version))
                throw new InvalidOperationException(
                    $"Cannot save template package '{package.Template.Name}': version is not set.");
        }
    }
}

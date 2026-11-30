using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.Utils.Helpers;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportTemplatePackageLoader
    {
        RichReportTemplatePackage LoadFromPayload(string payload);

        Task<RichReportTemplatePackage> LoadFromFileAsync(string filePath, CancellationToken ct = default);

        Task<RichReportTemplatePackage> LoadFromStreamAsync(Stream stream, CancellationToken ct = default);
    }

    public sealed class RichReportTemplatePackageLoader : IRichReportTemplatePackageLoader
    {
        public RichReportTemplatePackage LoadFromPayload(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload))
                throw new RichTemplateImportException(
                    "Payload must not be empty.", TemplateImportFailureReason.MalformedPayload);

            RichReportTemplatePackage package;
            try
            {
                package = JsonSerializationHelper.DeserializeFromJson<RichReportTemplatePackage>(payload);
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException
                                          or System.Runtime.Serialization.SerializationException)
            {
                throw new RichTemplateImportException(
                    "Payload is not valid JSON.", TemplateImportFailureReason.MalformedPayload, ex);
            }

            return package ?? throw new RichTemplateImportException(
                "Payload did not contain a template package.", TemplateImportFailureReason.MalformedPayload);
        }

        public async Task<RichReportTemplatePackage> LoadFromFileAsync(string filePath, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path must not be empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new RichTemplateImportException(
                    $"Template file not found: '{filePath}'.", TemplateImportFailureReason.MalformedPayload);

            string payload;
            try
            {
                payload = await Task.Run(()=> File.ReadAllText(filePath, Encoding.UTF8),ct).ConfigureAwait(false);
            }
            catch (IOException ex)
            {
                throw new RichTemplateImportException(
                    $"Failed to read template file: '{filePath}'.",
                    TemplateImportFailureReason.MalformedPayload, ex);
            }

            return LoadFromPayload(payload);
        }

        public async Task<RichReportTemplatePackage> LoadFromStreamAsync(Stream stream, CancellationToken ct = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));

            using var reader = new StreamReader(
                stream, Encoding.UTF8,
                detectEncodingFromByteOrderMarks: true,
                bufferSize: 4096,
                leaveOpen: true);

            var payload = await reader.ReadToEndAsync().ConfigureAwait(false);
            return LoadFromPayload(payload);
        }
    }
}

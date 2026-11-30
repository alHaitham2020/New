using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Validation;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Export
{
    public sealed class RichReportTemplateExporter : IRichReportTemplateExporter
    {
        private readonly IRichReportTemplatePackageSaver _saver;

        public RichReportTemplateExporter(IRichReportTemplatePackageSaver saver = null)
        {
            _saver = saver ?? new RichReportTemplatePackageSaver();
        }

        public RichReportTemplateExportResult Export(
            IRichReportTemplateExportInfoProvider infoProvider,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(infoProvider, nameof(infoProvider));
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            options ??= RichTemplatePackageExportOptions.Default;

            ValidateInputs(template, options);

            var package = BuildExportPackage(infoProvider, template, options);

            // Single serialization point — and single place that writes bytes.
            var saveResult =  _saver.SaveToPayload(package);
            if (saveResult == null) return null;
                 
            return new RichReportTemplateExportResult(
               saveResult.Payload,
               package,
               saveResult.PayloadByteLength);
        }

        public async Task<RichReportTemplateExportResult> ExportToFileAsync(
            string filePath,
            IRichReportTemplateExportInfoProvider infoProvider,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null,
            bool overwrite = true,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path must not be empty.", nameof(filePath));

            ArgumentGuardHelper.ArgumentNotNull(infoProvider, nameof(infoProvider));
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            options ??= RichTemplatePackageExportOptions.Default;

            ValidateInputs(template, options);

            var package = BuildExportPackage(infoProvider, template, options);

            var saveResult = await _saver.SaveToFileAsync(package, filePath, overwrite, ct).ConfigureAwait(false);
            if (saveResult == null) return null;

            return new RichReportTemplateExportResult(
               saveResult.Payload,
               package,
               saveResult.PayloadByteLength);
        }

        public async Task<RichReportTemplateExportResult> ExportToStreamAsync(
            Stream stream,
            IRichReportTemplateExportInfoProvider infoProvider,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null,
            bool leaveOpen = true,
            CancellationToken ct = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (!stream.CanWrite)
                throw new ArgumentException("Stream must be writable.", nameof(stream));

            ArgumentGuardHelper.ArgumentNotNull(infoProvider, nameof(infoProvider));
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            options ??= RichTemplatePackageExportOptions.Default;

            ValidateInputs(template, options);

            var package = BuildExportPackage(infoProvider, template, options);

            var saveResult =  await _saver.SaveToStreamAsync(package, stream, leaveOpen, ct).ConfigureAwait(false);

            if (saveResult == null) return null;

            return new RichReportTemplateExportResult(
               saveResult.Payload,
               package,
               saveResult.PayloadByteLength);
        }

        // ---------------------------------------------------------------------
        // Helpers (unchanged)
        // ---------------------------------------------------------------------

        private static void ValidateInputs(IRichReportTemplate template, RichTemplatePackageExportOptions options)
        {
            if (string.IsNullOrWhiteSpace(template.Name))
                throw new InvalidOperationException(
                    "Cannot export a template that has no name.");

            if (options.RequireContent && (template.Content is null || template.Content.Length == 0))
                throw new InvalidOperationException(
                    $"Cannot export template '{template.Name}': content is empty.");

            if (string.IsNullOrWhiteSpace(template.Version))
                throw new InvalidOperationException(
                    $"Cannot export template '{template.Name}': version is not set. " +
                    "Stamp it via RichReportTemplateUpgradeManager before exporting.");
        }

        private static RichReportTemplatePackage BuildExportPackage(
            IRichReportTemplateExportInfoProvider infoProvider,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options)
        {
            var templateSnapshot = BuildTemplateSnapshot(template, options);
            var reportInfo = infoProvider.ReportInfo;
            var appInfo = infoProvider.AppInfo;

            return new RichReportTemplatePackage
            {
                SchemaVersion = RichReportTemplatePackage.CurrentSchemaVersion,
                PackageId = infoProvider.GetUniqueId(),
                ReportExportData = new RichReportExportData
                {
                    Id = reportInfo.Id,
                },
                AppExportData = new RichReportAppExportData
                {
                    AppId = appInfo.AppId,
                    AppName = appInfo.AppName,
                    AppVersion = appInfo.AppVersion,
                },
                CalculatedFields = options.IncludeCalculatedFields
                    ? infoProvider.GetCalculatedFields()
                                  .Select(x => new RichReportCalculatedFieldInfo(x))
                                  .ToList()
                    : new List<RichReportCalculatedFieldInfo>(),
                Template = templateSnapshot,
                ExportDateUtc = DateTime.UtcNow,
                ContentChecksum = options.IncludeChecksum && templateSnapshot.Content != null
                    ? TemplateHashing.ComputeTemplateContentChecksum(templateSnapshot.Content)
                    : null,
            };
        }

        private static RichReportTemplate BuildTemplateSnapshot(
            IRichReportTemplate source,
            RichTemplatePackageExportOptions options)
        {
            return new RichReportTemplate
            {
                Id = source.Id,
                Name = source.Name,
                Version = source.Version,
                Content = options.IncludeContent ? source.Content : null,
                Thumbnail = options.IncludeThumbnail ? source.Thumbnail : null,
            };
        }
    }
}

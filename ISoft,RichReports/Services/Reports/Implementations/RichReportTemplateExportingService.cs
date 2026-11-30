using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Export;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using System.IO;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    public class RichReportTemplateExportingService : IRichReportTemplateExportingService
    {
        private readonly IRichReport _report;
        private readonly IRichReportTemplateExporter _exporter;

        public RichReportTemplateExportingService(
            IRichReport report,
            IRichReportTemplateExporter exporter = null)
        {
            _report = report;
            _exporter = exporter ?? new RichReportTemplateExporter();
        }

        public RichReportTemplateExportResult Export(
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null)
        {
            return _exporter.Export(CreateExportInfoProvider(), template, options);
        }

        public Task<RichReportTemplateExportResult> ExportToFileAsync(
            string filePath,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null,
            bool overwrite = true)
        {
            return _exporter.ExportToFileAsync(filePath, CreateExportInfoProvider(), template, options, overwrite);
        }

        public async Task<bool> ShowExportDialogAsync(
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null,
            bool overwrite = true)
        {
            if (RichImportExportDialogsHelper.TryShowExportDialog(template, out var fileName))
            {
                var exportResult = await ExportToFileAsync(fileName, template, options);
                return exportResult != null;
            }

            return false;
        }

        public Task<RichReportTemplateExportResult> ExportToStreamAsync(
            Stream stream,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null,
            bool leaveOpen = true)
        {
            return _exporter.ExportToStreamAsync(stream, CreateExportInfoProvider(), template, options);
        }

        private RichReportTemplateExportInfoProvider CreateExportInfoProvider()
        {
            return new RichReportTemplateExportInfoProvider(_report);
        }
    }
}

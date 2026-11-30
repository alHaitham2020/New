using DevExpress.XtraPrinting;
using ISoft.RichEdit.Preview;
using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Printing;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.Utils.Helpers;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    /// <summary>
    /// Printing workflow for one report. Create it from IRichReportPrintingServiceFactory and dispose it
    /// when the calling operation is complete.
    /// </summary>
    public sealed class RichReportPrintingService : IRichReportPrintingService
    {
        private readonly IRichReport _report;
        private readonly IRichReportPrintManager _printManager;

        public RichReportPrintingService(IRichReport report, IRichReportPrintManager printManager)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
            _printManager = printManager ?? throw new ArgumentNullException(nameof(printManager));
        }

        public RichReportPrintingService(IRichReport report)
            : this(report, new RichReportPrintManager(report, new RichDocumentPreviewServerFactory()))
        {

        }

        public async Task ShowPrintPreviewAsync(IRichReportTemplate template, string title = null)
        {
            ValidateTemplate(template);
            await _printManager.ShowPrintPreviewAsync(template, title ?? template.GetPreviewTitle());
        }

        public async Task ShowPrintDialogAsync(IRichReportTemplate template)
        {
            ValidateTemplate(template);
            await _printManager.ShowPrintDialogAsync(template);
        }

        public async Task PrintDirectAsync(IRichReportTemplate template)
        {
            ValidateTemplate(template);
            await _printManager.PrintAsync(template);
        }

        public async Task ExportAsync(
            IRichReportTemplate template,
            ExportFormat format,
            string defaultFileName = null)
        {
            ValidateTemplate(template);

            var fileName = defaultFileName;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                fileName = GenerateExportFileName();
            }

            await _printManager.ExportAsync(template, format, fileName);
        }

        public async Task ShowPrintPreviewAsync(Guid? templateKey, string title = null)
        {
            await ExecuteForTemplateAsync(templateKey, template => ShowPrintPreviewAsync(template, title), "Failed to show report preview");
        }

        public async Task ShowPrintDialogAsync(Guid? templateKey)
        {
            await ExecuteForTemplateAsync(templateKey, ShowPrintDialogAsync, "Failed to show print dialog");
        }

        public async Task PrintDirectAsync(Guid? templateKey)
        {
            await ExecuteForTemplateAsync(templateKey, PrintDirectAsync, "Failed to print report");
        }

        public async Task ExportAsync(Guid? templateKey, ExportFormat format, string defaultFileName = null)
        {
            await ExecuteForTemplateAsync(
                templateKey,
                template => ExportAsync(template, format, defaultFileName),
                "Failed to export report");
        }

        private async Task ExecuteForTemplateAsync(
            Guid? templateKey,
            Func<IRichReportTemplate, Task> operation,
            string errorMessage)
        {
            try
            {
                var template = await _report.GetRequiredService<IRichReportTemplateLoadService>().LoadAsync(templateKey);
                
                ValidateTemplate(template);

                await operation(template);
            }
            catch (Exception ex)
            {
                throw new RichOperationException(errorMessage, ex);
            }
        }

        private static void ValidateTemplate(IRichReportTemplate template)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));
        }

        private string GenerateExportFileName()
        {
            return $"{DateTimeUtilityHelper.GetFullClearCurrentDateTime()}_{_report.ReportInfo.Title}";
        }
    }
}

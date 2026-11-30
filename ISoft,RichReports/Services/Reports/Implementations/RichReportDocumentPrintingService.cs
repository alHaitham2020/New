using DevExpress.XtraPrinting;
using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Printing;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichEdit.Preview;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    /// <summary>Printing workflow scoped to one report document.</summary>
    public sealed class RichReportDocumentPrintingService : IRichReportPrintingService
    {
        private readonly IRichReportDocument _document;
        private readonly IRichReportPrintManager _printManager;

        public RichReportDocumentPrintingService(IRichReportDocument document, IRichReportPrintManager printManager)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _printManager = printManager ?? throw new ArgumentNullException(nameof(printManager));
        }

        public RichReportDocumentPrintingService(IRichReportDocument document)
            : this(document, new RichReportDocumentPrintManager(document, new RichDocumentPreviewServerFactory()))
        {
        }

        public Task ShowPrintPreviewAsync(IRichReportTemplate template, string title = null)
            => ExecuteAsync(template, t => _printManager.ShowPrintPreviewAsync(t, title), "Failed to show report preview");

        public Task ShowPrintDialogAsync(IRichReportTemplate template)
            => ExecuteAsync(template, _printManager.ShowPrintDialogAsync, "Failed to show print dialog");

        public Task PrintDirectAsync(IRichReportTemplate template)
            => ExecuteAsync(template, _printManager.PrintAsync, "Failed to print report");

        public Task ExportAsync(IRichReportTemplate template, ExportFormat format, string defaultFileName = null)
            => ExecuteAsync(template, t => _printManager.ExportAsync(t, format, defaultFileName), "Failed to export report");

        public Task ShowPrintPreviewAsync(Guid? templateKey, string title = null)
            => Task.FromException(new NotSupportedException("Load a template through the model before printing a document."));

        public Task ShowPrintDialogAsync(Guid? templateKey)
            => Task.FromException(new NotSupportedException("Load a template through the model before printing a document."));

        public Task PrintDirectAsync(Guid? templateKey)
            => Task.FromException(new NotSupportedException("Load a template through the model before printing a document."));

        public Task ExportAsync(Guid? templateKey, ExportFormat format, string defaultFileName = null)
            => Task.FromException(new NotSupportedException("Load a template through the model before printing a document."));

        private async Task ExecuteAsync(IRichReportTemplate template, Func<IRichReportTemplate, Task> operation, string message)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            try
            {
                await operation(template);
            }
            catch (RichOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RichOperationException(message, ex);
            }
        }
    }
}

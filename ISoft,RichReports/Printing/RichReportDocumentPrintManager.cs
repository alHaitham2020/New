using DevExpress.XtraPrinting;
using ISoft.RichEdit.Abstractions;
using ISoft.RichEdit.Preview;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Helpers;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Printing
{
    /// <summary>
    /// Executes print operations against a template-specific document. All editor and
    /// rendering services are resolved from that document, while shared data comes from its model.
    /// </summary>
    public sealed class RichReportDocumentPrintManager : IRichReportPrintManager
    {
        private readonly IRichReportDocument _document;
        private readonly IRichDocumentPreviewServerFactory _previewServerFactory;

        public RichReportDocumentPrintManager(
            IRichReportDocument document,
            IRichDocumentPreviewServerFactory previewServerFactory)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _previewServerFactory = previewServerFactory ?? throw new ArgumentNullException(nameof(previewServerFactory));
        }

        public async Task ShowPrintPreviewAsync(IRichReportTemplate templateSource, string title = null)
        {
            await ExecutePrintOperationAsync(
                templateSource,
                server => server.ShowPrintPreview(title ?? templateSource.GetPreviewTitle()),
                RichReportConstants.PrintingPreview);
        }

        public async Task ShowPrintDialogAsync(IRichReportTemplate templateSource)
        {
            await ExecutePrintOperationAsync(templateSource, server => server.ShowPrintDialog(), RichReportConstants.PrintingDialog);
        }

        public async Task PrintAsync(IRichReportTemplate templateSource)
        {
            await ExecutePrintOperationAsync(templateSource, server => server.Print(), RichReportConstants.Printing);
        }

        public async Task ExportAsync(IRichReportTemplate templateSource, ExportFormat format, string defaultFileName = null)
        {
            var fileName = string.IsNullOrWhiteSpace(defaultFileName)
                ? $"{DateTimeUtilityHelper.GetFullClearCurrentDateTime()}_{_document.Model.ReportInfo.Title}"
                : defaultFileName;

            await ExecutePrintOperationAsync(templateSource, server => server.Export(format, fileName), RichReportConstants.Exporting);
        }

        private async Task ExecutePrintOperationAsync(
            IRichReportTemplate template,
            Action<IRichDocumentPreviewServer> operation,
            string initialMessage)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            var dataSource = _document.Model.DataSource?.Data;
            ArgumentGuardHelper.ArgumentNotNull(dataSource, nameof(dataSource));

            var templateSource = RichDocumentTemplateSource.Create(template, template.Content);
            var waitIndicationService = _document.GetService<IRichEditWaitIndicationService>();
            if (waitIndicationService == null)
                throw new InvalidOperationException("The document does not provide an editor wait-indication service.");

            await waitIndicationService.BeginAsync(initialMessage);
            try
            {
                using (var server = _previewServerFactory.Create(_document))
                {
                    await waitIndicationService.UpdateAsync(RichReportConstants.LoadPrintTemplateContent);
                    await server.LoadTemplateAsync(templateSource);

                    await waitIndicationService.UpdateAsync(RichReportConstants.LoadReportData);
                    await server.FillDataAsync(dataSource);
                    await waitIndicationService.EndAsync();

                    operation(server);
                }
            }
            catch
            {
                await waitIndicationService.EndAsync();
                throw;
            }
        }
    }
}

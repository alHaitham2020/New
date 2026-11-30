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
    public class RichReportPrintManager : IRichReportPrintManager
    {
        private readonly IRichReport _report;
        private readonly IRichDocumentPreviewServerFactory _previewServerFactory;

        public RichReportPrintManager(IRichReport report, IRichDocumentPreviewServerFactory previewServerFactory)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
            _previewServerFactory = previewServerFactory ?? throw new ArgumentNullException(nameof(previewServerFactory));
        }

        public async Task ShowPrintPreviewAsync(IRichReportTemplate templateSource, string title = null)
        {
            await ExecutePrintOperationAsync(
                templateSource,
                async server => server.ShowPrintPreview(title),
                RichReportConstants.PrintingPreview);
        }

        public async Task ShowPrintDialogAsync(IRichReportTemplate templateSource)
        {
            await ExecutePrintOperationAsync(
                templateSource,
                server => server.ShowPrintDialog(),
                RichReportConstants.PrintingDialog
            );
        }

        public async Task PrintAsync(IRichReportTemplate templateSource)
        {
            await ExecutePrintOperationAsync(
                templateSource,
                server => server.Print(),
                RichReportConstants.Printing
            );
        }

        public async Task ExportAsync(IRichReportTemplate templateSource, ExportFormat format, string defaultFileName = null)
        {
            await ExecutePrintOperationAsync(
                templateSource,
                server => server.Export(format, defaultFileName),
                RichReportConstants.Exporting
            );
        }

        private async Task ExecutePrintOperationAsync(
            IRichReportTemplate template,
            Action<IRichDocumentPreviewServer> operation,
            string initialMessage)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            object dataSource = _report.DataSource?.Data;
            ArgumentGuardHelper.ArgumentNotNull(dataSource, nameof(dataSource));

            var templateSource = RichDocumentTemplateSource.Create(template, template.Content);
            var waitIndicationService = _report.GetService<IRichEditWaitIndicationService>();

            await waitIndicationService.BeginAsync(initialMessage);

            try
            {
                using var server = _previewServerFactory.Create(_report);

                await waitIndicationService.UpdateAsync(RichReportConstants.LoadPrintTemplateContent);
                await server.LoadTemplateAsync(templateSource);

                await waitIndicationService.UpdateAsync(RichReportConstants.LoadReportData);
                await server.FillDataAsync(dataSource);
                await waitIndicationService.EndAsync();

                operation(server);
            }
            catch
            {
                await waitIndicationService.EndAsync();
                throw;
            }
        }
    }
}

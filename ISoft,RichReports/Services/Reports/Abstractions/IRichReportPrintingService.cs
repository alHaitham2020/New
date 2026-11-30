using DevExpress.XtraPrinting;
using ISoft.RichReports.Core.Templates.Models;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Abstractions
{
    public interface IRichReportPrintingService
    {
        Task ExportAsync(Guid? templateKey, ExportFormat format, string defaultFileName = null);

        Task ExportAsync(IRichReportTemplate template, ExportFormat format, string defaultFileName = null);

        Task PrintDirectAsync(Guid? templateKey);

        Task PrintDirectAsync(IRichReportTemplate template);

        Task ShowPrintPreviewAsync(Guid? templateKey, string title = null);

        Task ShowPrintPreviewAsync(IRichReportTemplate template, string title = null);

        Task ShowPrintDialogAsync(Guid? templateKey);

        Task ShowPrintDialogAsync(IRichReportTemplate template);
    }
}

using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.Wpf.RichReports.Services.Editor;
using ISoft.Wpf.RichReports.Services.Reports;

namespace ISoft.Wpf.RichReports.Models
{
    /// <summary>
    /// WPF service registrations shared by WPF reports.
    /// </summary>
    public sealed class XpfRichReportManager : RichReportManagerBase
    {
        public XpfRichReportManager(IRichReport report)
            : base(report)
        {

        }

        public new IXpfRichReport Report => base.Report as IXpfRichReport;

        protected override void RegisterPlatformSpecificServices()
        {
            base.RegisterPlatformSpecificServices();

            // editor services
            AddService(typeof(IRichEditWaitIndicationService), new XpfRichWaitIndicationService());
            AddService(typeof(IRichEditDocumentPrintingService), new XpfRichEditDocumentPrintingService());

            // report services
            AddService(typeof(IRichReportDesignerService), new XpfRichReportDesignerService(Report));
        }
    }
}

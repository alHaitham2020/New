using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Services.Editor.Implementations;

namespace ISoft.RichReports.Models.Reports
{
    public sealed class RichReportManager : RichReportManagerBase
    {
        public RichReportManager(IRichReport report)
            : base(report)
        {

        }

        protected override void RegisterPlatformSpecificServices()
        {
            base.RegisterPlatformSpecificServices();

            AddService(typeof(IRichEditWaitIndicationService), new DefaultRichEditWaitIndicationService());
            AddService(typeof(IRichEditDocumentPrintingService), new RichDefaultEditDocumentPrintingService());
        }
    }
}

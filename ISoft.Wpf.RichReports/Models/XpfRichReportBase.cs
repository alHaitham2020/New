using ISoft.RichReports.Context;
using ISoft.RichReports.Models.Reports;

namespace ISoft.Wpf.RichReports.Models
{
    public abstract class XpfRichReportBase<TContext> : RichReportBase<TContext> where TContext : IRichReportContext
    {
        protected XpfRichReportBase(TContext context)
            : base(context)
        {

        }

        protected internal override RichReportManagerBase CreateReportManager()
        {
            return new XpfRichReportManager(this);
        }
    }
}

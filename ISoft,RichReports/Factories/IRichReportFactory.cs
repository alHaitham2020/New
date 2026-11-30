using ISoft.RichReports.Context;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Factories
{
    public interface IRichReportFactory<in TDependencies, in TContext, out TReport>
        where TDependencies : RichReportContextDependencies
        where TContext : IRichReportContext
        where TReport : IRichReport
    {
        TReport Create(TDependencies dependencies);
    }
}

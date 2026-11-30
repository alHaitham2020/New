using ISoft.RichReports.Context;

namespace ISoft.RichReports.Factories
{
    public interface IRichReportContextFactory<in TDependencies, out TContext>
       where TDependencies : RichReportContextDependencies
       where TContext : IRichReportContext
    {
        TContext Create(TDependencies dependencies);
    }

    public interface IRichReportContextFactory : IRichReportContextFactory<RichReportContextDependencies, IRichReportContext>
    {

    }
}

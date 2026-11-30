using ISoft.RichReports.Context;
using ISoft.RichReports.Models.Reports;
using System;

namespace ISoft.RichReports.Factories
{
    public sealed class RichReportFactory : IRichReportFactory<RichReportContextDependencies, IRichReportContext, IRichReport>
    {
        private readonly IRichReportContextFactory _contextFactory;

        public RichReportFactory(IRichReportContextFactory contextFactory)
        {
            _contextFactory = contextFactory
                ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public IRichReport Create(RichReportContextDependencies dependencies)
        {
            if (dependencies == null)
                throw new ArgumentNullException(nameof(dependencies));

            var context = _contextFactory.Create(dependencies);

            var report = new RichReport(context);

            try
            {
                report.Initialize();
                return report;
            }
            catch
            {
                report.Dispose();
                throw;
            }
        }
    }
}

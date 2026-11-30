using ISoft.RichReports.Context;
using ISoft.RichReports.Factories;
using ISoft.Wpf.RichReports.Models;
using System;

namespace ISoft.Wpf.RichReports.Factories
{
    public sealed class XpfRichReportFactory : IXpfRichReportFactory
    {
        private readonly IRichReportContextFactory _contextFactory;

        public XpfRichReportFactory(IRichReportContextFactory contextFactory)
        {
            _contextFactory = contextFactory
                ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public IXpfRichReport Create(RichReportContextDependencies dependencies)
        {
            if (dependencies == null)
                throw new ArgumentNullException(nameof(dependencies));

            var context = _contextFactory.Create(dependencies);

            var report = new XpfRichReport(context);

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

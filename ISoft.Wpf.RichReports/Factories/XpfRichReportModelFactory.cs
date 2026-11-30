using ISoft.RichReports.Context;
using ISoft.RichReports.Factories;
using ISoft.Wpf.RichReports.Models;
using System;

namespace ISoft.Wpf.RichReports.Factories
{
    /// <summary>
    /// Factory for the document-oriented WPF report model.
    /// The returned model does not own a report document; callers create and dispose each
    /// document independently using the selected run template.
    /// </summary>
    public sealed class XpfRichReportModelFactory : IXpfRichReportModelFactory
    {
        private readonly IRichReportContextFactory _contextFactory;

        public XpfRichReportModelFactory(IRichReportContextFactory contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public IXpfRichReportModel Create(RichReportContextDependencies dependencies)
        {
            if (dependencies == null)
                throw new ArgumentNullException(nameof(dependencies));

            var context = _contextFactory.Create(dependencies);
            var model = new XpfRichReportModel(context);

            try
            {
                model.Initialize();
                return model;
            }
            catch
            {
                model.Dispose();
                throw;
            }
        }
    }
}

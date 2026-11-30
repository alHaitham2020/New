using ISoft.RichReports.Context;
using ISoft.Wpf.RichReports.Models;

namespace ISoft.Wpf.RichReports.Factories
{
    /// <summary>
    /// Creates an initialized WPF report model. Documents are created separately from the model
    /// for each run/design template through <see cref="IXpfRichReportModel"/>.
    /// </summary>
    public interface IXpfRichReportModelFactory
    {
        IXpfRichReportModel Create(RichReportContextDependencies dependencies);
    }
}

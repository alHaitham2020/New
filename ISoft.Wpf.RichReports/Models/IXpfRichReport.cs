using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;

namespace ISoft.Wpf.RichReports.Models
{
    public interface IXpfRichReport : IRichReport
    {
        IXpfRichReportTemplateItemsSource DefaultTemplatesSource { get; }

        IXpfRichReportTemplateItemsSource StoreTemplatesSource { get; }

        internal IRichReportTemplate DesignerTemplate { get; }

        internal void SetDesignerTemplate(IRichReportTemplate template);




    }
}

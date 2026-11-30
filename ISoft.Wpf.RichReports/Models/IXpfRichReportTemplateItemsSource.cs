using ISoft.RichReports.Models;
using ISoft.Utils.Data.AsyncData;

namespace ISoft.Wpf.RichReports.Models
{
    public interface IXpfRichReportTemplateItemsSource : IRichReportTemplateItemsSource
    {
        IAsyncCollectionDataSourceProvider<IXpfRichReportTemplatePreviewItem> Source { get; }
    }
}

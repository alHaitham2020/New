using DevExpress.XtraRichEdit;

namespace ISoft.RichEdit.Preview
{
    public interface IRichDocumentPreviewOptions
    {
        object DataSource { get; }

        DocumentFormat DocumentFormat { get; }

        int FirstRecordIndex { get; }

        int LastRecordIndex { get; }

        string PreviewTitle { get; }

        object Template { get; }
    }

    public class RichDocumentPreviewOptions : IRichDocumentPreviewOptions
    {
        public DocumentFormat DocumentFormat { get; set; }

        public object Template { get; set; }

        public object DataSource { get; set; }

        public int FirstRecordIndex { get; set; } = 0;

        public int LastRecordIndex { get; set; } = -1;

        public string PreviewTitle { get; set; }
    }
}

using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentPrintingService
    {
        void Export(IRichEditDocumentServer printable, ExportFormat format, string defaultFileName = null);

        void Print(IRichEditDocumentServer printable);

        void ShowPrintDialog(IRichEditDocumentServer printable);

        void ShowPrintPreview(IRichEditDocumentServer printable, string title = null);
    }
}

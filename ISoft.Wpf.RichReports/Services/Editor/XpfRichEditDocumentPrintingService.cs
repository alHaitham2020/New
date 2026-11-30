using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.Wpf.RichReports.Editor.Helpers;
using System;

namespace ISoft.Wpf.RichReports.Services.Editor
{
    /// <summary>
    /// Service responsible for printing and exporting documents
    /// </summary>
    public class XpfRichEditDocumentPrintingService : IRichEditDocumentPrintingService
    {
        public XpfRichEditDocumentPrintingService()
        {

        }

        /// <summary>
        /// Shows print preview for document content
        /// </summary>
        public void ShowPrintPreview(IRichEditDocumentServer printable, string title = null)
        {
            if (printable == null) throw new ArgumentNullException(nameof(printable));

            RichEditPrintPreviewHelper.ShowPrintPreview(printable, title);
        }

        public void ShowPrintDialog(IRichEditDocumentServer printable)
        {
            if (printable == null) throw new ArgumentNullException(nameof(printable));

            RichEditPrintPreviewHelper.ShowPrintDialog(printable);
        }

        public void Print(IRichEditDocumentServer printable)
        {
            if (printable == null) throw new ArgumentNullException(nameof(printable));

            RichEditPrintPreviewHelper.Print(printable);
        }

        public void Export(IRichEditDocumentServer printable, ExportFormat format, string defaultFileName = null)
        {
            if (printable == null) throw new ArgumentNullException(nameof(printable));

            RichEditPrintPreviewHelper.Export(printable,format, defaultFileName);
        }
    }
}

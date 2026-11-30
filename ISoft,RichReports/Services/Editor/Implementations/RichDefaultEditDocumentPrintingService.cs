using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using ISoft.RichEdit.Services.Abstractions;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    internal class RichDefaultEditDocumentPrintingService : IRichEditDocumentPrintingService
    {
        public void Export(IRichEditDocumentServer printable, ExportFormat format, string defaultFileName = null)
        {
            ComponentPrinterDynamic printer = new(printable as IBasePrintable, new PrintingSystemBase());
            
            printer.Export(ToTarget(format), defaultFileName);
        }

        public void Print(IRichEditDocumentServer printable)
        {
            ComponentPrinterDynamic printer = new(printable as IBasePrintable, new PrintingSystemBase());
            printer.Print();
        }

        public void ShowPrintDialog(IRichEditDocumentServer printable)
        {
            ComponentPrinterDynamic printer = new(printable as IBasePrintable, new PrintingSystemBase());
            printer.PrintDialog();
        }

        public void ShowPrintPreview(IRichEditDocumentServer printable, string title = null)
        {
            ComponentPrinterDynamic printer = new(printable as IBasePrintable, new PrintingSystemBase());
            printer.CreateDocument();
            printer.ShowPreview(null);

        }

        private static ExportTarget ToTarget(ExportFormat format)
        {
            return format switch
            {
                ExportFormat.Pdf => ExportTarget.Pdf,
                ExportFormat.Htm => ExportTarget.Html,
                ExportFormat.Mht => ExportTarget.Mht,
                ExportFormat.Rtf => ExportTarget.Rtf,
                ExportFormat.Docx => ExportTarget.Docx,
                ExportFormat.Xls => ExportTarget.Xls,
                ExportFormat.Xlsx => ExportTarget.Xlsx,
                ExportFormat.Csv => ExportTarget.Csv,
                ExportFormat.Txt => ExportTarget.Text,
                ExportFormat.Image => ExportTarget.Image,
                _ => throw new System.NotImplementedException(nameof(format)),
            };
        }

    }
}

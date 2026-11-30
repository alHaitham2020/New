using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using ISoft.Printing.Core.Xpf.Helpers;
using ISoft.Printing.UI.Helpers;
using ISoft.Utils.Helpers;
using System.Windows;

namespace ISoft.Wpf.RichReports.Editor.Helpers
{
    internal static class RichEditPrintPreviewHelper
    {
        public static void ShowPrintDialog(this IRichEditDocumentServer server, bool rightToLeftLayout = true)
        {
            ArgumentGuardHelper.ArgumentNotNull(server, nameof(server));
            ComponentLinkPrintHelper.ShowPrintDialog(server as IBasePrintable, rightToLeftLayout);
        }

        public static void Print(this IRichEditDocumentServer server, bool rightToLeftLayout = true, string printerName = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(server, nameof(server));
            ComponentLinkPrintHelper.PrintDirect(server as IBasePrintable, rightToLeftLayout, printerName);
        }

        public static void Export(this IRichEditDocumentServer server, ExportFormat format, string defaultFileName = null, bool rightToLeftLayout = true)
        {
            ArgumentGuardHelper.ArgumentNotNull(server, nameof(server));
            ComponentLinkPrintHelper.Export(server as IBasePrintable, format, defaultFileName, rightToLeftLayout);
        }

        public static void ShowPrintPreview(this IRichEditDocumentServer server, string title = null, bool rightToLeftLayout = true, Window owner = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(server, nameof(server));
            XpfComponentLinkPrintPreviewHelper.ShowPrintPreviewWindow(server as IBasePrintable, title, rightToLeftLayout, owner);
        }
    }
}

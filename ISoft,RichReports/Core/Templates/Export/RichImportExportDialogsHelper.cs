using ISoft.RichReports.Core.Templates.Models;
using ISoft.Windows.Storage.Dialog;

namespace ISoft.RichReports.Core.Templates.Export
{
    internal static class RichImportExportDialogsHelper
    {
        public static bool TryShowImportDialog(out string fileName)
        {
            return StorageFileDialogHelper.TryShowFileDialog(dialogType: StorageFileDialogType.Open,
                                                             title: "إستيراد تصميم",
                                                             customFilter: RichReportTemplate.FileFilter,
                                                             defaultFileName: null,
                                                             resultFileName: out fileName);
        }

        public static bool TryShowExportDialog(IRichReportTemplate template, out string fileName)
        {
            return StorageFileDialogHelper.TryShowFileDialog(dialogType: StorageFileDialogType.Save,
                                                             title: $"تصدير تصميم [ {template.GetDisplayName()} ]",
                                                             customFilter: RichReportTemplate.FileFilter,
                                                             defaultFileName: template.Name,
                                                             resultFileName: out fileName);
        }
    }
}

using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Core.Templates.Serialization;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Templates.Export
{
    public static class RichReportTemplateImportExportHelper
    {
        public async static Task<bool> ShowExportDialogAsync(IRichReportTemplate template)
        {
            if (RichImportExportDialogsHelper.TryShowExportDialog(template, out string fName))
            {
                return await RichReportTemplateSerializationHelper.SerializeToFileAsync(template, fName);
            }

            return false;
        }

        public static bool ShowExportDialog(IRichReportTemplate template)
        {
            if (RichImportExportDialogsHelper.TryShowExportDialog(template, out string fName))
            {
                RichReportTemplateSerializationHelper.SerializeToFile(template, fName);
                return true;
            }

            return false;
        }

        public static RichReportTemplate ShowImportDialog()
        {
            if (TryShowImportDialog(out var template))
            {
                return template;
            }
            return null;
        }

        public static async Task<RichReportTemplate> ShowImportDialogAsync()
        {
            if (RichImportExportDialogsHelper.TryShowImportDialog(out var fileName))
            {
                return await RichReportTemplateSerializationHelper.DeserializeFromFileAsync(fileName);
            }
            return null;
        }

        public static bool TryShowImportDialog(out RichReportTemplate template)
        {
            if (RichImportExportDialogsHelper.TryShowImportDialog(out string fileName))
            {
                template = RichReportTemplateSerializationHelper.DeserializeFromFile(fileName);
                return true;
            }

            template = null;
            return false;
        }
    }
}

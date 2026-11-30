using DevExpress.XtraPrinting;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Validation;
using ISoft.Utils.Helpers;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Helpers
{
    public static class RichReportExtensions
    {
        #region Designing
        /// <summary>
        /// Creates a new template and opens it in the report designer.
        /// </summary>
        public static async Task NewTemplateAsync(this IRichReport report)
        {
            await report.GetRequiredService<IRichReportDesignerService>().NewTemplateAsync();
        }

        /// <summary>
        /// Clones the template identified by <paramref name="templateKey"/> and opens the clone
        /// in the report designer.
        /// </summary>
        /// <param name="templateKey">The identifier of the template to clone.</param>
        public static async Task CloneTemplateAsync(this IRichReport report, Guid? templateKey)
        {
            await report.GetRequiredService<IRichReportDesignerService>().CloneTemplateAsync(templateKey);
        }

        /// <summary>
        /// Loads the template identified by <paramref name="templateKey"/> and opens it in the
        /// report designer. If the template cannot be loaded (and the validation result is not
        /// handled), the designer is not opened.
        /// </summary>
        /// <param name="templateKey">The identifier of the template to edit.</param>
        public static async Task EditTemplateAsync(this IRichReport report, Guid? templateKey)
        {
            await report.GetRequiredService<IRichReportDesignerService>().EditTemplateAsync(templateKey);
        }

        /// <summary>
        /// Opens the specified template directly in the report designer, bypassing storage.
        /// </summary>
        /// <param name="template">The template to edit. Must not be <c>null</c>.</param>
        public static async Task EditTemplateAsync(this IRichReport report, IRichReportTemplate template)
        {
           await report.GetRequiredService<IRichReportDesignerService>().EditTemplateAsync(template);
        }

        /// <summary>
        /// Shows the templates editor dialog, allowing the user to browse and manage report templates.
        /// </summary>
        /// <param name="template">The template to edit. Must not be <c>null</c>.</param>
        internal static void ShowTemplateImportDialog(this IRichReport report, IRichReportTemplateImportOwner owner)
        {
            report.GetRequiredService<IRichReportDesignerService>().ShowTemplateImportDialog(owner);
        }

        /// <summary>
        /// Shows the templates editor dialog, allowing the user to browse and manage report templates.
        /// </summary>
        /// <param name="title">
        /// Optional dialog title. Falls back to the report title when <c>null</c>.
        /// </param>
        public static void ShowTemplatesEditorDialog(this IRichReport report, string title = null)
        {
            report.GetRequiredService<IRichReportDesignerService>().ShowTemplatesEditorDialog(title);
        }

        #endregion

        #region Printing
        /// <summary>
        /// Shows a print preview for the given template using its preview title.
        /// </summary>
        /// <param name="template">The report template to preview.</param>
        public static async Task ShowPrintPreviewAsync(this IRichReport report, IRichReportTemplate template)
        {
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            await report.GetRequiredService<IRichReportPrintingService>().ShowPrintPreviewAsync(template, template.GetPreviewTitle());
        }

        /// <summary>
        /// Shows the system print dialog for the given template.
        /// </summary>
        /// <param name="template">The report template to print.</param>
        public static async Task ShowPrintDialogAsync(this IRichReport report, IRichReportTemplate template)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            await report.GetRequiredService<IRichReportPrintingService>().ShowPrintDialogAsync(template);
        }

        /// <summary>
        /// Prints the given template directly (without showing a print dialog).
        /// </summary>
        /// <param name="template">The report template to print.</param>
        public static async Task PrintDirectAsync(this IRichReport report, IRichReportTemplate template)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            await report.GetRequiredService<IRichReportPrintingService>().PrintDirectAsync(template);
        }
        
        /// <summary>
        /// Loads the template by key and shows the print dialog.
        /// </summary>
        /// <param name="templateKey">The template identifier; null may resolve to a default template depending on storage.</param>
        public static async Task ShowPrintDialogAsync(this IRichReport report, Guid? templateKey) =>
            await report.GetRequiredService<IRichReportPrintingService>().ShowPrintDialogAsync(templateKey);

        /// <summary>
        /// Loads the template by key and prints it directly.
        /// </summary>
        /// <param name="templateKey">The template identifier.</param>
        public static async Task PrintDirectAsync(this IRichReport report, Guid? templateKey) =>
            await report.GetRequiredService<IRichReportPrintingService>().PrintDirectAsync(templateKey);

        /// <summary>
        /// Loads the template by key and shows a print preview.
        /// </summary>
        /// <param name="templateKey">The template identifier.</param>
        public static async Task ShowPrintPreviewAsync(this IRichReport report, Guid? templateKey) =>
            await report.GetRequiredService<IRichReportPrintingService>().ShowPrintPreviewAsync(templateKey);

        #endregion

        #region Exporting
        /// <summary>
        /// Exports the given template to the specified format.
        /// </summary>
        /// <param name="template">The report template to export.</param>
        /// <param name="format">The target export format.</param>
        /// <param name="defaultFileName">The default file name; falls back to the report title when null.</param>
        public static async Task ExportAsync(this IRichReport report, IRichReportTemplate template, ExportFormat format, string defaultFileName = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            await report.GetRequiredService<IRichReportPrintingService>().ExportAsync(template, format, defaultFileName);
        }

        /// <summary>
        /// Loads the template by key and exports it to the specified format.
        /// </summary>
        /// <param name="templateKey">The template identifier.</param>
        /// <param name="format">The target export format.</param>
        /// <param name="defaultFileName">The default file name; falls back to the report title when null.</param>
        public static async Task ExportAsync(this IRichReport report, Guid? templateKey, ExportFormat format, string defaultFileName = null) 
            => await report.GetRequiredService<IRichReportPrintingService>().ExportAsync(templateKey, format, defaultFileName);

        #endregion
    }
}

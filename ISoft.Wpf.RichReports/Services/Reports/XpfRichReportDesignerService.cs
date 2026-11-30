using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Validation;
using ISoft.Wpf.RichReports.Helpers;
using ISoft.Wpf.RichReports.Models;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Services.Reports
{
    /// <summary>
    /// WPF-only designer workflows.
    /// </summary>
    public sealed class XpfRichReportDesignerService : IRichReportDesignerService
    {
        private readonly IXpfRichReport _report;

        public XpfRichReportDesignerService(IXpfRichReport report)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        public Task NewTemplateAsync()
        {
            return CreateAndOpenAsync(
                () => _report.TemplateStorage.CreateNewAsync(),
                "Failed to create a new template");
        }

        public Task CloneTemplateAsync(Guid? templateKey)
        {
            return CreateAndOpenAsync(
                () => _report.TemplateStorage.CreateFromAsync(templateKey),
                "Failed to Create a clone template");
        }

        public Task EditTemplateAsync(Guid? templateKey)
        {
            return CreateAndOpenAsync(
                 () => _report.GetRequiredService<IRichReportTemplateLoadService>().LoadAsync(templateKey),
                 "Failed to load a template");
        }

        public Task EditTemplateAsync(IRichReportTemplate template)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            return CreateAndOpenAsync(
                 () => _report.GetRequiredService<IRichReportTemplateLoadService>().LoadAsync(template),
                 "Failed to load a template");
        }

        public void ShowTemplateImportDialog(IRichReportTemplateImportOwner owner)
        {
            XpfRichReportHelper.ShowReportImportTemplateWizardDocument(owner);
        }

        public void ShowTemplatesEditorDialog(string title = null)
        {
            XpfRichReportHelper
                .ShowTemplatesEditorDialog(
                _report,
                string.IsNullOrWhiteSpace(title) ? _report.ReportInfo.Title : title);
        }

        private async Task CreateAndOpenAsync(Func<Task<IRichReportTemplate>> createTemplate, string errorMessage)
        {
            try
            {
                var template = await createTemplate() ?? throw new InvalidOperationException("The template operation succeeded without returning a template.");
                OpenDesigner(template);
            }
            catch (RichOperationException)
            {
                // Upgrade-specific errors (e.g. "template is newer than the app")
                // already carry a user-readable message; do not wrap them.
                throw;
            }
            catch (Exception ex)
            {
                throw new RichOperationException(errorMessage, ex);
            }
        }

        private void OpenDesigner(IRichReportTemplate template)
        {
            _report.SetDesignerTemplate(template);
            XpfRichReportHelper.ShowReportDesignerDocument(_report);
        }
    }
}

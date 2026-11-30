using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Validation;
using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Abstractions
{
    public interface IRichReportDesignerService
    {
        Task NewTemplateAsync();

        Task CloneTemplateAsync(Guid? templateKey);

        Task EditTemplateAsync(Guid? templateKey);

        Task EditTemplateAsync(IRichReportTemplate template);

        void ShowTemplateImportDialog(IRichReportTemplateImportOwner owner);

        void ShowTemplatesEditorDialog(string title = null);
    }
}

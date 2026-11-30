using ISoft.RichReports.Core.Templates.Models;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Services.Reports.Abstractions
{
    /// <summary>Starts designer windows backed by an isolated document session.</summary>
    public interface IRichReportDocumentDesignerService
    {
        Task NewTemplateAsync();
        Task CloneTemplateAsync(Guid? templateKey);
        Task EditTemplateAsync(Guid? templateKey);
        Task EditTemplateAsync(IRichReportTemplate template);
    }
}

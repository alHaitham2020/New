using ISoft.RichReports.Core.Templates.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Abstractions
{
    public interface IRichReportTemplateLoadService
    {
        Task<IRichReportTemplate> LoadAsync(Guid? id, CancellationToken ct = default);

        Task<IRichReportTemplate> LoadAsync(IRichReportTemplate template, CancellationToken ct = default);
    }
}

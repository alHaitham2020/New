using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Templates.Models
{
    public interface IRichReportTemplateDataService
    {
        int CountByType(int? reportId);

        Task<int> CountByTypeAsync(int? reportId, CancellationToken ct = default);

        Guid? GetActiveTemplateKey(int? reportTypeId);

        Task<Guid?> GetActiveTemplateKeyAsync(int? reportTypeId, CancellationToken ct = default);

        Task<bool> ExistsAsync(Guid? templateKey);

        bool IsDuplicate(int? reportTypeId, string templateName);

        Task<bool> IsDuplicateAsync(int? reportTypeId, string templateName, CancellationToken ct = default);

        IRichReportTemplateData GetTemplateByKey(Guid? templateId);

        Task<IRichReportTemplateData> GetTemplateByKeyAsync(Guid? templateId);

        Task<bool> RenameTemplateAsync(Guid? templateKey, string newName, CancellationToken ct = default);

        Task<Guid?> SaveAsTemplateAsync(int? reportTypeId, IRichReportTemplateData templateData, CancellationToken ct = default);

        Task<bool> SaveTemplateAsync(IRichReportTemplateData templateData, CancellationToken ct = default);

        Task<bool> DeleteTemplateAsync(Guid? templateKey, CancellationToken ct = default);

        Task<bool> UpdateIsSharedAsync(Guid? templateKey, bool isShared, CancellationToken ct = default);

        void SetActiveTemplateKey(int? reportTypeId, Guid? templateId);

        Task SetActiveTemplateKeyAsync(int? reportTypeId, Guid? templateId, CancellationToken ct = default);

    }

}

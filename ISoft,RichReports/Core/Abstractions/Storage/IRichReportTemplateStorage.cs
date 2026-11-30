using ISoft.RichReports.Core.Templates.Models;
using ISoft.Utils.Data;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Abstractions.Storage
{
    public interface IRichReportTemplateStorage
    {
        IRichReportTemplate CreateNew();

        Task<IRichReportTemplate> CreateNewAsync(byte[] content);

        Task<IRichReportTemplate> CreateFromAsync(Guid? templateKey);

        Task<IRichReportTemplate> CreateNewAsync();

        IRichReportTemplate Load(Guid? key);

        Task<IRichReportTemplate> LoadAsync(Guid? templateKey, CancellationToken ct = default);

        Task<DataValidationResult<RichReportTemplateStorageSaveResult>> SaveAsAsync(IRichReportTemplate template, string newName, CancellationToken ct = default);

        Task<DataValidationResult<RichReportTemplateStorageSaveResult>> SaveAsync(IRichReportTemplate template, CancellationToken ct = default);

        Task<IDataValidationResult> RenameAsync(Guid? templateKey, string templateName);

        Task<bool> DeleteAsync(Guid? templateKey);

        bool Exists(Guid? templateKey);

        Task<bool> ExistsAsync(Guid? templateKey);

        bool IsDuplicate(string name);

        string GetNewName();

        Task<string> GetNewNameAsync();

        Task<bool> IsDuplicateAsync(string name);
    }
}

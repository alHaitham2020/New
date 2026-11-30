using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Abstractions.Storage
{
    public interface IRichReportCalculatedFieldStorage
    {
        Task<bool> DeleteAsync(Guid? id);

        Task<bool> ExistsAsync(Guid? id);

        IRichReportCalculatedFieldInfo FindById(string idString);

        Task<IRichReportCalculatedFieldInfo> FindByIdAsync(string idString);

        IRichReportCalculatedFieldInfo GetByKey(Guid? id);

        Task<IRichReportCalculatedFieldInfo> GetByKeyAsync(Guid? id);

        IEnumerable<IRichReportCalculatedFieldInfo> GetCalculatedFields();

        bool IsDuplicateDisplayName(Guid? id, string name);

        Task<bool> IsDuplicateDisplayNameAsync(Guid? id, string name);

        Task<bool> RenameAsync(Guid? id, string newName);

        IRichReportCalculatedFieldInfo Save(IRichReportCalculatedFieldInfo fieldInfo);

        Task<IRichReportCalculatedFieldInfo> SaveAsync(IRichReportCalculatedFieldInfo fieldInfo);

        Task<bool> SaveFieldsAsync(IEnumerable<IRichReportCalculatedFieldInfo> fiels, CancellationToken ct = default);
    }
}

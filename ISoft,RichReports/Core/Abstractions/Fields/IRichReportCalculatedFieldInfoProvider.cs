using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Abstractions.Fields
{
    public interface IRichReportCalculatedFieldInfoProvider
    {
        Task<bool> DeleteAsync(Guid? id, CancellationToken ct = default);

        Task<bool> ExistsAsync(Guid? id, CancellationToken ct = default);

        IRichReportCalculatedFieldInfo GetByKey(Guid? id);

        Task<IRichReportCalculatedFieldInfo> GetByKeyAsync(Guid? id);

        IEnumerable<IRichReportCalculatedFieldInfo> GetReportFields(int? reportId);

        bool IsDuplicateDisplayName(int? reportId, Guid? id, string displayName);

        Task<bool> IsDuplicateDisplayNameAsync(int? reportId, Guid? id, string displayName, CancellationToken ct = default);

        Task<bool> RenameAsync(Guid? id, string newName, CancellationToken ct = default);

        Task<Guid?> AddOrUpdateAsync(IRichReportCalculatedFieldInfo fieldInfo, CancellationToken ct = default);

        Guid? AddOrUpdate(IRichReportCalculatedFieldInfo fieldInfo);

        Task<bool> AddOrUpdateRangeAsync(IEnumerable<IRichReportCalculatedFieldInfo> entities, CancellationToken ct = default);
    }
}

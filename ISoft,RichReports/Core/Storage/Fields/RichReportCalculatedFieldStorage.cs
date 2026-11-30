using ISoft.Printing.Shared.Data;
using ISoft.RichReports.Core.Abstractions.Fields;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Fields;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Storage.Fields
{
    public class RichReportCalculatedFieldStorage : IRichReportCalculatedFieldStorage
    {
        private readonly IReportInfo _reportInfo;
        private readonly IRichReportCalculatedFieldInfoProvider _provider;

        public RichReportCalculatedFieldStorage(
            IReportInfo reportInfo,
            IRichReportCalculatedFieldInfoProvider provider)
        {
            _reportInfo = reportInfo;
            _provider = provider;
        }

        public IEnumerable<IRichReportCalculatedFieldInfo> GetCalculatedFields() => _provider.GetReportFields(_reportInfo.Id);

        public async Task<bool> DeleteAsync(Guid? id) => await _provider.DeleteAsync(id);

        public async Task<bool> ExistsAsync(Guid? id) => await _provider.ExistsAsync(id);

        public IRichReportCalculatedFieldInfo FindById(string name)
        {
            if(Guid.TryParse(name,out var result))
            {
                return _provider.GetByKey(result);
            }

            return null;
        }

        public async Task<IRichReportCalculatedFieldInfo> FindByIdAsync(string name)
        {
            if (Guid.TryParse(name, out var result))
            {
                return await _provider.GetByKeyAsync(result);
            }

            return null;
        }

        public IRichReportCalculatedFieldInfo GetByKey(Guid? id) => _provider.GetByKey(id);

        public async Task<IRichReportCalculatedFieldInfo> GetByKeyAsync(Guid? id) => await _provider.GetByKeyAsync(id);

        public async Task<bool> RenameAsync(Guid? id, string newName) => await _provider.RenameAsync(id, newName);

        public bool IsDuplicateDisplayName(Guid? id, string name) => _provider.IsDuplicateDisplayName(_reportInfo.Id, id, name);

        public async Task<bool> IsDuplicateDisplayNameAsync(Guid? id, string name) => await _provider.IsDuplicateDisplayNameAsync(_reportInfo.Id, id, name);

        public async Task<IRichReportCalculatedFieldInfo> SaveAsync(IRichReportCalculatedFieldInfo fieldInfo)
        {
            ArgumentGuardHelper.ArgumentNotNull(fieldInfo, nameof(fieldInfo));

            var addedKey = await _provider.AddOrUpdateAsync(fieldInfo);
            if (addedKey.IsNullOrEmpty())
            {
                return null;
            }

            // return the newlly item with new key
            return await GetByKeyAsync(addedKey);
        }

        public IRichReportCalculatedFieldInfo Save(IRichReportCalculatedFieldInfo fieldInfo)
        {
            ArgumentGuardHelper.ArgumentNotNull(fieldInfo, nameof(fieldInfo));

            var addedKey = _provider.AddOrUpdate(fieldInfo);
            if (addedKey.IsNullOrEmpty())
            {
                return null;
            }

            // return the newlly item with new key
            return GetByKey(addedKey);
        }

        public async Task<bool> SaveFieldsAsync(IEnumerable<IRichReportCalculatedFieldInfo> fiels, CancellationToken ct = default)
        {
            return await _provider.AddOrUpdateRangeAsync(fiels, ct);
        }
    }
}

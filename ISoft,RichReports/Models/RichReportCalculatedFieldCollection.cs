using ISoft.RichReports.Fields;
using ISoft.Utils.Data.Collection;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Models
{
    public class RichReportCalculatedFieldCollection : UniqueDataCollectionBase<Guid?, RichReportCalculatedFieldInfo>
    {
        private static readonly Func<RichReportCalculatedFieldInfo, Guid?> _keySelector = (x) => x.Id;

        public RichReportCalculatedFieldCollection() : base(_keySelector)
        {

        }

        public RichReportCalculatedFieldCollection(IEnumerable<RichReportCalculatedFieldInfo> collection) : base(collection, _keySelector)
        {

        }

        protected override bool IsValidKey(Guid? key) => !key.IsNullOrEmpty();
    }
}

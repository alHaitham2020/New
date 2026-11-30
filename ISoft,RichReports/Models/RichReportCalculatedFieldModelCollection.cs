using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Fields;
using ISoft.Utils.Data.Collection;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichReports.Models
{
    public class RichReportCalculatedFieldModelCollection : ObservableUniqueDataCollectionBase<Guid?, RichReportCalculatedFieldModel>
    {
        private static readonly Func<RichReportCalculatedFieldModel, Guid?> _keySelector = (x) => x.Id;

        public RichReportCalculatedFieldModelCollection() : base(_keySelector)
        {

        }

        public RichReportCalculatedFieldModelCollection(IEnumerable<RichReportCalculatedFieldModel> collection) : base(collection, _keySelector)
        {

        }

        protected override bool IsValidKey(Guid? key) => !key.IsNullOrEmpty();

        protected override void InsertItem(int index, RichReportCalculatedFieldModel item)
        {
            if (string.IsNullOrEmpty(item?.DisplayName))
            {
                item.DisplayName = GenerateFieldDisplayName(this);
            }

            base.InsertItem(index, item);
        }

        internal string GenerateNewFieldDisplayName()
        {
            return GenerateFieldDisplayName(this);
        }

        //internal static string GenerateFieldName(RichReportCalculatedFieldModelCollection fields)
        //{
        //    int index = 1;
        //    while (fields.Any((RichReportCalculatedFieldModel w) => w.FieldName == $"{RichReportCalculatedFieldModel.FieldNamePrefix}{index}"))
        //    {
        //        index++;
        //    }

        //    return $"{RichReportCalculatedFieldModel.FieldNamePrefix}{index}";
        //}

        internal static string GenerateFieldDisplayName(RichReportCalculatedFieldModelCollection fields)
        {
            int index = 1;
            while (fields.Any((RichReportCalculatedFieldModel w) => w.DisplayName == $"{RichReportCalculatedFieldModel.DisplayNamePrefix}{index}"))
            {
                index++;
            }

            return $"{RichReportCalculatedFieldModel.DisplayNamePrefix}{index}";
        }

        internal RichReportCalculatedFieldModel CreateNew(int? reportId)
        {
            var item = new RichReportCalculatedFieldModel()
            {
                Id = Guid.NewGuid(),
                ReportId = reportId,
                FieldType = RichCalculatedFieldType.String,
                DisplayName = GenerateNewFieldDisplayName(),
                Expression = string.Empty,
                DataMember = string.Empty,
            };

            return item;
        }
    }
}

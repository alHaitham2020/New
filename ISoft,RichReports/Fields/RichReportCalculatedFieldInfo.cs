using ISoft.RichReports.Core.Enums;
using ISoft.Utils.DataModel;
using ISoft.Utils.Helpers;
using Newtonsoft.Json;
using System;

namespace ISoft.RichReports.Fields
{
    public class RichReportCalculatedFieldInfo : ObjectBase, IRichReportCalculatedFieldInfo
    {
        public Guid? Id { get; set; }

        public int? ReportId { get; set; }

        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string FieldName => Id.TryConvertToString();

        public string DisplayName { get; set; }

        public string DataMember { get; set; }

        public string Expression { get; set; }

        public RichCalculatedFieldType? FieldType { get; set; }

        public RichReportCalculatedFieldInfo()
        {

        }

        public RichReportCalculatedFieldInfo(IRichReportCalculatedFieldInfo source)
        {
            Id = source.Id;
            ReportId = source.ReportId;
            DisplayName = source.DisplayName;
            DataMember = source.DataMember;
            Expression = source.Expression;
            FieldType = source.FieldType;
        }

        public bool IsValid() => !Id.IsNullOrEmpty();

        public RichReportCalculatedFieldInfo WithNewId()
        {
            var cloned = (RichReportCalculatedFieldInfo)Clone();
            cloned.Id = Guid.NewGuid();
            return cloned;
        }

        public RichReportCalculatedFieldInfo WithRename(string newName)
        {
            var cloned = (RichReportCalculatedFieldInfo)Clone();
            cloned.Id = Guid.NewGuid();
            cloned.DisplayName = newName;
            return cloned;
        }

        public RichReportCalculatedFieldInfo WithReportId(int? reportId)
        {
            var cloned = (RichReportCalculatedFieldInfo)Clone();
            cloned.ReportId = reportId;
            return cloned;
        }
    }
}

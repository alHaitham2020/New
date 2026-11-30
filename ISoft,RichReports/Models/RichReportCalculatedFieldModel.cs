using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Models.Data;
using ISoft.RichReports.Fields;
using ISoft.Utils.DataModel;
using ISoft.Utils.Helpers;
using System;

namespace ISoft.RichReports.Models
{
    public class RichReportCalculatedFieldModel : ObjectBase
    { 
        public static readonly string FieldNamePrefix = "CF";
        public static readonly string DisplayNamePrefix = "حقل محسوب";

        private string _displayName;
        private string _expression;
        private RichCalculatedFieldType? _fieldType = RichCalculatedFieldType.None;

        public Guid? Id { get; set; }

        public int? ReportId { get; set; }

        public RichCalculatedFieldType? FieldType
        {
            get => _fieldType;
            set => _fieldType = value;
        }

        public string FieldName => Id.TryConvertToString();
       
        public string DisplayName
        {
            get
            {
                return _displayName;
            }
            set
            {
                _displayName = value;
            }
        }

        public string DataMember { get; set; }

        public string Expression
        {
            get
            {
                return _expression;
            }
            set
            {
                _expression = value;
            }
        }

        public bool IsDetail => !string.IsNullOrWhiteSpace(DataMember);

        public RichReportCalculatedFieldModel(IRichReportCalculatedFieldInfo info)
        {
            ArgumentGuardHelper.ArgumentNotNull(info, nameof(info));

            Id = info.Id;
            DisplayName = info.DisplayName;
            DataMember = info.DataMember;
            Expression = info.Expression;
            ReportId = info.ReportId;
            FieldType = info.FieldType;
        }

        public RichReportCalculatedFieldModel()
        {

        }

        public IRichReportCalculatedFieldInfo ToCalculatedFieldInfo()
        {
            return new RichReportCalculatedFieldInfo()
            {
                Id = Id,
                DisplayName = DisplayName,
                DataMember = DataMember,
                Expression = Expression,
                FieldType = FieldType,
                ReportId = ReportId,
            };
        }
    }
}

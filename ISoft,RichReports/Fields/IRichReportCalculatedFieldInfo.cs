using ISoft.RichReports.Core.Enums;
using System;

namespace ISoft.RichReports.Fields
{
    public interface IRichReportCalculatedFieldInfo
    {
        Guid? Id { get; }

        int? ReportId { get; }

        string FieldName { get; }

        string DisplayName { get; }

        string DataMember { get; }

        string Expression { get; }

        RichCalculatedFieldType? FieldType { get;}

        bool IsValid();

        RichReportCalculatedFieldInfo WithReportId(int? reportId);
    }
}

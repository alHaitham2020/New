namespace ISoft.RichReports.Core.Templates.Models
{
    public interface IRichReportTemplateInfo : IRichReportTemplateDataInfo
    {
        int? ReportId {  get;}

        string ReportName { get; }

        string ReportTitle { get;}
    }
}

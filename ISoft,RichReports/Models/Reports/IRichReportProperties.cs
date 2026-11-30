namespace ISoft.RichReports.Models.Reports
{
    public interface IRichReportProperties
    {
        string DatabaseName { get; }

        string FileName { get; }

        string ServerName { get; }

        string UserName { get; }

        IRichReportAppInfo AppInfo { get; }
    }
}

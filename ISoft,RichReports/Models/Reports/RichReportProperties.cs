namespace ISoft.RichReports.Models.Reports
{
    public class RichReportProperties : IRichReportProperties
    {
        public string FileName { get; set; }

        public string ServerName { get; set; }

        public string UserName { get; set; }

        public string DatabaseName { get; set; }

        public IRichReportAppInfo AppInfo { get; set; }
    }
}

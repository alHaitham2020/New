using ISoft.Printing.Shared.Data;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models.Reports;
using System.Collections.Generic;

namespace ISoft.RichReports.Export
{
    public class RichReportTemplateExportInfoProvider : IRichReportTemplateExportInfoProvider
    {
        private readonly IRichReport _report;

        public RichReportTemplateExportInfoProvider(IRichReport report)
        {
            _report = report;
        }

        public IReportInfo ReportInfo => _report.ReportInfo;

        public IRichReportAppInfo AppInfo => _report.AppInfo;

        public IEnumerable<IRichReportCalculatedFieldInfo> GetCalculatedFields() => _report.CalculatedFieldStorage.GetCalculatedFields() ?? [];

        public string GetUniqueId() => _report.GetUniqueId();
    }
}

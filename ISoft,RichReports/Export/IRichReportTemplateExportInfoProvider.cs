using ISoft.Printing.Shared.Data;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models.Reports;
using System.Collections.Generic;

namespace ISoft.RichReports.Export
{
    public interface IRichReportTemplateExportInfoProvider
    {
        IReportInfo ReportInfo { get;}

        IRichReportAppInfo AppInfo { get;}

        string GetUniqueId();
       
        IEnumerable<IRichReportCalculatedFieldInfo> GetCalculatedFields();
    }
}

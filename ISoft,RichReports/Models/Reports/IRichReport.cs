using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.Abstractions;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Data.Sources;

namespace ISoft.RichReports.Models.Reports
{
    public interface IRichReport : IRichServiceContainer, IRichEditFieldPropertiesProvider
    {
        IReportInfo ReportInfo { get; }

        IRichReportAppInfo AppInfo { get; }

        IRichReportDataSource DataSource { get; }

        IRichDataFieldGroupCollection DataFields { get; }

        IRichReportProperties Properties { get; }

        IRichReportOptions Options { get; }

        IRichReportPrintPermissionInfo PermissionInfo { get; }

        internal IRichReportTemplateStorage TemplateStorage { get; }

        internal IRichReportCalculatedFieldStorage CalculatedFieldStorage { get; }

        string GetUniqueId();

        void RefreshCalculatedFields();

        internal void OnCalculatedFieldChanged(string fieldName);

        internal void OnCalculatedFieldRemoved(string fieldName);
    }


}

using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Data.Sources;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Context
{
    public class RichReportContextDependencies
    {
        public IReportInfo ReportInfo { get; set; }

        public IRichReportDataSource DataSource { get; set; }

        public IRichReportPrintPermissionInfo PermissionInfo { get; set; }

        public IRichReportProperties Properties { get; set; }

        public IRichDocumentProperties DocumentProperties { get; set; }

        public IRichDocumentCustomProperties CustomProperties { get; set; }

        public IRichDocumentVariablesProperties VariableProperties { get; set; }

        public IRichReportTemplateStorage TemplateStorage { get; set; }

        public IRichReportCalculatedFieldStorage CalculatedFieldStorage { get; set; }

        public IRichReportTemplateInfoProvider TemplateInfoProvider { get; set; }

        // Optional
        public IRichDefaultTemplateInfoProvider DefaultTemplateInfoProvider { get; set; }
    }
}

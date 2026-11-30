using ISoft.RichReports.Core.Templates.Import;

namespace ISoft.RichReports.Models.Reports
{
    public class RichReportTemplateImportOptions
    {
        public AppIdentityMismatchPolicy AppMismatchPolicy { get; set; }

        public ReportIdentityMismatchPolicy ReportMismatchPolicy { get; set; }

        internal void Reset()
        {
            AppMismatchPolicy = AppIdentityMismatchPolicy.Ignore;
            ReportMismatchPolicy = ReportIdentityMismatchPolicy.Ignore;
        }
    }

    public interface IRichReportOptions
    {
        RichReportTemplateImportOptions ImportOptions { get; }
    }

    public class RichReportOptions : IRichReportOptions
    {
        private readonly RichReportTemplateImportOptions _importOptions;

        public RichReportTemplateImportOptions ImportOptions => _importOptions;

        internal RichReportOptions()
        {
            _importOptions = new();
            _importOptions.Reset();
        }
    }
}

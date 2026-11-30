namespace ISoft.RichReports.Core.Templates.Models
{
    public class RichReportTemplateStorageSaveResult
    {
        public bool IsNew { get; }

        public IRichReportTemplate Template { get; }

        public RichReportTemplateStorageSaveResult(bool isNew, IRichReportTemplate template = null)
        {
            IsNew = isNew;
            Template = template;
        }
    }
}

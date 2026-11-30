using ISoft.RichReports.Core.Templates.Models;

namespace ISoft.RichReports.Upgrade
{
    public class RichReportTemplateUpgradeRequest
    {
        public static RichReportTemplateUpgradeRequest Create(IRichReportTemplate template, RichTemplateUpgradeStrategy strategy)
        {
            return new RichReportTemplateUpgradeRequest(template, strategy, RichReportTemplateVersion.Current);
        }

        public RichReportTemplateUpgradeRequest(IRichReportTemplate template, RichTemplateUpgradeStrategy strategy, RichReportTemplateVersion currentVersion)
        {
            Template = template;
            Strategy = strategy;
            CurrentVersion = currentVersion;
        }

        public IRichReportTemplate Template { get; }

        public RichReportTemplateVersion CurrentVersion { get; }

        public RichTemplateUpgradeStrategy Strategy { get; }
    }

}

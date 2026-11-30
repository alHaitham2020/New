using ISoft.RichReports.Core.Templates.Models;
using System;

namespace ISoft.RichReports.Upgrade
{
    /// <summary>Outcome of an upgrade attempt, including the resulting template.</summary>
    public sealed class RichReportTemplateUpgradeResult
    {
        public RichReportTemplateUpgradeResult(
            IRichReportTemplate orginal,
            IRichReportTemplate upgraded,
            RichTemplateUpgradeStatus status)
        {
            Orginal = orginal ?? throw new ArgumentNullException(nameof(orginal));
            Upgraded = upgraded ?? throw new ArgumentNullException(nameof(upgraded));
            Status = status;
        }

        public IRichReportTemplate Orginal { get; }

        public IRichReportTemplate Upgraded { get; }

        public RichTemplateUpgradeStatus Status { get; }

        public bool WasUpgraded => Status == RichTemplateUpgradeStatus.Upgraded;
    }
}

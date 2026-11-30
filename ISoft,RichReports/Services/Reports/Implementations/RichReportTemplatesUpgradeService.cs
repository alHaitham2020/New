using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Upgrade;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    public class RichReportTemplatesUpgradeService : IRichReportTemplatesUpgradeService
    {
        private readonly IRichReport _report;

        public RichReportTemplatesUpgradeService(IRichReport report)
            => _report = report ?? throw new ArgumentNullException(nameof(report));

        public async Task<RichReportTemplateUpgradeResult> UpgradeAsync(
           RichReportTemplateUpgradeRequest upgradeRequest,
           CancellationToken ct = default)
        {
            using var manager = CreateUpgradeManager();
            return await manager.UpgradeAsync(upgradeRequest, ct).ConfigureAwait(false);
        }

        protected virtual IRichReportTemplateUpgradeManager CreateUpgradeManager()
            => RichReportTemplateUpgradeManager.Create(_report);
    }
}

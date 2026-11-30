using ISoft.RichReports.Upgrade;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Abstractions
{
    public interface IRichReportTemplatesUpgradeService
    {
        Task<RichReportTemplateUpgradeResult> UpgradeAsync(RichReportTemplateUpgradeRequest upgradeRequest, CancellationToken ct = default);
    }
}

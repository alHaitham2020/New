using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Upgrade
{
    public interface IRichReportTemplateUpgradeManager : IDisposable
    {
        Task<RichReportTemplateUpgradeResult> UpgradeAsync(RichReportTemplateUpgradeRequest request, CancellationToken ct = default);
    }
}

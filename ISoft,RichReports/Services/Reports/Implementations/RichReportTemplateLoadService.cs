using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Upgrade;
using ISoft.Utils.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    /// <summary>
    /// Loads a rich-report template, resolves its version state, and upgrades it
    /// in place when the running app is newer than the file. Rejects templates
    /// produced by a newer app.
    /// </summary>
    public class RichReportTemplateLoadService : IRichReportTemplateLoadService
    {
        private readonly IRichReport _report;

        public RichReportTemplateLoadService(IRichReport report)
            => _report = report ?? throw new ArgumentNullException(nameof(report));

        public async Task<IRichReportTemplate> LoadAsync(Guid? id, CancellationToken ct = default)
        {
            var template = await _report.TemplateStorage.LoadAsync(id, ct).ConfigureAwait(false);
            return await LoadAsync(template, ct).ConfigureAwait(false);
        }

        public async Task<IRichReportTemplate> LoadAsync(IRichReportTemplate template, CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            var (upgradedTemplate, WasUpgraded) = await RichReportTemplateUpgradeHelper.UpgradeTemplateIfNeededAsync(_report, template, ct);

            if (WasUpgraded)
            {
                // Persist only when the service actually changed the template.
                await _report.TemplateStorage
                       .SaveAsync(upgradedTemplate, ct)
                       .ConfigureAwait(false);
            }

            return upgradedTemplate;
        }
    }
}

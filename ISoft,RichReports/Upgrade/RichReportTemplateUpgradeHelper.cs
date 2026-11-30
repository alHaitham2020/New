using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.Utils.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Upgrade
{
    /// <summary>
    /// Centralises the version-state → strategy mapping, the rejection exception
    /// and the upgrade-service invocation (including exception translation).
    /// Every consumer (LoadService, ImportProcessor, UpgradeManager) must go
    /// through here so behaviour cannot drift between call paths.
    /// </summary>
    public static class RichReportTemplateUpgradeHelper
    {
        /// <summary>
        /// Resolves the upgrade strategy for a template against the running app version.
        /// </summary>
        public static RichTemplateUpgradeStrategy DecideStrategy(IRichReportTemplate template)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            var validation = RichReportTemplateVersionChecker.GetValidationResult(template, RichReportTemplateVersion.Current);

            return MapStateToStrategy(validation.Result);
        }

        /// <summary>
        /// Pure mapping (exposed for callers that already hold a state value,
        /// e.g. a pre-computed import-validation result).
        /// </summary>
        public static RichTemplateUpgradeStrategy MapStateToStrategy(RichReportTemplateVersionState state)
            => state switch
            {
                RichReportTemplateVersionState.TemplateVersionEqualsApp
                    => RichTemplateUpgradeStrategy.NoUpgradeNeeded,

                RichReportTemplateVersionState.TemplateVersionLowerThanApp
                    => RichTemplateUpgradeStrategy.UpgradeRequired,

                RichReportTemplateVersionState.VersionNull
                    => RichTemplateUpgradeStrategy.UpgradeLegacy,

                RichReportTemplateVersionState.TemplateVersionHigherThanApp
                    => RichTemplateUpgradeStrategy.Rejected,

                var unknown => throw new InvalidOperationException(
                    $"Unsupported validation state '{unknown}'.")
            };

        /// <summary>
        /// Builds the exception thrown for templates produced by a newer app.
        /// </summary>
        public static RichOperationException CreateRejectionException(
            IRichReportTemplate template)
            => new RichOperationException(
                $"Cannot open template: it was created with a newer version " +
                $"({template.Version}) than the running application ({RichReportTemplateVersion.Current}). " +
                "Please update the application to edit this template.");

        /// <summary>
        /// Runs the upgrade service only when the package is older than the app
        /// (or has no version). Returns the original template untouched otherwise.
        /// </summary>
        internal static async Task<(IRichReportTemplate Template, bool WasUpgraded)> UpgradeTemplateIfNeededAsync(
            this IRichReport report,
            IRichReportTemplate template,
            CancellationToken ct)
        {
            var strategy = DecideStrategy(template);
            if (strategy == RichTemplateUpgradeStrategy.NoUpgradeNeeded) return (template, false);

            var upgradeRequest = RichReportTemplateUpgradeRequest.Create(template, strategy);

            var result = await UpgradeAsync(report, upgradeRequest, ct).ConfigureAwait(false);

            return (result.Upgraded, result.WasUpgraded);
        }

        /// <summary>
        /// Invokes the registered upgrade service and translates every non-import
        /// exception into <see cref="RichTemplateImportException"/>.
        /// </summary>
        internal static async Task<RichReportTemplateUpgradeResult> UpgradeAsync(
            IRichReport report,
            RichReportTemplateUpgradeRequest request,
            CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));
            ArgumentGuardHelper.ArgumentNotNull(request, nameof(request));

            var service = report.GetService<IRichReportTemplatesUpgradeService>()
                ?? throw new RichTemplateImportException(
                    "Template upgrade is required but IRichReportTemplatesUpgradeService is not registered.",
                    TemplateImportFailureReason.UpgradeFailed);

            try
            {
                return await service.UpgradeAsync(request, ct).ConfigureAwait(false);
            }
            catch (RichTemplateImportException)
            {
                // Already our type — don't double-wrap.
                throw;
            }
            catch (Exception ex)
            {
                throw new RichTemplateImportException(
                    "Template upgrade failed",
                    TemplateImportFailureReason.UpgradeFailed, ex);
            }
        }
    }
}

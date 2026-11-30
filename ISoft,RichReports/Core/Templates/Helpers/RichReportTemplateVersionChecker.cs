using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.Utils.Data;
using ISoft.Utils.Enumrations;
using ISoft.Utils.Helpers;

namespace ISoft.RichReports.Core.Templates.Helpers
{
    public class RichReportTemplateVersionCheckResult
    {
        public string TemplateVersion { get; set; }

        public string CurrentVersion { get; set; }

        public string Message { get; set; }

        public RichReportTemplateVersionState State { get; set; }

        public bool UpgradeRequired => State is
            RichReportTemplateVersionState.TemplateVersionLowerThanApp
            or RichReportTemplateVersionState.VersionNull;

        public static RichReportTemplateVersionCheckResult CreateEmpty()
        {
            return new RichReportTemplateVersionCheckResult
            {
                TemplateVersion = string.Empty,
                CurrentVersion = string.Empty,
                Message = string.Empty,
                State = RichReportTemplateVersionState.None
            };
        }
    }

    public static class RichReportTemplateVersionChecker
    {
        public static RichReportTemplateVersionCheckResult GetCheckResult(
            IRichReportTemplate template,
            RichReportTemplateVersion currentVersion)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));

            // Delegate to GetValidationResult — single source of truth.
            var validation = GetValidationResult(template, currentVersion);

            return new RichReportTemplateVersionCheckResult
            {
                TemplateVersion = template.Version,
                CurrentVersion = currentVersion,
                Message = validation.Error,
                State = validation.Result,
            };
        }

        public static ValidationResult<RichReportTemplateVersionState> GetValidationResult(
            IRichReportTemplate template,
            RichReportTemplateVersion currentVersion)
        {
            ArgumentGuardHelper.ArgumentNotNull(template, nameof(template));
            return EvaluateState(template.Version, currentVersion, template.Name);
        }

        private static ValidationResult<RichReportTemplateVersionState> EvaluateState(
            string templateVersion,
            string currentVersion,
            string templateName)
        {
            var versionState = VersionsHelper.GetVersionState(templateVersion, currentVersion, true);

            return versionState switch
            {
                VersionState.VersionNull => CreateErrorResult(
                    RichReportTemplateVersionState.VersionNull,
                    "Template version is null."),

                VersionState.SourceLessThanTarget => CreateErrorResult(
                    RichReportTemplateVersionState.TemplateVersionLowerThanApp,
                    $"Template {templateName} version ({templateVersion}) is lower than the application version ({currentVersion})."),

                VersionState.SourceEqualToTarget => ValidationResult<RichReportTemplateVersionState>
                    .AsSuccess(RichReportTemplateVersionState.TemplateVersionEqualsApp),

                VersionState.SourceGreaterThanTarget => CreateErrorResult(
                    RichReportTemplateVersionState.TemplateVersionHigherThanApp,
                    $"Template {templateName} was saved by a newer version of the application. TemplateVersion: {templateVersion} AppVersion: {currentVersion}"),

                _ => CreateErrorResult(
                    RichReportTemplateVersionState.UnknownVersionState,
                    $"Unsupported version state: {versionState}.")
            };
        }

        private static ValidationResult<RichReportTemplateVersionState> CreateErrorResult(
            RichReportTemplateVersionState state, string message)
            => ValidationResult<RichReportTemplateVersionState>.Create(state, message);
    }
}

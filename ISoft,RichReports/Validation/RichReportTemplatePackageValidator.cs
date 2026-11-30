using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Validation
{
    public sealed class RichReportTemplatePackageValidationOptions
    {
        public static RichReportTemplatePackageValidationOptions Default { get; } = new();

        /// <summary>Verify SHA-256 when the package provides one. Default: on.</summary>
        public bool VerifyChecksum { get; set; } = true;

        /// <summary>Fail when the package has no checksum. Default: off (legacy files).</summary>
        public bool RequireChecksum { get; set; } = false;

        /// <summary>Policy for a different <c>AppId</c>. Default: ignore (set to Reject for strict multi-tenant).</summary>
        public AppIdentityMismatchPolicy AppMismatchPolicy { get; set; } = AppIdentityMismatchPolicy.Ignore;

        /// <summary>Policy for a different <c>AppId</c>. Default: ignore (set to Reject for strict multi-tenant).</summary>
        public ReportIdentityMismatchPolicy ReportMismatchPolicy { get; set; } = ReportIdentityMismatchPolicy.Ignore;

        public RichReportTemplateVersion CurrentVersion { get; set; } = RichReportTemplateVersion.Current;
    }

    public interface IRichReportTemplatePackageValidator
    {
        RichReportTemplatePackageValidationResult Validate(
            RichReportTemplatePackage package,
            IRichReport report,
            RichReportTemplatePackageValidationOptions options = null);
    }

    public sealed class RichReportTemplatePackageValidator : IRichReportTemplatePackageValidator
    {
        public RichReportTemplatePackageValidationResult Validate(
            RichReportTemplatePackage package,
            IRichReport report,
            RichReportTemplatePackageValidationOptions options = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(package, nameof(package));
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));

            options ??= RichReportTemplatePackageValidationOptions.Default;

            var issues = new List<RichReportValidationIssue>();

            var schemaOk = CheckSchema(package, issues);
            var integrityOk = CheckIntegrity(package, options, issues);
            var packageIdMismatch = CheckPackageId(package, report, options, issues);
            var appMismatch = CheckApp(package, report.AppInfo, options, issues);
            //var reportMismatch = CheckReport(package, report.ReportInfo, options, issues);
            var shapeOk = CheckShape(package, issues);

            var versionCheckResult = shapeOk ? CheckVersion(package.Template, options.CurrentVersion, issues) : RichReportTemplateVersionCheckResult.CreateEmpty();

            return new RichReportTemplatePackageValidationResult(
                package: package,
                issues: issues,
                versionCheckResult: versionCheckResult,
                schemaOk: schemaOk,
                integrityOk: integrityOk,
                appMismatch: appMismatch,
                reportMismatch: packageIdMismatch,
                shapeOk: shapeOk);
        }

        private static bool CheckSchema(RichReportTemplatePackage package, List<RichReportValidationIssue> issues)
        {
            if (package.SchemaVersion <= 0)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    $"Invalid schema version: {package.SchemaVersion}.",
                    TemplateImportFailureReason.UnsupportedSchemaVersion));
                return false;
            }

            if (package.SchemaVersion > RichReportTemplatePackage.CurrentSchemaVersion)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    $"Package schema version {package.SchemaVersion} is newer than this application supports " +
                    $"({RichReportTemplatePackage.CurrentSchemaVersion}). Update the application to import this file.",
                    TemplateImportFailureReason.UnsupportedSchemaVersion));
                return false;
            }

            return true;
        }

        private static bool CheckIntegrity(
            RichReportTemplatePackage package,
            RichReportTemplatePackageValidationOptions options,
            List<RichReportValidationIssue> issues)
        {
            if (string.IsNullOrWhiteSpace(package.ContentChecksum))
            {
                if (options.RequireChecksum)
                {
                    issues.Add(new(RichReportValidationSeverity.Error,
                        "Package has no checksum and RequireChecksum is enabled.",
                        TemplateImportFailureReason.IntegrityCheckFailed));
                    return false;
                }
                issues.Add(new(RichReportValidationSeverity.Warning,
                    "Package does not contain a content checksum; integrity cannot be verified."));
                return true;
            }

            if (!options.VerifyChecksum) return true;

            if (package.Template?.Content is null)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    "Package declares a checksum but contains no content.",
                    TemplateImportFailureReason.IntegrityCheckFailed));
                return false;
            }

            var actual = TemplateHashing.ComputeTemplateContentChecksum(package.Template.Content);
            if (!string.Equals(actual, package.ContentChecksum, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    "Template content checksum mismatch. The file may be corrupted or tampered with.",
                    TemplateImportFailureReason.IntegrityCheckFailed));
                return false;
            }

            return true;
        }

        private static bool CheckPackageId(
           RichReportTemplatePackage package,
           IRichReport report,
           RichReportTemplatePackageValidationOptions options,
           List<RichReportValidationIssue> issues)
        {
            var uniqueId = report.GetUniqueId();

            var mismatch = !string.Equals(package.PackageId, uniqueId, StringComparison.OrdinalIgnoreCase);
            if (!mismatch) return false;

            if (options.ReportMismatchPolicy == ReportIdentityMismatchPolicy.Reject)
            {
                issues.Add(new RichReportValidationIssue(
                    RichReportValidationSeverity.Error,
                    $"Package was exported from packageId '{package.PackageId}', but the target report is " +
                    $"'{uniqueId}'.",
                    TemplateImportFailureReason.ReportMismatch));
            }
            else
            {
                issues.Add(new RichReportValidationIssue(
                    RichReportValidationSeverity.Warning,
                    "Package was exported from a different report."));
            }

            return true;
        }

        private static bool CheckApp(
            RichReportTemplatePackage package,
            IRichReportAppInfo appInfo,
            RichReportTemplatePackageValidationOptions options,
            List<RichReportValidationIssue> issues)
        {
            if (package.AppExportData is null || appInfo is null) return false;

            var mismatch = !string.Equals(package.AppExportData.AppId, appInfo.AppId, StringComparison.OrdinalIgnoreCase);
            if (!mismatch) return false;

            if (options.AppMismatchPolicy == AppIdentityMismatchPolicy.Reject)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    $"Package was exported from app '{package.AppExportData.AppName}' " +
                    $"(id '{package.AppExportData.AppId}'), but this app is " +
                    $"'{appInfo.AppName}' (id '{appInfo.AppId}').",
                    TemplateImportFailureReason.AppMismatch));
            }
            else
            {
                issues.Add(new(RichReportValidationSeverity.Warning,
                    $"Package was exported from a different application " +
                    $"('{package.AppExportData.AppName}')."));
            }

            return true;
        }

        //private static bool CheckReport(
        //    RichReportTemplatePackage package,
        //    IReportInfo reportInfo,
        //    RichReportTemplatePackageValidationOptions options,
        //    List<RichReportValidationIssue> issues)
        //{
        //    if (package.ReportExportData is null)
        //    {
        //        if (options.ReportMismatchPolicy == ReportIdentityMismatchPolicy.Reject)
        //        {
        //            issues.Add(new RichReportValidationIssue(
        //                RichReportValidationSeverity.Error, "ReportExportData not found",
        //                TemplateImportFailureReason.ReportMismatch));

        //            return false;
        //        }
        //    }

        //    var mismatch = !Equals(package.ReportExportData.Id, reportInfo.Id);
        //    if (!mismatch) return false;

        //    if (options.ReportMismatchPolicy == ReportIdentityMismatchPolicy.Reject)
        //    {
        //        issues.Add(new RichReportValidationIssue(
        //            RichReportValidationSeverity.Error,
        //            $"Package was exported from report '{package.ReportExportData.Id}', but the target report is " +
        //            $"'{reportInfo.Id}'.",
        //            TemplateImportFailureReason.ReportMismatch));
        //    }
        //    else
        //    {
        //        issues.Add(new RichReportValidationIssue(
        //            RichReportValidationSeverity.Warning,
        //            "Package was exported from a different report."));
        //    }

        //    return true;
        //}

        private static bool CheckShape(RichReportTemplatePackage package, List<RichReportValidationIssue> issues)
        {
            if (package.Template is null)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    "Package contains no template.", TemplateImportFailureReason.InvalidTemplate));
                return false;
            }

            if (string.IsNullOrWhiteSpace(package.Template.Name))
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    "Template has no name.", TemplateImportFailureReason.InvalidTemplate));
                return false;
            }

            if (package.Template.Content is null || package.Template.Content.Length == 0)
            {
                issues.Add(new(RichReportValidationSeverity.Error,
                    "Template has no content.", TemplateImportFailureReason.InvalidTemplate));
                return false;
            }

            return true;
        }

        private static RichReportTemplateVersionCheckResult CheckVersion(
            RichReportTemplate template,
            RichReportTemplateVersion current,
            List<RichReportValidationIssue> issues)
        {
            var checkResult = RichReportTemplateVersionChecker.GetCheckResult(template, current);
           
            switch (checkResult.State)
            {
                case RichReportTemplateVersionState.TemplateVersionEqualsApp:
                    break;

                case RichReportTemplateVersionState.TemplateVersionLowerThanApp:
                    issues.Add(new(RichReportValidationSeverity.Warning,
                        $"Template version '{template.Version}' is older than the current " +
                        $"'{current}'. It will need to be upgraded during import."));
                    break;

                case RichReportTemplateVersionState.VersionNull:
                    issues.Add(new(RichReportValidationSeverity.Warning,
                        "Template has no version. It will be treated as legacy and upgraded during import."));
                    break;

                case RichReportTemplateVersionState.TemplateVersionHigherThanApp:
                    issues.Add(new(RichReportValidationSeverity.Error,
                        $"Template version '{template.Version}' is newer than the application " +
                        $"('{current}'). Update the application to import this file.",
                        TemplateImportFailureReason.TemplateTooNew));
                    break;
            }
            return checkResult;
        }
    }
}

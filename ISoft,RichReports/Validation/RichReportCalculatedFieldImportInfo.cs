using ISoft.RichEdit.Documents.Analyzing;
using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ISoft.RichReports.Validation
{
    public enum RichReportValidationSeverity 
    {
        Info, 
        Warning, 
        Error 
    }

    public sealed class RichReportValidationIssue
    {
        public RichReportValidationIssue(
            RichReportValidationSeverity severity,
            string message,
            TemplateImportFailureReason? reason = null,
            Exception exception = null)
        {
            Severity = severity;
            Message = message;
            Reason = reason;
            Exception = exception;
        }

        public RichReportValidationSeverity Severity { get; }

        public string Message { get; }

        public TemplateImportFailureReason? Reason { get; }

        public Exception Exception { get; }
    }

    /// <summary>Non-throwing result of package validation.</summary>
    public sealed class RichReportTemplatePackageValidationResult
    {
        public RichReportTemplatePackageValidationResult(
            RichReportTemplatePackage package,
            IReadOnlyList<RichReportValidationIssue> issues,
            RichReportTemplateVersionCheckResult versionCheckResult,
            bool schemaOk,
            bool integrityOk,
            bool appMismatch,
            bool reportMismatch,
            bool shapeOk)
        {
            Package = package;
            Issues = issues;
            VersionCheckResult = versionCheckResult;
            SchemaOk = schemaOk;
            IntegrityOk = integrityOk;
            AppMismatch = appMismatch;
            ReportMismatch = reportMismatch;
            ShapeOk = shapeOk;
        }

        public RichReportTemplatePackage Package { get; }

        public IReadOnlyList<RichReportValidationIssue> Issues { get; }

        public RichReportTemplateVersionCheckResult VersionCheckResult { get; }

        public RichReportTemplateVersionState TemplateVersionState => VersionCheckResult.State;

        public bool AppMismatch { get; }

        public bool ReportMismatch { get; }

        public bool SchemaOk { get; }

        public bool IntegrityOk { get; }

        public bool ShapeOk { get; }

        public bool HasErrors => Issues.Any(i => i.Severity == RichReportValidationSeverity.Error);

        public bool HasWarnings => Issues.Any(i => i.Severity == RichReportValidationSeverity.Warning);

        public bool IsValid => !HasErrors;

        public bool UpgradeRequired => VersionCheckResult.UpgradeRequired;
    }

    // -------------------------------------------------------------
    // Calculated-field conflict model
    // -------------------------------------------------------------

    public enum RichReportCalculatedFieldImportMode
    {
        [Display(Name ="حقول التصميم فقط")]
        TemplateDocumentFieldsOnly,
        [Display(Name = "جميع الحقول")]
        AllFields
    }

    public enum RichReportCalculatedFieldConflictKind
    {
        /// <summary>Field exists only in the package — will be added.</summary>
        NewInPackage,

        /// <summary>Field exists in both with identical definition — no action.</summary>
        Identical,

        /// <summary>Field exists in both with different definition — needs user decision.</summary>
        Different,
    }

    public enum RichReportCalculatedFieldImportAction
    {
        /// <summary>Import the package's field as New</summary>
        [Display(Name = "إستيراد")]
        Import,

        /// <summary>Overwrite the report's field with the package's definition.</summary>
        [Display(Name = "إستبدال")]
        Replace,

        /// <summary>Import the package's field under a new name.</summary>
        [Display(Name = "إعادة تسمية")]
        Rename,

        /// <summary>Keep the report's existing field, discard the package's.</summary>
        [Display(Name = "تجاهل")]
        KeepExisting,
    }

    public sealed class RichReportCalculatedFieldConflict
    {
        public RichReportCalculatedFieldConflict(
            IRichReportCalculatedFieldInfo packageField,
            IRichReportCalculatedFieldInfo reportField,
            RichReportCalculatedFieldConflictKind kind,
            IReadOnlyList<string> differingProperties)
        {
            PackageField = packageField;
            ReportField = reportField;
            Kind = kind;
            DifferingProperties = differingProperties;
        }

        public IRichReportCalculatedFieldInfo PackageField { get; }
        public IRichReportCalculatedFieldInfo ReportField { get; }
        public RichReportCalculatedFieldConflictKind Kind { get; }
        public IReadOnlyList<string> DifferingProperties { get; }

        public bool RequiresUserDecision => Kind == RichReportCalculatedFieldConflictKind.Different;

        public RichReportCalculatedFieldImportAction KindToImportAction()
        {
            return Kind switch
            {
                RichReportCalculatedFieldConflictKind.NewInPackage => RichReportCalculatedFieldImportAction.Import,
                RichReportCalculatedFieldConflictKind.Identical => RichReportCalculatedFieldImportAction.KeepExisting,
                RichReportCalculatedFieldConflictKind.Different => RichReportCalculatedFieldImportAction.Replace,
                _ => throw new NotImplementedException($"{Kind}")
            };
        }

        public string Summary => Kind switch
        {
            RichReportCalculatedFieldConflictKind.NewInPackage => "حقل جديد (سيُضاف)",
            RichReportCalculatedFieldConflictKind.Identical => "مطابق (لن يتغير)",
            RichReportCalculatedFieldConflictKind.Different => "يختلف في: " + string.Join("، ", DifferingProperties),
            _ => string.Empty
        };
    }

    public sealed class RichReportCalculatedFieldImportItem
    {
        public Guid? Id { get; set; }

        public RichReportCalculatedFieldImportAction Action { get; set; }

        public string RenamedFieldDisplayName { get; set; }
    }

    // -------------------------------------------------------------
    // Aggregate analysis result (what the wizard's preview page shows)
    // -------------------------------------------------------------

    public sealed class RichReportTemplatePackageAnalysisResult
    {
        public RichReportTemplatePackage Package { get; set; }

        public RichDocumentAnalysisResult DocumentAnalysis { get; set; }
    }

    // -------------------------------------------------------------
    // Request / result for the final process step
    // -------------------------------------------------------------

    public sealed class RichReportTemplateImportRequest
    {
        public RichReportTemplatePackage Package { get; set; }

        public IReadOnlyList<RichReportCalculatedFieldImportItem> CalculatedFields { get; set; } = [];
    }

    public sealed class RichReportTemplatePackageImportOptions
    {
        public static RichReportTemplatePackageImportOptions Default { get; } = new();

        /// <summary>Policy for template Id/Name. Default: preserve.</summary>
        public RichTemplateIdentityPolicy TemplateIdentityPolicy { get; set; } = RichTemplateIdentityPolicy.PreserveIdentity;

        /// <summary>Automatically run <see cref="IRichReportTemplatesUpgradeService"/> on older templates. Default: on.</summary>
        public bool UpgradeTemplateIfNeeded { get; set; } = true;
    }

    public sealed class RichReportTemplateImportResult
    {
        public IRichReportTemplate Template { get; set; }

        public bool WasUpgraded { get; set; }

        public bool IdentityChanged { get; set; }

        public IReadOnlyList<RichCalculatedFieldApplyResultItem> CalculatedFieldApplyResults { get; set; } = [];
    }
}

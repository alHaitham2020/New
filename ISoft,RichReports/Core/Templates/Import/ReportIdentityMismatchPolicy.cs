namespace ISoft.RichReports.Core.Templates.Import
{
    /// <summary>What to do when the file was exported by a different report.</summary>
    public enum ReportIdentityMismatchPolicy
    {
        /// <summary>Accept; caller sees <see cref="RichTemplateImportResult.ReportMismatch"/> == true.</summary>
        Ignore = 0,

        /// <summary>Reject with <see cref="TemplateImportFailureReason.ReportMismatch"/>.</summary>
        Reject = 1,
    }
}

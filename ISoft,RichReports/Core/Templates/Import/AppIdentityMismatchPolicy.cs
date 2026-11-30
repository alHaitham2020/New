namespace ISoft.RichReports.Core.Templates.Import
{
    /// <summary>What to do when the file was exported by a different application.</summary>
    public enum AppIdentityMismatchPolicy
    {
        /// <summary>Accept; caller sees <see cref="RichTemplateImportResult.AppMismatch"/> == true.</summary>
        Ignore = 0,

        /// <summary>Reject with <see cref="TemplateImportFailureReason.AppMismatch"/>.</summary>
        Reject = 1,
    }
}

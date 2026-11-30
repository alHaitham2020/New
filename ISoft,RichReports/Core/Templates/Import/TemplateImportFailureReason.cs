namespace ISoft.RichReports.Core.Templates.Import
{
    public enum TemplateImportFailureReason
    {
        MalformedPayload = 0,
        UnsupportedSchemaVersion = 1,
        IntegrityCheckFailed = 2,
        AppMismatch = 3,
        ReportMismatch = 4,
        TemplateTooNew = 5,
        InvalidTemplate = 6,
        UpgradeFailed = 7,
    }
}

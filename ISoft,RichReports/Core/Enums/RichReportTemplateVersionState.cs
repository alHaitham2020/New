namespace ISoft.RichReports.Core.Enums
{
    public enum RichReportTemplateVersionState
    {
        None = 0,
        VersionNull = 1,
        TemplateVersionLowerThanApp = 2,
        TemplateVersionEqualsApp = 3,
        TemplateVersionHigherThanApp = 4,
        UnknownVersionState = 5
    }
}

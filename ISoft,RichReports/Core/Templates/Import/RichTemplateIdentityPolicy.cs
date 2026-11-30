namespace ISoft.RichReports.Core.Templates.Import
{

    /// <summary>How to assign <see cref="IRichReportTemplate.Id"/> / <see cref="IRichReportTemplate.Name"/> on import.</summary>
    public enum RichTemplateIdentityPolicy
    {
        /// <summary>Keep source Id (generate one only if absent). Name preserved. Overwrite semantics.</summary>
        PreserveIdentity = 0,

        /// <summary>Always assign a new Id. Name preserved. Safe "import as copy".</summary>
        RegenerateId = 1,

        /// <summary>New Id and append <see cref="RichReportTemplatePackageImportOptions.RenameSuffix"/> to the name.</summary>
        RegenerateIdAndRename = 2,
    }
}

namespace ISoft.RichReports.Core.Templates.Export
{
    public sealed class RichTemplatePackageExportOptions
    {
        public static RichTemplatePackageExportOptions Default { get; } = new();

        /// <summary>Strip thumbnail from the package (smaller files).</summary>
        public bool IncludeCalculatedFields { get; set; } = true;

        /// <summary>Strip thumbnail from the package (smaller files).</summary>
        public bool IncludeThumbnail { get; set; } = true;

        /// <summary>Strip template content (used for metadata-only exports).</summary>
        public bool IncludeContent { get; set; } = true;

        /// <summary>Compute and embed a SHA-256 of the content.</summary>
        public bool IncludeChecksum { get; set; } = true;

        /// <summary>Throw when <c>template.Content</c> is null/empty instead of exporting metadata only.</summary>
        public bool RequireContent { get; set; } = true;
    }
}

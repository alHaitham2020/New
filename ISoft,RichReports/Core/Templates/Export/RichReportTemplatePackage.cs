using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Core.Templates.Export
{
    /// <summary>
    /// Serialized export package. The <see cref="SchemaVersion"/> is the
    /// **contract** between <see cref="IRichReportTemplateExporter"/> and
    /// <see cref="IRichReportTemplateImporter"/>; increment it whenever the
    /// shape of this DTO changes in a breaking way.
    /// </summary>
    public sealed class RichReportTemplatePackage
    {
        /// <summary>Current wire format version. Importers must accept ≤ this.</summary>
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion { get; set; } = CurrentSchemaVersion;

        public string PackageId { get; set; }

        public RichReportExportData ReportExportData { get; set; }

        public RichReportAppExportData AppExportData { get; set; }

        public List<RichReportCalculatedFieldInfo> CalculatedFields { get; set; }

        /// <summary>Template payload. Uses the interface so plugins can supply their own.</summary>
        public RichReportTemplate Template { get; set; }

        /// <summary>UTC timestamp — never <see cref="DateTime.Now"/>, to avoid timezone ambiguity.</summary>
        public DateTime ExportDateUtc { get; set; }

        /// <summary>SHA-256 (hex) of <see cref="IRichReportTemplate.Content"/>, for integrity checks.</summary>
        public string ContentChecksum { get; set; }
    }
}

using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Models;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Export
{
    public interface IRichReportTemplateExporter
    {
        /// <summary>Serializes to a string; no I/O.</summary>
        RichReportTemplateExportResult Export(
            IRichReportTemplateExportInfoProvider infoProvider,
            IRichReportTemplate template,
            RichTemplatePackageExportOptions options = null);

        /// <summary>
        /// Writes the export package to a file. The write is atomic: either the file
        /// is fully written, or it is left untouched.
        /// </summary>
        /// <param name="overwrite">When <c>false</c>, throws if the file already exists.</param>
        Task<RichReportTemplateExportResult> ExportToFileAsync(string filePath, IRichReportTemplateExportInfoProvider infoProvider, IRichReportTemplate template, RichTemplatePackageExportOptions options = null, bool overwrite = true, CancellationToken ct = default);

        /// <summary>
        /// Writes the export package to the given stream as UTF-8 (no BOM).
        /// </summary>
        /// <param name="leaveOpen">
        /// When <c>true</c> (default), the caller retains ownership of the stream.
        /// </param>
        Task<RichReportTemplateExportResult> ExportToStreamAsync(Stream stream, IRichReportTemplateExportInfoProvider infoProvider, IRichReportTemplate template, RichTemplatePackageExportOptions options = null, bool leaveOpen = true, CancellationToken ct = default);
    }
}

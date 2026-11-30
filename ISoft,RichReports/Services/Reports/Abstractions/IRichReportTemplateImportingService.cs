using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Validation;
using ISoft.Utils.Data;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Abstractions
{
    public interface IRichReportTemplateImportingService
    {
        Task<RichReportTemplatePackageAnalysisResult> AnalyzePackageAsync(RichReportTemplatePackage package, CancellationToken ct = default);

        Task<RichReportTemplateImportResult> ImportAsync(RichReportTemplateImportRequest request, RichReportTemplatePackageImportOptions options, IProgress<ProgressData> progress = null, CancellationToken ct = default);

        Task<RichReportTemplatePackageValidationResult> ValidatePackageAsync(Stream stream, CancellationToken ct = default);

        Task<RichReportTemplatePackageValidationResult> ValidatePackageAsync(string filePath, CancellationToken ct = default);
    }
}

using ISoft.RichEdit.Documents.Analyzing;
using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Helpers;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportTemplatePackageAnalyzer
    {
        Task<RichReportTemplatePackageAnalysisResult> AnalyzeAsync(
            RichReportTemplatePackage package,
            IRichReport report,
            CancellationToken ct = default);
    }

    public sealed class RichReportTemplatePackageAnalyzer : IRichReportTemplatePackageAnalyzer
    {
        public RichReportTemplatePackageAnalyzer()
        {

        }

        public async Task<RichReportTemplatePackageAnalysisResult> AnalyzeAsync(
            RichReportTemplatePackage package,
            IRichReport report,
            CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(package, nameof(package));
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));

            var documentAnalysis = package.Template?.Content is { Length: > 0 } content
                ? await new RichDocumentTemplateAnalyzer(report).AnalyzeAsync(content, ct)
                : new RichDocumentAnalysisResult();
          
            return new RichReportTemplatePackageAnalysisResult
            {
                Package = package,
                DocumentAnalysis = documentAnalysis,
            };
        }
    }
}

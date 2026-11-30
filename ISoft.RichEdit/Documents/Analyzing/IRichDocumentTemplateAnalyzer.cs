using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Documents.Analyzing
{
    public interface IRichDocumentTemplateAnalyzer
    {
        Task<RichDocumentAnalysisResult> AnalyzeAsync(byte[] documentContent, CancellationToken ct = default);
    }
}

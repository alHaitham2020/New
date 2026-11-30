using ISoft.RichEdit.Abstractions;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Documents.Servers;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Documents.Analyzing
{
    public sealed class RichDocumentTemplateAnalyzer : IRichDocumentTemplateAnalyzer
    {
        private readonly IRichServiceContainer _container;

        public RichDocumentTemplateAnalyzer(IRichServiceContainer container)
            => _container = container ?? throw new ArgumentNullException(nameof(container));

        public async Task<RichDocumentAnalysisResult> AnalyzeAsync(byte[] documentContent, CancellationToken ct = default)
        {
            if (documentContent is null || documentContent.Length == 0)
                return new RichDocumentAnalysisResult();

            RichDocumentServer server = null;
            try
            {
                server = new RichDocumentServer();
                if (!await server.LoadTemplateAsync(documentContent)) return new RichDocumentAnalysisResult();

                var service = _container.GetService<IRichEditDocumentFieldManagerService>();

                var fields = new List<RichFieldAnalysisItem>();
                var unknown = new HashSet<string>();
                var warnings = new List<string>();
                var calcRefs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var dataRefs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int total = 0;

                server.Document.ProcessSubDocuments(sd =>
                {
                    total += sd.Fields.Count;
                    for (int i = 0; i < sd.Fields.Count; i++)
                    {
                        var field = sd.Fields[i];
                        var rawCode = sd.GetText(field.CodeRange);
                        var code = service.GetFieldCode(rawCode);

                        if (code == null)
                        {
                            unknown.Add(rawCode);
                            fields.Add(new RichFieldAnalysisItem(null, rawCode));
                            continue;
                        }

                        fields.Add(new RichFieldAnalysisItem(code, rawCode));

                        if (code.FieldType == RichEditFieldType.ExpressionEditCalculatedField)
                        {
                            var name = code.FieldProperty;
                            if (!string.IsNullOrWhiteSpace(name) && !calcRefs.Contains(name)) calcRefs.Add(name);
                        }
                        else if (code.FieldType == RichEditFieldType.MergeField)
                        {
                            var name = code.FieldProperty;
                            if (!string.IsNullOrWhiteSpace(name) && !dataRefs.Contains(name)) dataRefs.Add(name);
                        }
                    }
                }, RichDocumentSearchScope.All);

                if (unknown.Count > 0)
                    warnings.Add($"{unknown.Count} unsupported field(s) found in the template.");

                return new RichDocumentAnalysisResult
                {
                    TotalFieldCount = total,
                    Fields = fields,
                    UnknownFields = unknown,
                    ReferencedCalculatedFields = calcRefs,
                    ReferencedDataFields = dataRefs,
                    Warnings = warnings
                };
            }
            finally
            {
                server?.Dispose();
            }
        }
    }
}

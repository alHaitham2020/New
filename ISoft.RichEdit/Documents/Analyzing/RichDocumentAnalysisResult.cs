using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Analyzing
{
    public sealed class RichDocumentAnalysisResult
    {
        public int TotalFieldCount { get; set; }

        public IReadOnlyList<RichFieldAnalysisItem> Fields { get; set; } = [];

        public IReadOnlyCollection<string> UnknownFields { get; set; } = new HashSet<string>();

        public IReadOnlyCollection<string> ReferencedCalculatedFields { get; set; } = new HashSet<string>();

        public IReadOnlyCollection<string> ReferencedDataFields { get; set; } = new HashSet<string>();

        public IReadOnlyList<string> Warnings { get; set; } = [];

        public bool IsEmpty => TotalFieldCount == 0;
    }
}

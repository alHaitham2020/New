using ISoft.RichEdit.Fields.Codes;

namespace ISoft.RichEdit.Documents.Analyzing
{
    public sealed class RichFieldAnalysisItem
    {
        public RichFieldAnalysisItem(IRichFieldCode fieldCode, string rawCode)
        {
            FieldCode = fieldCode;
            RawCode = rawCode;
        }

        public IRichFieldCode FieldCode { get; }

        public string RawCode { get; }

        public bool IsSupported => FieldCode != null;
    }
}

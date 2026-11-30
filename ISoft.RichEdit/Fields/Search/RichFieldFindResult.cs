using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.Fields.Codes;

namespace ISoft.RichEdit.Fields.Search
{
    public class RichFieldFindResult : IRichFieldFindResult
    {
        public RichFieldFindResult(IRichFieldCode fieldCode, Field field)
        {
            FieldCode = fieldCode;
            Field = field;
        }

        public IRichFieldCode FieldCode { get; }

        public Field Field { get; }
    }
}

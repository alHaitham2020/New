using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.Fields.Codes;
namespace ISoft.RichEdit.Fields.Search
{
    public interface IRichFieldFindResult
    {
        IRichFieldCode FieldCode { get; }

        Field Field { get; }
    }
}

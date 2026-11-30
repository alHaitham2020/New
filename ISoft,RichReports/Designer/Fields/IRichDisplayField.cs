using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichReports.Core.Abstractions.Fields;
using ISoft.RichReports.Fields;

namespace ISoft.RichReports.Designer.Fields
{
    public interface IRichDisplayField : IRichFieldNode, IRichFieldHighlightInfo, ISupportRichFieldCodeEqualityComparer
    {
        new IRichDisplayFieldGroup ParentGroup { get; }

        RichEditFieldInfo FieldInfo { get; }

        RichEditFieldType FieldType { get; }

        bool IsNestedPictureField { get; }

        bool PreventMultipleInsertion { get; }

        object CreateFieldOptions();
    }
}

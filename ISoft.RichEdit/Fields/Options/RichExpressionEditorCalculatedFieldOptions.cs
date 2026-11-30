using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichExpressionEditorCalculatedFieldOptions : RichBarcodeFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.ExpressionEditCalculatedField;

        [RichFieldArgument(0)]
        public string FieldName { get; set; }

        public static RichExpressionEditorCalculatedFieldOptions Create(string fieldName, RichEditFieldFormat? format = null)
        {
            return new RichExpressionEditorCalculatedFieldOptions()
            {
                FieldName = fieldName,
                Format = format
            };
        }
    }
}

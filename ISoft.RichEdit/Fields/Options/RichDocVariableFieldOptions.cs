using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichDocVariableFieldOptions : RichFormatableFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.DocVariableField;

        [RichFieldArgument(0)]
        public string VariableName { get; set; }

        public static RichDocVariableFieldOptions Create(string variableName, RichEditFieldFormat? format = null)
        {
            return new RichDocVariableFieldOptions()
            {
                VariableName = variableName,
                Format = format
            };
        }
    }
}

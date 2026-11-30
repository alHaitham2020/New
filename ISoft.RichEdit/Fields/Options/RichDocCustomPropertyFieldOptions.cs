using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichDocCustomPropertyFieldOptions : RichFormatableFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.CustomPropertyField;

        [RichFieldArgument(0)]
        public string PropertyName { get; set; }

        public static RichDocCustomPropertyFieldOptions Create(string propertyName, RichEditFieldFormat? format = null)
        {
            return new RichDocCustomPropertyFieldOptions()
            {
                PropertyName = propertyName,
                Format = format
            };
        }
    }
}

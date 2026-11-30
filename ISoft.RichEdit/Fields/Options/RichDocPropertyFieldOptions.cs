using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichDocPropertyFieldOptions : RichFormatableFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.DocPropertyField;

        [RichFieldArgument(0)]
        public string PropertyName { get; set; }

        public static RichDocPropertyFieldOptions Create(string propertyName, RichEditFieldFormat? format = null)
        {
            return new RichDocPropertyFieldOptions()
            {
                PropertyName = propertyName,
                Format = format
            };
        }
    }
}

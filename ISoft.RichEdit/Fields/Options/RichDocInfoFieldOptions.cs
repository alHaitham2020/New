using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichDocInfoFieldOptions : RichFormatableFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.InfoField;

        [RichFieldArgument(0)]
        public string PropertyName { get; set; }

        public static RichDocInfoFieldOptions Create(string propertyName, RichEditFieldFormat? format = null)
        {
            return new RichDocInfoFieldOptions()
            {
                PropertyName = propertyName,
                Format = format
            };
        }
    }
}

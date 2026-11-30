using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;

namespace ISoft.RichEdit.Fields.Options
{
    public class RichFormatableFieldOptions : RichFormatableFieldOptionsBase
    {
        private readonly RichEditFieldType _fieldType;

        public override RichEditFieldType FieldType => _fieldType;

        public RichFormatableFieldOptions(RichEditFieldType fieldType, RichEditFieldFormat? format = null)
        {
            _fieldType = fieldType;
            Format = format;
        }

        public static RichFormatableFieldOptions Create(RichEditFieldType fieldType,RichEditFieldFormat? format = null)
        {
            return new RichFormatableFieldOptions(fieldType, format);
        }
    }
}

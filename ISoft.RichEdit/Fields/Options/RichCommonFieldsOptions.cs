using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    /// <summary>
    /// Common Options Can be Shared for any fields
    /// </summary>
    public class RichCommonFieldsOptions : RichFormatableFieldOptions
    {
        [RichFieldArgument(0)]
        public string FirstArgument { get; set; }

        public RichCommonFieldsOptions(RichEditFieldType fieldType, string firstArgument, RichEditFieldFormat? format = null) : base(fieldType, format)
        {
            FirstArgument = firstArgument;
        }

        public static RichCommonFieldsOptions Create(RichEditFieldType fieldType, string firstArgument, RichEditFieldFormat? format = null)
        {
            return new RichCommonFieldsOptions(fieldType, firstArgument, format);
        }
    }
}

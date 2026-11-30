using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    /// <summary>
    /// Options for HYPERLINK fields
    /// </summary>
    public class RichHyperlinkFieldOptions : RichFormatableFieldOptionsBase
    {
        public override RichEditFieldType FieldType => RichEditFieldType.HyperlinkField;

        [RichFieldArgument(0)]
        public string Url { get; set; }

        public static RichHyperlinkFieldOptions Create(string url, RichEditFieldFormat? format = null)
        {
            return new RichHyperlinkFieldOptions()
            {
                Url = url,
                Format = format
            };
        }
    }
}

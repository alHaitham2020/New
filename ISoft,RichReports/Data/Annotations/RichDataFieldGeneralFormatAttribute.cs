using ISoft.RichEdit.Fields.Formatting;

namespace ISoft.RichReports.Data.Annotations
{
    public class RichDataFieldGeneralFormatAttribute : RichDataFieldFormatAttributeBase
    {
        private readonly RichFieldGeneralFormatType _formatType;

        public RichDataFieldGeneralFormatAttribute(RichFieldGeneralFormatType formatType)
        {
            _formatType = formatType;
        }

        public override RichEditFieldFormat? GetFormat()
        {
            return RichFieldFormatHelper.GetGeneralFormat(_formatType);
        }
    }
}

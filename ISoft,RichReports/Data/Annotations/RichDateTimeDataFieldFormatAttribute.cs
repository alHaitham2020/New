using ISoft.RichEdit.Fields.Formatting;

namespace ISoft.RichReports.Data.Annotations
{
    public class RichDateTimeDataFieldFormatAttribute : RichDataFieldFormatAttributeBase
    {
        private readonly RichFieldDateTimeFormatType _formatType;

        public RichDateTimeDataFieldFormatAttribute(RichFieldDateTimeFormatType formatType)
        {
            _formatType = formatType;
        }

        public override RichEditFieldFormat? GetFormat()
        {
            return RichFieldFormatHelper.GetDateTimeFormat(_formatType);
        }
    }
}

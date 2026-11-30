using ISoft.RichEdit.Fields.Formatting;

namespace ISoft.RichEdit.Fields.Switches
{
    public static class RichFieldSwitchExtensions
    {
        public static RichEditFieldFormat? GetFormat(this IRichFieldSwitch fieldSwitch)
        {
            return TryGetFormat(fieldSwitch, out var format) ? format : null;
        }

        public static bool TryGetFormat(this IRichFieldSwitch fieldSwitch, out RichEditFieldFormat resultFormat)
        {
            if (fieldSwitch==null || !fieldSwitch.IsFormatSwitch || !fieldSwitch.IsValid())
            {
                resultFormat = RichEditFieldFormat.Empty;
                return false;
            }

            return RichFieldFormatManager
                    .Current
                    .TryGetFormatForValue(
                        fieldSwitch.SwitchType.ToFormatType(),
                        fieldSwitch.SwitchValue,
                        out resultFormat);
        }
    }
}

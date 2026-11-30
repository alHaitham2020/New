using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.RichEdit.Fields.Options
{
    public abstract class RichFormatableFieldOptionsBase : RichFieldOptionsBase
    {
        [RichFieldFormatSwitch]
        public RichEditFieldFormat? Format { get; set; }

        [RichFieldSwitch(RichFieldSwitchKeys.GeneralFormat.MERGEFORMAT)]
        public bool PreserveFormatting { get; set; }
    }
}

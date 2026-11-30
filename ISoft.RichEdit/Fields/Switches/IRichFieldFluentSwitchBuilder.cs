using ISoft.RichEdit.Fields.Formatting;

namespace ISoft.RichEdit.Fields.Switches
{
    public interface IRichFieldFluentSwitchBuilder
    {
        IRichFieldFluentSwitchBuilder AddDateTimeFormat(string formatValue);

        IRichFieldFluentSwitchBuilder AddGeneralFormat(string formatValue);

        IRichFieldFluentSwitchBuilder AddNumericFormat(string formatValue);

        IRichFieldFluentSwitchBuilder AddFieldSwitch(string switchCode, string switchValue);

        IRichFieldFluentSwitchBuilder AddFieldSwitch(string switchCode);

        IRichFieldFluentSwitchBuilder AddFieldFormat(RichEditFieldFormat format);

        IRichFieldFluentSwitchBuilder AddGeneralFormat(RichFieldGeneralFormatType formatType);

        IRichFieldFluentSwitchBuilder AddNumericFormat(RichFieldNumericFormatType formatType);

        IRichFieldFluentSwitchBuilder AddDateTimeFormat(RichFieldDateTimeFormatType formatType);

        IRichFieldFluentSwitchBuilder Remove(string switchCode);

        IRichFieldSwitchReadOnlyCollection Build();

        string BuildString();

        
    }
}

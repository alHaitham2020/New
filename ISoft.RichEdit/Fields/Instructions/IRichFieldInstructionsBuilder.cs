using ISoft.RichEdit.Fields.Arguments;
using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Switches;

namespace ISoft.RichEdit.Fields.Instructions
{
    public interface IRichFieldInstructionsBuilder
    {
        void BuildInstructions(IRichFieldCode fieldCode, object options, InstructionsBuilderTargets targets);

        void BuildInstructions(IRichFieldCode fieldCode, object options);

        void BuildFieldArguments(IRichFieldArgumentCollection arguments, object options);

        void BuildFieldSwitches(IRichFieldSwitchCollection switches, object options);

        string GetFieldSwitchesBuildString(object options);

        string GetFieldArgumentsBuildString(object options);
    }
}

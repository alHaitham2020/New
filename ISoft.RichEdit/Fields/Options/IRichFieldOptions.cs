using ISoft.RichEdit.Fields.Core;

namespace ISoft.RichEdit.Fields.Options
{
    public interface IRichFieldOptions
    {
        RichEditFieldType FieldType { get; }

        bool CanApplyArgumentValue(string propertyName);

        bool CanApplySwitchValue(string propertyName);
    }
}

using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Localization;

namespace ISoft.RichEdit.Documents.Fields
{
    public interface IRichEditFieldDisplayNameProvider
    {
        string GetDisplayName(RichEditFieldType fieldType);
    }

    public class RichEditFieldDisplayNameProvider : IRichEditFieldDisplayNameProvider
    {
        public string GetDisplayName(RichEditFieldType fieldType)
        {
            return RichFieldTypeNamesLocalizer.Get(fieldType);
        }
    }
}

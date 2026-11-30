using ISoft.RichEdit.Fields.Core;
using ISoft.Utils.Localization;

namespace ISoft.RichEdit.Localization
{
    public class RichFieldTypeNamesLocalizer : ResourceManagerLocalizerBase<RichEditFieldType>
    {
        public const string ResourceFilePath = "ISoft.RichEdit.Localization.Resources.RichFieldTypeNameResources";

        protected override string ResourceBaseName => ResourceFilePath;

        public static readonly IResourceManagerLocalizer<RichEditFieldType> Current = new RichFieldTypeNamesLocalizer();

        public RichFieldTypeNamesLocalizer()
        {
            
        }

        public static string Get(RichEditFieldType id)
        {
            return Current.GetLocalizedString(id);
        }
    }
}

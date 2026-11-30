using ISoft.RichEdit.RichProperties;
using ISoft.Utils.Localization;

namespace ISoft.RichEdit.Localization
{
    public class RichDocumentPropertiesLocalizer : ResourceManagerLocalizerBase<RichDocumentPropertyId>
    {
        public const string ResourceFilePath = "ISoft.RichEdit.Localization.Resources.RichDocumentPropertiesResources";

        protected override string ResourceBaseName => ResourceFilePath;

        public static readonly IResourceManagerLocalizer<RichDocumentPropertyId> Current = new RichDocumentPropertiesLocalizer();

        public RichDocumentPropertiesLocalizer()
        {

        }

        public static string Get(RichDocumentPropertyId id)
        {
            return Current.GetLocalizedString(id);
        }
    }
}

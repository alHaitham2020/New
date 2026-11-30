using ISoft.RichEdit.Localization;

namespace ISoft.RichEdit.RichProperties
{
    /// <summary>
    /// default provider with English and Arabic localization support
    /// </summary>
    public class RichDocumentPropertyDisplayNameProvider : IRichDocumentPropertyDisplayNameProvider
    {
        public RichDocumentPropertyDisplayNameProvider()
        {

        }

        public string GetDisplayName(RichDocumentPropertyId id)
        {
            return RichDocumentPropertiesLocalizer.Get(id);
        }
    }
}

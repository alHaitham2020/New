using DevExpress.XtraRichEdit.API.Native;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentCustomPropertiesManagerService
    {
        string GetDisplayName(string propertyName);

        void UpdateProperties(DocumentCustomProperties properties);
    }
}

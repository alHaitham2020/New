using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.RichProperties;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentPropertiesManagerService
    {
        string GetDisplayName(RichDocumentPropertyId id);

        string GetDisplayName(string name);

        void UpdateDesignProperties(DocumentProperties properties, object template);

        void UpdatePreviewProperties(DocumentProperties properties, object template);
    }
}

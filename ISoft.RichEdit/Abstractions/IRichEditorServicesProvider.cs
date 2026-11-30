using System.ComponentModel.Design;

namespace ISoft.RichEdit.Abstractions
{
    public interface IRichEditorServicesProvider
    {
        void CopyRequiredEditorServices(IServiceContainer targetContainer);

        void CopyRequiredEditorPreviewServices(IServiceContainer targetContainer);

        void CopyRequiredEditorDesignServices(IServiceContainer targetContainer);
    }
}

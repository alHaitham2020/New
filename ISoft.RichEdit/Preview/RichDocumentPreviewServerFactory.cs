using ISoft.RichEdit.Abstractions;

namespace ISoft.RichEdit.Preview
{
    public class RichDocumentPreviewServerFactory : IRichDocumentPreviewServerFactory
    {
        public RichDocumentPreviewServerFactory()
        {
        }

        public IRichDocumentPreviewServer Create(IRichServiceContainer serviceContainer)
        {
            return RichDocumentPreviewServer.Create(serviceContainer);
        }
    }
}

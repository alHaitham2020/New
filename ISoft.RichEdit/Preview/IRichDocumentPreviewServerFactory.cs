using ISoft.RichEdit.Abstractions;

namespace ISoft.RichEdit.Preview
{
    /// <summary>
    /// Factory for creating template servers
    /// </summary>
    public interface IRichDocumentPreviewServerFactory
    {
        IRichDocumentPreviewServer Create(IRichServiceContainer serviceContainer);
    }
}

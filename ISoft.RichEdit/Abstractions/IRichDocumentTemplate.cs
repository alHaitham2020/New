
namespace ISoft.RichEdit.Abstractions
{
    public interface IRichDocumentTemplate
    {
        string Name { get; }

        byte[] Content { get; }

        byte[] Thumbnail { get; }

        string Version { get; }
    }
}

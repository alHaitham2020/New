
namespace ISoft.RichEdit.Abstractions
{
    public interface IRichDocumentTemplateSource
    {
        byte[] Content { get; }

        object Template { get; }
    }

    public class RichDocumentTemplateSource : IRichDocumentTemplateSource
    {
        public RichDocumentTemplateSource(object template, byte[] content)
        {
            Template = template;
            Content = content;
        }

        public object Template { get; }

        public byte[] Content { get; }

        public static RichDocumentTemplateSource Create(object template, byte[] content) => new(template, content);
    }
}

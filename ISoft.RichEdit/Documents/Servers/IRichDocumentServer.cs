using DevExpress.XtraRichEdit;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Documents.Servers
{
    public interface IRichDocumentServer : IRichEditDocumentServer
    {
        Task<bool> LoadTemplateAsync(byte[] buffer, DocumentFormat? documentFormat = null);
        Task<bool> LoadTemplateAsync(byte[] buffer, DocumentFormat documentFormat, CancellationToken cancellationToken);
        byte[] SaveTemplate(DocumentFormat? format = null);
        Task<byte[]> SaveTemplateAsync(DocumentFormat? documentFormat = null);
        Task<byte[]> SaveTemplateAsync(DocumentFormat documentFormat, CancellationToken cancellationToken);
        Task SaveTemplateAsync(Stream stream, DocumentFormat? format = null);
        Task SaveTemplateAsync(string fileName, DocumentFormat? format = null);
    }
}

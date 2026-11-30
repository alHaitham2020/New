using DevExpress.XtraRichEdit;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Documents.Servers
{
    public class RichDocumentServer : RichEditDocumentServer, IRichDocumentServer
    {
        #region Constants

        /// <summary>Format used when the caller does not specify one.</summary>
        private static readonly DocumentFormat DefaultFormat = DocumentFormat.Rtf;

        #endregion

        public RichDocumentServer()
        {

        }

        #region Load Template
        public Task<bool> LoadTemplateAsync(byte[] buffer, DocumentFormat documentFormat, CancellationToken cancellationToken)
        {
            return this.LoadDocumentTemplateAsync(buffer, documentFormat, cancellationToken);
        }

        public Task<bool> LoadTemplateAsync(byte[] buffer, DocumentFormat? documentFormat = null)
        {
            return this.LoadDocumentTemplateAsync(buffer, ResolveFormat(documentFormat));
        }

        public Task<bool> LoadTemplateAsync(byte[] buffer, CancellationToken cancellationToken)
        {
            return this.LoadDocumentTemplateAsync(buffer, DefaultFormat, cancellationToken);
        }

        public Task<bool> LoadTemplateAsync(Stream stream, DocumentFormat? documentFormat = null)
        {
            return this.LoadDocumentTemplateAsync(stream, ResolveFormat(documentFormat));
        }

        public Task<bool> LoadTemplateAsync(string fieldPath, DocumentFormat? documentFormat = null)
        {
            return this.LoadDocumentTemplateAsync(fieldPath, ResolveFormat(documentFormat));
        }

        #endregion

        #region Save Template

        public Task<byte[]> SaveTemplateAsync(DocumentFormat documentFormat, CancellationToken cancellationToken)
        {
            return this.SaveDocumentAsync(documentFormat, cancellationToken);
        }

        public Task<byte[]> SaveTemplateAsync(DocumentFormat? documentFormat = null)
        {
            return this.SaveDocumentAsync(ResolveFormat(documentFormat));
        }

        public byte[] SaveTemplate(DocumentFormat? format = null)
        {
            return SaveDocument(ResolveFormat(format));
        }

        public async Task SaveTemplateAsync(string fileName, DocumentFormat? format = null)
        {
            await this.SaveDocumentAsync(fileName, ResolveFormat(format));
        }

        public async Task SaveTemplateAsync(Stream stream, DocumentFormat? format = null)
        {
            await this.SaveDocumentAsync(stream, ResolveFormat(format));
        }
        #endregion

        #region Helpers

        private static DocumentFormat ResolveFormat(DocumentFormat? format) => format ?? DefaultFormat;

        #endregion
    }
}

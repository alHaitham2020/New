using DevExpress.XtraRichEdit.API.Native;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentRenderingService
    {
        void Render(Document doc);

        Task RenderAsync(Document doc);
    }
}

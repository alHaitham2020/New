using DevExpress.XtraRichEdit.API.Native;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditShapesManagerService
    {
        Shape InsertShape(DocumentPosition position, ShapeGeometryPreset preset);
    }
}

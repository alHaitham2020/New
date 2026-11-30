using DevExpress.XtraRichEdit.API.Native;

namespace ISoft.RichReports.Abstractions.Editor
{
    public interface IRichReportDesignerInnerEditor
    {
        bool HasChanged { get; }

        bool FieldHighlightingEnabled { get; }

        Document Document { get; }

        bool LoadDocumentOrCreateNew(byte[] content);

        byte[] GetDocumentThumbnail();

        byte[] Save();

        void UpdateChangeState(bool change);
    }
}

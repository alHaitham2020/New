using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Services.Abstractions;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditNumPagesField : NumPagesField, IRichEditField
    {
        private string displayName;

        public string DisplayName => displayName;

        public string DefaultDisplayName => FieldType;

        public new static RichEditNumPagesField Create()
        {
            return new RichEditNumPagesField();
        }

        protected override FieldMailMergeType MailMergeType()
        {
            return FieldMailMergeType.MailMerge;
        }

        protected override string GetDefaultMailMergeFieldText()
        {
            return this.CalculateDisplayName();
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection switches)
        {
            base.Initialize(pieceTable, switches);

            IRichEditFieldsManagerService service = pieceTable.DocumentModel.GetService<IRichEditFieldsManagerService>();
            displayName = service?.GetFieldDisplayName(RichEditFieldType.NumPagesField);
        }
    }
}

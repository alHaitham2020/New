using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Services.Abstractions;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditPrintDateField : PrintDateField, IRichEditField
    {
        private string _displayName;

        public string DisplayName => _displayName;

        public string DefaultDisplayName => FieldType;

        public new static RichEditPrintDateField Create()
        {
            return new RichEditPrintDateField();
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
            _displayName = service?.GetFieldDisplayName(RichEditFieldType.PrintDateField);
        }
    }
}

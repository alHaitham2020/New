using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Services.Abstractions;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditDocVariableField : DocVariableField, IRichEditField
    {
        private string _displayName;
        private string _variableName;

        public string DisplayName => _displayName;

        public string DefaultDisplayName => _variableName;

        public new static CalculatedFieldBase Create()
        {
            return new RichEditDocVariableField();
        }

        protected override FieldMailMergeType MailMergeType()
        {
            return FieldMailMergeType.MailMerge;
        }

        protected override string GetDefaultMailMergeFieldText()
        {
            string fieldDisplayName = this.CalculateDisplayName();

            if (string.IsNullOrWhiteSpace(fieldDisplayName))
            {
                return GetDefaultInvalidValueText();
            }

            return fieldDisplayName;
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection instructions)
        {
            base.Initialize(pieceTable, instructions);
            _variableName = instructions.GetArgumentAsString(0);

            IRichEditDocumentVariablePropertiesManagerService service = pieceTable.DocumentModel.GetService<IRichEditDocumentVariablePropertiesManagerService>();
            _displayName = service?.GetDisplayName(_variableName);
        }
    }
}

using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Fields.Instructions;
using ISoft.RichEdit.Services.Abstractions;
using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditMergeField : MergefieldField, IRichEditField
    {
        private const string NullValueBarcodeText = "[Null]";

        private const string InvalidValueText = "[Undefined Field]";

        private static readonly Dictionary<string, bool> switchesWithArgument 
            = CreateSwitchesWithArgument(
                RichFieldSwitchKeys.MailMergeField.Before,
                RichFieldSwitchKeys.MailMergeField.After,
                RichFieldSwitchKeys.MailMergeField.Barcode,
                RichFieldSwitchKeys.ImageBasedField.ImageWidth,
                RichFieldSwitchKeys.ImageBasedField.ImageHeight);

        protected override Dictionary<string, bool> SwitchesWithArguments => switchesWithArgument;

        public string DisplayName => _displayName;

        public string DefaultDisplayName => DataFieldName;

        private string _displayName;

        private RichEditFieldBarcodeImageInfo _imageInfo;

        public new static CalculatedFieldBase Create()
        {
            return new RichEditMergeField();
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection instructions)
        {
            base.Initialize(pieceTable, instructions);

            _imageInfo = instructions.GetFieldBarcodeImageInfo();

            IRichEditDataFieldsManagerService service = pieceTable.DocumentModel.GetService<IRichEditDataFieldsManagerService>();
            _displayName = service?.GetFieldDisplayName(DataFieldName);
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

        protected override string GetDefaultInvalidValueText() => InvalidValueText;

        protected override CalculatedFieldValue GetNullValue()
        {
            var value = _imageInfo.IsBarcodeEnabled ? NullValueBarcodeText : string.Empty; // when barcode null then ist improtant to return empty string
            return new CalculatedFieldValue(value);
        }

        public override CalculatedFieldValue GetCalculatedValueCore(PieceTable sourcePieceTable, MailMergeDataMode mailMergeDataMode, Field documentField)
        {
            var calculatedValue = base.GetCalculatedValueCore(sourcePieceTable, mailMergeDataMode, documentField);

            if (_imageInfo.IsBarcodeEnabled)
            {
                // apply formating before barcode generation, because barcode generation is based on the text value
                ApplyFieldFormatting(calculatedValue, sourcePieceTable.DocumentModel.MailMergeOptions.CustomSeparators);

                return RichEditFieldBarcodeManager.InsertBarcodeImage(
                    sourcePieceTable,
                    calculatedValue.Text,
                    _imageInfo);
            }

            return calculatedValue;
        }
    }
}

using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Fields.Instructions;
using ISoft.RichEdit.Services.Abstractions;
using System;
using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichExpressionEditorCalculatedField : RichEditFieldBase
    {
        public static readonly string FieldType = "EXPEDITORFIELD";

        private const string NullValueBarcodeText = "[Null]";

        private const string InvalidValueText = "[Undefined Field]";

        protected override string FieldTypeName => FieldType;

        private static readonly Dictionary<string, bool> switchesWithArgument
                   = CreateSwitchesWithArgument(
                       RichFieldSwitchKeys.MailMergeField.Barcode,
                       RichFieldSwitchKeys.ImageBasedField.ImageWidth,
                       RichFieldSwitchKeys.ImageBasedField.ImageHeight);

        protected override Dictionary<string, bool> SwitchesWithArguments => switchesWithArgument;

        public string FieldName => _fieldName;

        public override string DisplayName => _displayName;

        public override string DefaultDisplayName => _fieldName;

        private string _fieldName;
        private string _displayName;

        private RichEditFieldBarcodeImageInfo _imageInfo;

        public static CalculatedFieldBase Create()
        {
            return new RichExpressionEditorCalculatedField();
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection instructions)
        {
            base.Initialize(pieceTable, instructions);
            _fieldName = instructions.GetArgumentAsString(0) ?? null;
            _imageInfo = instructions.GetFieldBarcodeImageInfo();

            IRichEditCalculatedFieldPropertiesManagerService service = pieceTable.DocumentModel.GetService<IRichEditCalculatedFieldPropertiesManagerService>();
            _displayName = service?.GetFieldDisplayName(_fieldName);
        }

        protected sealed override FieldMailMergeType MailMergeType()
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

        protected override string GetDefaultInvalidValueText() => InvalidValueText;

        public override CalculatedFieldValue GetCalculatedValueCore(PieceTable sourcePieceTable, MailMergeDataMode mailMergeDataMode, Field documentField)
        {
            var calculatedValue = GetValue(sourcePieceTable, mailMergeDataMode, documentField);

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

        private CalculatedFieldValue GetValue(PieceTable sourcePieceTable, MailMergeDataMode mailMergeDataMode, Field documentField)
        {
            IFieldDataService service = sourcePieceTable.DocumentModel.GetService<IFieldDataService>();
            object fieldValue = service.GetFieldValue(sourcePieceTable.DocumentModel.MailMergeProperties, _fieldName, false, mailMergeDataMode, sourcePieceTable, documentField);
            if (fieldValue == null || fieldValue == DBNull.Value)
            {
                return GetNullValue();
            }

            return new CalculatedFieldValue(fieldValue);
        }

        protected virtual CalculatedFieldValue GetNullValue()
        {
            var value = _imageInfo.IsBarcodeEnabled ? NullValueBarcodeText : string.Empty; // when barcode null then ist improtant to return empty string
            return new CalculatedFieldValue(value);
        }
    }
}

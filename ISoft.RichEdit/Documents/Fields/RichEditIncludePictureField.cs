using DevExpress.Office.Utils;
using DevExpress.Office.Utils.Internal;
using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Fields.Instructions;
using System.Collections.Generic;
using System.IO;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditIncludePictureField : IncludepictureField, IRichEditField
    {
        private static readonly Dictionary<string, bool> switchesWithArgument
                   = CreateSwitchesWithArgument(
                       RichFieldSwitchKeys.IncludePictureField.GraphicsFilter,
                       RichFieldSwitchKeys.ImageBasedField.ImageWidth,
                       RichFieldSwitchKeys.ImageBasedField.ImageHeight);

        protected override Dictionary<string, bool> SwitchesWithArguments => switchesWithArgument;

        public string DisplayName => DocumentName;

        public string DefaultDisplayName => FieldType;

        private RichEditFieldImageInfo _imageInfo;

        public new static CalculatedFieldBase Create()
        {
            return new RichEditIncludePictureField();
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection instructions)
        {
            base.Initialize(pieceTable, instructions);
            _imageInfo = instructions.GetFieldImageInfo();
        }

        protected override FieldMailMergeType MailMergeType()
        {
            return FieldMailMergeType.MailMerge;
        }

        protected override string GetDefaultMailMergeFieldText()
        {
            if (!string.IsNullOrEmpty(DocumentName) && DocumentName.Trim().StartsWith("["))
                return DocumentName;

            string fieldDisplayName = this.CalculateDisplayName();

            if (string.IsNullOrWhiteSpace(fieldDisplayName))
            {
                return GetDefaultInvalidValueText();
            }

            return fieldDisplayName;
        }

        public override CalculatedFieldValue GetCalculatedValueCore(PieceTable sourcePieceTable, MailMergeDataMode mailMergeDataMode, Field documentField)
        {
            List<string> list = [DocumentName];
            string currentFileName = sourcePieceTable.DocumentModel.DocumentSaveOptions.CurrentFileName;
            try
            {
                if (!string.IsNullOrEmpty(currentFileName))
                {
                    list.Add(Path.Combine(Path.GetDirectoryName(currentFileName), DocumentName));
                }
            }
            catch
            {

            }

            UriBasedOfficeImage uriBasedOfficeImage = new([.. list], _imageInfo.Width, _imageInfo.Height, sourcePieceTable.DocumentModel, asyncImageLoading: true);
            InternalUriBasedOfficeImageHelper.SetSuppressStorePlaceholder(uriBasedOfficeImage, value: true);
            DocumentModel fieldResultModel = sourcePieceTable.DocumentModel.GetFieldResultModel();
            InsertInlinePictureInTargetModel(uriBasedOfficeImage, fieldResultModel, SuppressStoreGraphicsDataWithDocument && !sourcePieceTable.DocumentModel.ModelForMailMergeRecord);
            return new CalculatedFieldValue(fieldResultModel);
        }
    }
}

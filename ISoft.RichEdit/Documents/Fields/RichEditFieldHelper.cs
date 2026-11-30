using DevExpress.XtraRichEdit.Fields;
using ISoft.Office.Barcode;
using ISoft.RichEdit.Fields.Instructions;
using ISoft.Utils.Helpers;
using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Fields
{
    public static class RichEditFieldHelper
    {
        private const int DefaultImageWidth = 100;

        private const int DefaultImageHeight = 100;

        private static readonly HashSet<string> supportedBarcodeFields =
        [
            MergefieldField.FieldType,
            RichExpressionEditorCalculatedField.FieldType
        ];

        private static readonly HashSet<string> supportedImageDimensionsFields =
        [
            MergefieldField.FieldType,
            RichExpressionEditorCalculatedField.FieldType,
            IncludepictureField.FieldType
        ];

        public static bool IsSupportBarcode(string fieldType)
        {
            return supportedBarcodeFields.Contains(fieldType);
        }

        public static bool IsSupportImageDimensions(string fieldType)
        {
            return supportedImageDimensionsFields.Contains(fieldType);
        }

        internal static RichEditFieldImageInfo GetFieldImageInfo(this InstructionCollection instructions)
        {
            var width = instructions.GetNullableInt(RichFieldSwitchKeys.ImageBasedField.ImageWidth) ?? DefaultImageWidth;
            var hight = instructions.GetNullableInt(RichFieldSwitchKeys.ImageBasedField.ImageHeight) ?? DefaultImageHeight;
            return new RichEditFieldImageInfo(width, hight);
        }

        internal static RichEditFieldBarcodeImageInfo GetFieldBarcodeImageInfo(this InstructionCollection instructions)
        {
            var width = instructions.GetNullableInt(RichFieldSwitchKeys.ImageBasedField.ImageWidth) ?? DefaultImageWidth;
            var hight = instructions.GetNullableInt(RichFieldSwitchKeys.ImageBasedField.ImageHeight) ?? DefaultImageHeight;
            var barcodeType = instructions.GetString(RichFieldSwitchKeys.MailMergeField.Barcode).TryConvert(BarcodeType.None);

            return new RichEditFieldBarcodeImageInfo(width, hight, barcodeType);
        }

        internal static string CalculateDisplayName(this IRichEditField field)
        {
            if (!string.IsNullOrWhiteSpace(field.DisplayName))
            {
                return field.DisplayName.Trim();
            }

            return string.IsNullOrWhiteSpace(field.DefaultDisplayName)
                ? string.Empty
                : field.DefaultDisplayName.Trim();
        }

        internal static string CalculateDisplayNameFormated(this IRichEditField _, string displayName, string parameter)
        {
            return string.Format("[{0}]", CalculateDisplayName(displayName, parameter));
            //return $"[ {CalculateDisplayName(displayName, parameter)} ]";
        }

        private static string CalculateDisplayName(string displayName, string parameter)
        {
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                return displayName.Trim();
            }

            return string.IsNullOrWhiteSpace(parameter)
                ? string.Empty
                : parameter.Trim();
        }
    }
}

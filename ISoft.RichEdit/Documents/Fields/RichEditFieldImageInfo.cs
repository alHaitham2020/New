using ISoft.Office.Barcode;

namespace ISoft.RichEdit.Documents.Fields
{
    internal class RichEditFieldImageInfo
    {
        public RichEditFieldImageInfo(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public int Width { get; }

        public int Height { get; }
    }

    internal class RichEditFieldBarcodeImageInfo : RichEditFieldImageInfo
    {
        public RichEditFieldBarcodeImageInfo(int width, int height, BarcodeType barcodeType) : base(width, height)
        {
            BarcodeType = barcodeType;
        }

        public BarcodeType BarcodeType { get; }

        public bool IsBarcodeEnabled => BarcodeType != BarcodeType.None;
    }
}

using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Commands;
using DevExpress.XtraRichEdit.Model;
using ISoft.Office.Barcode;
using ISoft.RichEdit.Documents.Fields;
using ISoft.RichEdit.Fields.Instructions;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public class ChangeFieldBarcodeTypeCommand : ChangeFieldSwitchValueCommand<BarcodeType>
    {
        public ChangeFieldBarcodeTypeCommand(IRichEditControl control) : base(control) { }

        public ChangeFieldBarcodeTypeCommand(IRichEditControl control, Field field) : base(control, field) { }

        public override RichEditCommandId Id => XpfRichEditCommandId.ChangeFieldBarcodeType;

        protected override string SwitchKey => RichFieldSwitchKeys.MailMergeField.Barcode;

        protected override BarcodeType DefaultValue =>  BarcodeType.None;

        protected override bool CanChangeFieldCode(Field field)
        {
            if (field == null) return false;

            // is not inner field (field.Parent == null or use (field.GetFieldLocation() == FieldLocation.OrdinaryText))
            return field.Parent == null && // not nested field 
                   RichEditFieldHelper.IsSupportBarcode(field.CachedFieldType);
        }

        protected override void ChangeValueCore(IValueBasedCommandUIState<BarcodeType> state)
        {
            UpdateSwitchValue(Field, state);
        }
    }
}

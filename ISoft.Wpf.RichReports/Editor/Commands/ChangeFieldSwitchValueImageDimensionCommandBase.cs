using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Documents.Fields;
using ISoft.Utils.Helpers;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public abstract class ChangeFieldSwitchValueImageDimensionCommandBase<T> : ChangeFieldSwitchValueCommand<T>
    {
        protected ChangeFieldSwitchValueImageDimensionCommandBase(IRichEditControl control) : base(control) { }

        protected ChangeFieldSwitchValueImageDimensionCommandBase(IRichEditControl control, Field field) : base(control, field) { }

        protected override bool CanChangeFieldCode(Field field)
        {
            if (field == null) return false;

            // is not inner field (field.Parent == null or use (field.GetFieldLocation() == FieldLocation.OrdinaryText))
            return field.Parent == null &&
                   RichEditFieldHelper.IsSupportImageDimensions(field.CachedFieldType);
        }

        protected override void ChangeValueCore(IValueBasedCommandUIState<T> state)
        {
            if (Field.CachedFieldType == IncludepictureField.FieldType && Helper.HasInnerCodeFields(Field))
            {
                UpdateNestedSwtichValue(Field, SwitchKey, state.Value.ConvertValueToString());
            }
            else
            {
                if (RichEditFieldHelper.IsSupportImageDimensions(Field.CachedFieldType))
                {
                    UpdateSwitchValue(Field, state);
                }
            }
        }
    }
}

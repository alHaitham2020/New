using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Commands;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public class RichShowCalculatedFieldsEditorFormCommand : RichEditMenuItemSimpleCommandBase
    {
        public RichShowCalculatedFieldsEditorFormCommand(IRichEditControl control) : base(control)
        {

        }

        public override RichEditCommandId Id => XpfRichEditCommandId.RichShowCalculatedFieldsEditorForm;

        protected override void ExecuteCore()
        {
            Control.ShowCalculatedFieldsForm();
        }

        protected override void UpdateUIStateCore(ICommandUIState state)
        {
            CheckExecutedAtUIThread();
            ApplyCommandRestrictionOnEditableControl(state, DocumentModel.DocumentCapabilities.Fields);
            if (state.Enabled)
            {
                state.Enabled = Control.Designer.Report?.CalculatedFieldStorage != null;
            }
        }
    }
}

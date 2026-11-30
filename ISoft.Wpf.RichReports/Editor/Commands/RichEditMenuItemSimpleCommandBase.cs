using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Commands;
using DevExpress.XtraRichEdit.Localization;
using ISoft.RichReports.Abstractions.Editor;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public abstract class RichEditMenuItemSimpleCommandBase : RichEditMenuItemSimpleCommand
    {
        public RichEditMenuItemSimpleCommandBase(IRichEditControl control) : base(control)
        {

        }

        public override XtraRichEditStringId MenuCaptionStringId => XtraRichEditStringId.MenuCmd_None;

        public override XtraRichEditStringId DescriptionStringId => XtraRichEditStringId.MenuCmd_None;

        protected new IRichReportDesignerEditor Control => base.Control as IRichReportDesignerEditor;

        protected override void UpdateUIStateCore(ICommandUIState state)
        {
            CheckExecutedAtUIThread();
            ApplyCommandsRestriction(state, Options.DocumentCapabilities.Fields);
            //state.Enabled = state.Enabled && HyperlinkSource != null;
        }
    }
}

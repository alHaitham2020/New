using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Commands;
using ISoft.RichReports.Abstractions.Editor;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public class RichPrintPreviewCommand : PrintPreviewCommand
    {
        public RichPrintPreviewCommand(IRichEditControl control) : base(control)
        {

        }

        public new IRichReportDesignerEditor Control => base.Control as IRichReportDesignerEditor;

        protected override void ExecuteCore()
        {
            CheckExecutedAtUIThread();
            Control.Designer.ShowPreviewAsync();
        }

        protected override void UpdateUIStateCore(ICommandUIState state)
        {
            CheckExecutedAtUIThread();
            ApplyCommandsRestriction(state, Options.Behavior.Printing, Control.IsPrintingAvailable && Control.IsPrintPreviewAvailable && Control.Designer.CanShowPreview());
        }
    }
}

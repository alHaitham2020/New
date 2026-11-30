using DevExpress.Utils.Commands;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Commands;
using ISoft.RichReports.Abstractions.Editor;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public class RichSaveDocumentCommand : SaveDocumentCommand
    {
        public new IRichReportDesignerEditor Control => base.Control as IRichReportDesignerEditor;

        public RichSaveDocumentCommand(IRichEditControl control) : base(control)
        {

        }

        protected override void ExecuteCore()
        {
            CheckExecutedAtUIThread();
            Control.Designer.SaveAsync();
        }

        protected override void UpdateUIStateCore(ICommandUIState state)
        {
            CheckExecutedAtUIThread();
            ApplyCommandsRestriction(state, Options.Behavior.Save, DocumentServer.Modified && Control.Designer.CanSave());
        }
    }
}

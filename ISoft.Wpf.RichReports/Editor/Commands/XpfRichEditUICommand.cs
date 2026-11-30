using DevExpress.Xpf.RichEdit;
using DevExpress.XtraRichEdit.Commands;
using ISoft.Wpf.RichReports.Controls;

namespace ISoft.Wpf.RichReports.Editor.Commands
{
    public class XpfRichEditUICommand : RichEditUICommand
    {
        protected new RichReportDesignerEditorControl Control => base.Control as RichReportDesignerEditorControl;

        public XpfRichEditUICommand()
        {
        }

        protected internal XpfRichEditUICommand(RichEditCommandId id) : base(id)
        {

        }

        protected internal XpfRichEditUICommand(RichReportDesignerEditorControl richEditControl, RichEditCommandId id) : base(richEditControl, id)
        {

        }

        protected internal XpfRichEditUICommand(RichEditCommandId id, object parameter) : base(id, parameter)
        {

        }

        protected internal XpfRichEditUICommand(RichReportDesignerEditorControl richEditControl, RichEditCommandId id, object parameter) : base(richEditControl, id, parameter)
        {

        }

        protected new internal void RaiseCanExecuteChanged()
        {
            base.RaiseCanExecuteChanged();
        }
    }
}

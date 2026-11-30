using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Controls;

namespace ISoft.Wpf.RichReports.Controllers
{
    internal sealed class RichDesignerController
    {
        public RichDesignerFieldController Fields { get; }

        public RichDesignerTemplatesController TemplateController { get; }

        public RichDesignerEditorController Editor { get; }

        public RichDesignerController(RichReportDesignerControl control)
        {
            ArgumentGuardHelper.ArgumentNotNull(control,nameof(control));

            Fields = new RichDesignerFieldController(control);
            TemplateController = new RichDesignerTemplatesController(control);
            Editor = new RichDesignerEditorController(control);
        }
    }
}

using DevExpress.Mvvm.UI;
using ISoft.Wpf.RichReports.Controls;

namespace ISoft.Wpf.RichReports.Services.UI
{
    public class RichReportDesignerControlService : ServiceBaseGeneric<RichReportDesignerControl>, IRichReportDesignerControlService
    {
        #region IRichReportDesignerControlService
        bool IRichReportDesignerControlService.NeedsSave() => AssociatedObject.CanSave();

        #endregion
    }
}

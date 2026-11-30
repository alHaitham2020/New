using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Designer;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.Wpf.RichReports.Controls.Backstage;
using ISoft.Wpf.RichReports.Models;
using System;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace ISoft.Wpf.RichReports.Controls
{
    /// <summary>
    /// WPF surface for a document-oriented report designer.
    /// It is intentionally independent from IRichReportDesignerControl, whose
    /// legacy contract still requires IXpfRichReport.
    /// </summary>
    public interface IRichReportDocumentDesignerControl : IRichReportDocumentDesigner
    {
        XpfRichReportDesignerDocumentSession DocumentSession { get; }

        IRichReportTemplate ActiveReportTemplate { get; }

        bool IsLoading { get; }

        bool IsReady { get; }

        IRichReportDesignerInnerEditor InnerEditor { get; }

        string DefaultNewTemplateName { get; set; }

        internal IBackstageManager<RichReportDesignerBackstageTab> BackstageManager { get; }

        internal void RaiseActiveTemplateChanged(IRichReportTemplate template);

        internal void RaiseTemplateSaved(IRichReportTemplate template, bool isNew);

        internal void HandleException(Exception exception);

        Task OpenAsync(IRichReportTemplate template);

        Task CloseAsync();

        Task SaveAsync();

        Task SaveAsAsync(string name);

        Task ShowPrintPreviewAsync();

        void RefreshDisplayFields();

        Task ExecuteWithDispatcherAsync(Action action, DispatcherPriority priority);
    }
}

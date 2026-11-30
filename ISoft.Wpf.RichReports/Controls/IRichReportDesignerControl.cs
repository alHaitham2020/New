using ISoft.Mvvm.Native;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Designer;
using ISoft.Wpf.RichReports.Controls.Backstage;
using ISoft.Wpf.RichReports.Models;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace ISoft.Wpf.RichReports.Controls
{
    public interface IRichReportDesignerControl : IRichReportDesigner
    {
        internal IBackstageManager<RichReportDesignerBackstageTab> BackstageManager { get; }

        new IXpfRichReport Report { get; }

        /// <summary>Shared model used by the document-based designer path.</summary>
        IXpfRichReportModel Model { get; }

        /// <summary>Active document owned by the current designer session.</summary>
        ISoft.RichReports.Models.Reports.IRichReportDocument Document { get; }

        XpfRichReportDesignerDocumentSession DocumentSession { get; }

        bool AutoUpdateWindowTitle { get; }

        string DefaultNewTemplateName { get; internal set; }

        RichReportDesignerCommands ActualCommands { get; }

        bool IsRightToLeft { get; }

        internal void RefreshDisplayFields();

        void ExecuteWithDispatcher(Action action, DispatcherPriority priority);

        Task ExecuteWithDispatcherAsync(Action action, DispatcherPriority priority);

        internal void RaiseActiveTemplateChanged(IRichReportTemplate template);

        internal void RaiseTemplateSaved(IRichReportTemplate template, bool isNew);

        Window GetWindow();
    }
}

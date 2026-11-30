using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.ViewModel.Common;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Models;
using ISoft.Wpf.RichReports.Services.UI;
using System;

namespace ISoft.Wpf.RichReports.ViewModels
{
    public class RichReportDesignerDocumentViewModel : DocumentViewModelBase
    {
        #region Propties
        public virtual IXpfRichReport Report { get; protected set; }

        /// <summary>Session owned by this designer window. Null for the legacy report path.</summary>
        public virtual XpfRichReportDesignerDocumentSession DocumentSession { get; protected set; }

        public IXpfRichReportModel Model => DocumentSession?.Model;

        private IRichReportDesignerControlService DesignerService => this.GetLocalRequiredService<IRichReportDesignerControlService>();

        #endregion

        public RichReportDesignerDocumentViewModel(IXpfRichReport report)
        {
            Report = report ?? throw new ArgumentNullException(nameof(report));
        }

        public RichReportDesignerDocumentViewModel(XpfRichReportDesignerDocumentSession documentSession)
        {
            DocumentSession = documentSession ?? throw new ArgumentNullException(nameof(documentSession));
        }

        #region Ovverieds

        protected override bool TryClosing()
        {
            return base.TryClosing() && CanCloseTemplate();
        }

        protected override async void OnBeforeDocumentClosed()
        {
            base.OnBeforeDocumentClosed();

            try
            {
                await this.TrySerializeViewAsync(ViewSerializationService);
            }
            catch(Exception ex)
            {
                RunTimeLogger.CurrentLogger.LogException(ex);
            }
            finally
            {
                // The window owns the session; the session owns its active document.
                DocumentSession?.Dispose();
            }
        }

        #endregion

        protected bool CanCloseTemplate() =>
           !DesignerService.NeedsSave() || MessageBoxService.ShowEntityCancelConfirmation();
    }
}

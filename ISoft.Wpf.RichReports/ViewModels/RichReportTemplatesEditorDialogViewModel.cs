using DevExpress.Mvvm.DataAnnotations;
using DevExpress.XtraPrinting;
using ISoft.Mvvm.ViewModel.Common;
using ISoft.RichReports.Helpers;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Models;
using ISoft.Wpf.RichReports.Services.Reports;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.ViewModels
{
    /// <summary>
    /// ViewModel for template selection dialog
    /// </summary>
    public class RichReportTemplatesEditorDialogViewModel : DocumentViewModelBase
    {
        // Legacy facade retained for existing callers. New dialog instances use Model only.
        public virtual IXpfRichReport Report { get; set; }

        public virtual IXpfRichReportModel Model { get; set; }

        public virtual Guid? SelectedTemplateItemKey { get; set; }

        /// <summary>Unified source for the document-first and legacy dialog paths.</summary>
        public IXpfRichReportTemplateItemsSource TemplatesSource
            => Model != null ? Model.StoreTemplatesSource : Report?.StoreTemplatesSource;

        public RichReportTemplatesEditorDialogViewModel(IXpfRichReport report)
        {
            Report = report ?? throw new ArgumentNullException(nameof(report));
        }

        public RichReportTemplatesEditorDialogViewModel(IXpfRichReportModel model)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
            Model.Initialize();
        }

        #region Commands
        public async Task New()
        {
            try
            {
                Close();
                if (Model != null)
                    await new XpfRichReportDocumentDesignerService(Model).NewTemplateAsync();
                else
                    await Report.NewTemplateAsync();
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanNew()
        {
            return Model != null
                ? Model.PermissionInfo != null && Model.PermissionInfo.AllowCreateNewTemplate
                : Report != null && Report.ReturnValueOrDefault(x => x.PermissionInfo.AllowCreateNewTemplate, false);
        }

        public async Task Clone()
        {
            try
            {
                Close();
                if (Model != null)
                    await new XpfRichReportDocumentDesignerService(Model).CloneTemplateAsync(SelectedTemplateItemKey);
                else
                    await Report.CloneTemplateAsync(SelectedTemplateItemKey);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanClone()
        {
            return CanExecuteTemplateItemCommand() && (Model != null
                ? Model.PermissionInfo != null && Model.PermissionInfo.AllowCreateNewTemplate
                : Report != null && Report.ReturnValueOrDefault(x => x.PermissionInfo.AllowCreateNewTemplate, false));
        }

        [Command(CanExecuteMethodName = nameof(CanExecuteTemplateItemCommand))]
        public async Task Edit()
        {
            try
            {
                Close();
                if (Model != null)
                    await new XpfRichReportDocumentDesignerService(Model).EditTemplateAsync(SelectedTemplateItemKey);
                else
                    await Report.EditTemplateAsync(SelectedTemplateItemKey);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        [Command(CanExecuteMethodName = nameof(CanExecuteTemplateItemCommand))]
        public async Task Print()
        {
            try
            {
                if (Model != null)
                    await ExecuteDocumentPrintAsync((manager, template) => manager.ShowPrintDialogAsync(template));
                else
                    await Report.ShowPrintDialogAsync(SelectedTemplateItemKey);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        [Command(CanExecuteMethodName = nameof(CanExecuteTemplateItemCommand))]
        public async Task PrintDirect()
        {
            try
            {
                if (Model != null)
                    await ExecuteDocumentPrintAsync((manager, template) => manager.PrintDirectAsync(template));
                else
                    await Report.PrintDirectAsync(SelectedTemplateItemKey);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        [Command(CanExecuteMethodName = nameof(CanExecuteTemplateItemCommand))]
        public async Task ShowPreview()
        {
            try
            {
                if (Model != null)
                    await ExecuteDocumentPrintAsync((manager, template) => manager.ShowPrintPreviewAsync(template));
                else
                    await Report.ShowPrintPreviewAsync(SelectedTemplateItemKey);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public async Task Export(ExportFormat format)
        {
            try
            {
                if (Model != null)
                    await ExecuteDocumentPrintAsync((manager, template) => manager.ExportAsync(template, format));
                else
                    await Report.ExportAsync(SelectedTemplateItemKey, format);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanExport(ExportFormat format)
        {
            return CanExecuteTemplateItemCommand();
        }

        public void Refresh()
        {
            try
            {
                if (Model != null)
                    Model.StoreTemplatesSource?.Refresh();
                else
                    Report?.StoreTemplatesSource?.Refresh();
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanRefresh()
        {
            return Model != null || Report != null;
        }

        public bool CanExecuteTemplateItemCommand()
        {
            return !SelectedTemplateItemKey.IsNullOrEmpty() && (Model != null || Report != null);
        }

        private async Task ExecuteDocumentPrintAsync(Func<IRichReportPrintingService, IRichReportTemplate, Task> operation)
        {
            if (Model == null) throw new InvalidOperationException("The document model is not available.");
            var template = await Model.TemplateStorage.LoadAsync(SelectedTemplateItemKey).ConfigureAwait(true);
            if (template == null) throw new InvalidOperationException("The selected template could not be found.");

            IRichReportDocument document = null;
            try
            {
                document = await Model.CreateDocumentAsync(template).ConfigureAwait(true);
                var printingService = document.GetRequiredService<IRichReportPrintingService>();
                await operation(printingService, template).ConfigureAwait(true);
            }
            finally
            {
                (document as IDisposable)?.Dispose();
            }
        }

        #endregion
    }
}

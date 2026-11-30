using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.Helpers;
using ISoft.Printing.Core.Helpers;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Helpers;
using ISoft.RichReports.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Validation;
using ISoft.Utils.Data;
using ISoft.Utils.Data.AsyncData;
using ISoft.Utils.Enumrations;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Controls;
using ISoft.Wpf.RichReports.Controls.Backstage;
using ISoft.Wpf.RichReports.Models;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Controllers
{
    internal class RichDesignerTemplatesController : IRichReportTemplateImportOwner
    {
        private readonly OperationLocker _loadTemplateLocker = new();
        private readonly IRichReportDesignerControl _designer;

        public RichDesignerTemplatesController(IRichReportDesignerControl designer)
        {
            _designer = designer ?? throw new ArgumentNullException(nameof(designer));
        }

        #region Properties

        private IRichReportDesignerInnerEditor Editor => _designer.InnerEditor;

        private IXpfRichReport Report => _designer.Report;

        /// <summary>Gets the current active template.</summary>
        public IRichReportTemplate ActiveTemplate => _designer.ActiveReportTemplate;

        /// <summary>Gets whether a template is currently loaded.</summary>
        public bool HasTemplate => ActiveTemplate != null;

        IRichReport IRichReportTemplateImportOwner.Report => Report;

        #endregion

        #region Commands

        internal Task NewAsync() => RunSafeAsync(() =>
            CreateAndOpenAsync(Report.TemplateStorage.CreateNewAsync));

        internal bool CanNew()
            => CheckReport(x => x.PermissionInfo.AllowCreateNewTemplate);

        internal Task OpenAsync(IRichReportTemplatePreviewItem item) => RunSafeAsync(() =>
            CreateAndOpenAsync(() => Report.GetRequiredService<IRichReportTemplateLoadService>().LoadAsync(item.Id)));

        internal bool CanOpen(IRichReportTemplatePreviewItem item)
            => item != null && CheckReport(x => x.PermissionInfo.AllowModefiyTemplate);

        internal Task OpenDefaultAsync(IRichReportTemplatePreviewItem item) => RunSafeAsync(() =>
            CreateAndOpenAsync(() => Report.TemplateStorage.CreateNewAsync(item.Content)));

        internal bool CanOpenDefault(IRichReportTemplatePreviewItem item)
            => item != null && CheckReport(x => x.PermissionInfo.AllowCreateNewTemplate);

        internal Task SaveAsync() => RunSafeAsync(SaveCoreAsync);

        internal bool CanSave()
            => CheckReport(x => x.PermissionInfo.AllowModefiyTemplate && HasChanges());

        internal Task SaveAsAsync(string name)
        {
            return RunSafeAsync(() =>
            {
                return MainSplashScreenManagerHelper.SaveWithWaitIndicatorAsync(async () =>
                {
                    if (await Report.TemplateStorage.IsDuplicateAsync(name))
                    {
                        NotificationManagerHelper.ShowError(RichReportConstants.TemplateNameDuplicated);
                        return;
                    }

                    var saved = await SaveTemplateCoreAsync(t => Report.TemplateStorage.SaveAsAsync(t, name));
                    if (saved)
                    {
                        _designer.BackstageManager.ShowHideBackstageView(false);
                    }
                });
            });
        }

        internal bool CanSaveAs(string name)
            => HasTemplate
               && !string.IsNullOrWhiteSpace(name)
               && CheckReport(x => x.PermissionInfo.AllowCreateNewTemplate);

        internal async Task Export()
        {
            RunSafe(async () =>
            {
                var oldChanged = Editor.HasChanged;
                try
                {
                    var template = GenerateEffectedTemplate();
                    var isExported = await Report.GetService<IRichReportTemplateExportingService>().ShowExportDialogAsync(template);
                    if (isExported)
                    {
                        NotificationManagerHelper.ShowSuccess(RichReportConstants.TemplateSucessfulyExported);
                    }
                }
                finally
                {
                    if (!oldChanged)
                    {
                        CommitChanges();
                    }
                }
            });
        }

        internal bool CanExport()
            => CheckReport(x => x.PermissionInfo.AllowExportTemplete && HasTemplate);

        internal Task ImportAsync()
        {
            return RunSafeAsync(async () =>
            {
                if (!await TrySaveUnsavedChangesAsync()) return;

                Report.ShowTemplateImportDialog(this);
            });
        }

        internal bool CanImport()
            => CheckReport(x => x.PermissionInfo.AllowImportTemplete && HasTemplate);

        internal Task ShowPrintPreviewAsync()
        {
            return RunSafeAsync(async () =>
            {
                var template = GetPreviewTemplate();
                if (template == null) return;

                await Report.ShowPrintPreviewAsync(template);
            });
        }

        internal bool CanShowPreview() => HasTemplate;

        #endregion

        #region Actions
        private async Task<bool> TrySaveUnsavedChangesAsync()
        {
            if (!HasChanges()) return true;

            return ShowSaveConfirmationDialog() switch
            {
                ConfirmationResult.Ok => await SaveCoreAsync(),
                ConfirmationResult.No => true,
                _ => false
            };
        }

        private ConfirmationResult ShowSaveConfirmationDialog()
            => PrintingTemplateDialogHelper.ShowSaveConfirmationDialog(ActiveTemplate?.Name);

        private async Task<bool> SaveCoreAsync()
        {
            try
            {
                if (IsNew())
                {
                    _designer.BackstageManager.OpenTab(RichReportDesignerBackstageTab.SaveAs);
                    _designer.DefaultNewTemplateName = ActiveTemplate?.Name;
                    return false;
                }

                var saved = false;
                await _designer
                       .GetService<IRichEditWaitIndicationService>()
                       .ShowWaitIndicatorAsync(async () =>
                        {
                            saved = await SaveTemplateCoreAsync(t => Report.TemplateStorage.SaveAsync(t));
                            if (saved)
                            {
                                _designer.BackstageManager.ShowHideBackstageView(false);
                            }
                        }, RichReportConstants.SaveTemplateState);

                return saved;
            }
            catch (Exception ex)
            {
                OnException(ex);
                return false;
            }
        }

        private async Task CreateAndOpenAsync(Func<Task<IRichReportTemplate>> factory, bool notifyChanged = false)
        {
            try
            {
                if (!await TrySaveUnsavedChangesAsync()) return;

                var template = await factory();
                if (template == null)
                {
                    NotificationManagerHelper.ShowError(RichReportConstants.TemplateNotFoundState);
                    return;
                }

                OpenCore(template, notifyChanged);

                //await _designer
                //      .GetService<IRichEditWaitIndicationService>()
                //      .ShowWaitIndicatorAsync(async () =>
                //        {
                //            var template = await factory();
                //            if (template == null)
                //            {
                //                NotificationManagerHelper.ShowError(RichReportConstants.TemplateNotFoundState);
                //                return;
                //            }

                //            if (LoadTemplateCore(template, notifyChanged))
                //            {
                //                _designer.BackstageManager.ShowHideBackstageView(false);
                //            }

                //        }, state: RichReportConstants.OpenTemplateState);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        private void OpenCore(IRichReportTemplate template, bool notifyChanged = false)
        {
            if (template == null)
            {
                NotificationManagerHelper.ShowError(RichReportConstants.TemplateNotFoundState);
                return;
            }

            try
            {
                if (LoadTemplateCore(template, notifyChanged))
                {
                    _designer.BackstageManager.ShowHideBackstageView(false);
                }
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        private bool IsNew()
        {
            var id = ActiveTemplate?.Id;
            if (id.IsNullOrEmpty())
                throw new InvalidOperationException("designer ActiveTemplate can't be null");

            return !Report.TemplateStorage.Exists(id);
        }

        private void OnException(Exception ex) => _designer.HandleException(ex);

        #endregion

        #region Template Operations

        internal void LoadTemplateSource(IRichReportTemplate template)
            => _loadTemplateLocker.DoLockedActionIfNotLocked(() => LoadTemplateCore(template));

        internal bool HasChanges() => HasTemplate && Editor.HasChanged;

        private IRichReportTemplate GetPreviewTemplate()
            => HasTemplate ? GenerateEffectedTemplate(isPreview: true) : null;

        private Task ExecuteWithTemplateAsync(Func<IRichReportTemplate, Task> execute)
            => execute(GenerateEffectedTemplate());

        private void ExecuteWithTemplate(Action<IRichReportTemplate> execute)
            => execute(GenerateEffectedTemplate());

        private T ExecuteWithTemplate<T>(Func<IRichReportTemplate, T> execute)
            => execute(GenerateEffectedTemplate());

        #endregion

        #region Core

        private async Task<bool> SaveTemplateCoreAsync(Func<IRichReportTemplate, Task<DataValidationResult<RichReportTemplateStorageSaveResult>>> storage)
        {
            try
            {
                if (!HasTemplate) return false;

                var result = await storage(GenerateEffectedTemplate());
                if (!result.TryValidateResult()) return false;

                CommitChanges();
                OnTemplateSaved(result.Value.Template, result.Value.IsNew);

                if (result.Value.IsNew)
                    LoadTemplateCore(result.Value.Template);

                return true;
            }
            catch (Exception ex)
            {
                OnException(new RichOperationException("Error saving template", ex));
                return false;
            }
        }

        private bool LoadTemplateCore(IRichReportTemplate template, bool notifyChanged = false)
        {
            try
            {
                if (!LoadDocumentOrCreateNew(template?.Content)) return false;

                OnTemplateChanged(template); // must be called before the selected template is updated
                UpdateChangeState(notifyChanged);
                return true;
            }
            catch (Exception ex)
            {
                OnException(new RichOperationException($"Error loading template: {template?.Name}", ex));
                return false;
            }
        }

        private IRichReportTemplate GenerateEffectedTemplate(bool isPreview = false)
        {
            EnsureActiveTemplate();

            var template = ActiveTemplate.CreateClone();

            if (!isPreview)
                SaveTemplateProperties(template);

            SaveTemplateContent(template);

            if (!isPreview)
                SaveTemplateThumbnail(template);

            return template;
        }

        private bool LoadDocumentOrCreateNew(byte[] content)
            => Editor.LoadDocumentOrCreateNew(content);

        private void SaveTemplateContent(IRichReportTemplate template)
            => template.UpdateContent(Editor.Save());

        private void SaveTemplateThumbnail(IRichReportTemplate template)
            => template.UpdateThumbnail(Editor.GetDocumentThumbnail());

        private void SaveTemplateProperties(IRichReportTemplate template)
            => _designer.GetService<IRichEditDocumentPropertiesManagerService>()
                        .UpdateDesignProperties(Editor.Document.DocumentProperties, template);

        private void CommitChanges() => UpdateChangeState(false);

        internal void MarkAsChanged() => UpdateChangeState(true);

        private void UpdateChangeState(bool flag) => Editor.UpdateChangeState(flag);

        private void EnsureActiveTemplate()
        {
            if (!HasTemplate)
                throw new ArgumentNullException(nameof(ActiveTemplate));
        }

        #endregion

        #region Helpers

        private bool CheckReport(Func<IXpfRichReport, bool> check)
            => Report.ReturnValueOrDefault(check, false);

        private void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { OnException(ex); }
        }

        private async Task RunSafeAsync(Func<Task> action)
        {
            try { await action(); }
            catch (Exception ex) { OnException(ex); }
        }
        #endregion

        #region Events

        private void OnTemplateChanged(IRichReportTemplate template)
        {
            if (ActiveTemplate == null || !DataValidationHelper.EqualsTo(template?.Id, ActiveTemplate?.Id))
            {
                _designer.RaiseActiveTemplateChanged(template);
                //Report.SetDesignerTemplate(template);
            }
        }

        private void OnTemplateSaved(IRichReportTemplate template, bool isNew)
            => _designer.RaiseTemplateSaved(template, isNew);

        async Task IRichReportTemplateImportOwner.ImportAsync(IRichReportTemplate template)
        {
            _designer.RefreshDisplayFields();
            OpenCore(template, true);
        }
        #endregion
    }


}

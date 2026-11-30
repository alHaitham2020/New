using DevExpress.Mvvm.POCO;
using ISoft.Core.UI.Dialogs;
using ISoft.Core.UI.ViewModel;
using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.Helpers;
using ISoft.Mvvm.ViewModel.Common;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Models.Data;
using ISoft.RichReports.Models;
using ISoft.Utils.Helpers;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.ViewModels
{
    public class RichCalculatedFieldsEditorViewModel : DocumentViewModelBase, IRichReportCalculatedFieldModelOwner
    {
        #region Proprties
        private readonly IRichReportDesignerEditor _editControl;

        public virtual RichReportCalculatedFieldModelCollection FieldsSource { get; protected set; }

        public virtual RichReportCalculatedFieldModel SelectedItem { get; set; }

        private IRichReportCalculatedFieldStorage Storage
          => _editControl.Designer.Report.CalculatedFieldStorage;
        #endregion

        public static RichCalculatedFieldsEditorViewModel Create(IRichReportDesignerEditor editControl)
        {
            return ViewModelSource.Create(() => new RichCalculatedFieldsEditorViewModel(editControl));
        }

        public RichCalculatedFieldsEditorViewModel(IRichReportDesignerEditor editControl)
        {
            // Fail fast on a null dependency rather than NRE-ing inside Load().
            ArgumentGuardHelper.ArgumentNotNull(editControl, nameof(editControl));

            _editControl = editControl;
            Load();
        }

        #region Commands
        public void AddNew()
        {
            try
            {
                var reportId = _editControl.Designer.Report.ReportInfo.Id;
                var model = FieldsSource.CreateNew(reportId);

                _editControl.ShowCalculatedFieldModelForm(model, this);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public void Edit(RichReportCalculatedFieldModel model)
        {
            if (model == null)
                return;

            try
            {
                // Clone so that cancelling the dialog doesn't mutate the original.
                var clone = model.CreateClone();
                _editControl.ShowCalculatedFieldModelForm(clone, this);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanEdit(RichReportCalculatedFieldModel model) => model != null;

        public async Task Rename(RichReportCalculatedFieldModel model)
        {
            if (model == null)
                return;

            try
            {
                var id = model.Id;
                var name = model.DisplayName;
                var dialogResult = PredefinedDialogsHelper.ShowRenameDialog(name, (vm, args) => ValidateRename(id, name, vm, args));

                if (!dialogResult.IsOk) return;

                await SplashScreenManagerService
                                 .ExecuteWithWaitIndicatorAsync(asyncAction: async () =>
                                 {
                                     var isRenamed = await Storage.RenameAsync(id, dialogResult.Result);
                                     if (isRenamed)
                                     {
                                         _editControl.Designer.OnCalculatedDisplayFieldChanged(model.FieldName);
                                         Refresh();
                                     }
                                 });

            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanRename(RichReportCalculatedFieldModel model) => model != null;

        public async Task Delete(RichReportCalculatedFieldModel model)
        {
            if (model == null)
                return;

            try
            {
                // Guard: don't allow deletion if the field is referenced elsewhere.
                if (!_editControl.Designer.CanRemoveCalculatedField(model.FieldName))
                {
                    MessageBoxService.ShowErrorMessage("لا يمكنك حذف الحقل لأنه مستخدم ضمن المستند");
                    return;
                }

                if (!MessageBoxService.ShowEntityDeleteConfirmation())
                    return;

                var isDeleted = await Storage.DeleteAsync(model.Id);
                if (!isDeleted)
                    return;

                FieldsSource.Remove(model);
                _editControl.Designer.OnCalculatedDisplayFieldRemoved(model.FieldName);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        public bool CanDelete(RichReportCalculatedFieldModel model) => model != null;

        public void Refresh()
        {
            try
            {
                Load();
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }
        #endregion

        #region Actions
        private void Load()
        {
            try
            {
                // Ensure the collection exists before populating it.
                FieldsSource ??= [];

                var source = Storage.GetCalculatedFields();
                if (source == null)
                    return;

                // Reset and reload. Using Clear + AddRange (or LoadFrom, which
                // should internally do the same) is preferred over concatenating,
                // otherwise repeated Refresh() calls would duplicate rows.
                FieldsSource.LoadFrom(source.Select(x => new RichReportCalculatedFieldModel(x)));
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        private void ValidateRename(Guid? id, string displayName, RenameDialogViewModel viewModel, CancelEventArgs cancelArgs)
        {
            try
            {
                var newName = viewModel.GetNewName();
                if (string.IsNullOrWhiteSpace(newName))
                {
                    NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldDisplayNameRequired);
                    cancelArgs.Cancel = true;
                    return;
                }

                if (string.Equals(displayName, newName, StringComparison.OrdinalIgnoreCase))
                {
                    cancelArgs.Cancel = false; // No change
                    return;
                }

                if (Storage.IsDuplicateDisplayName(id, newName))
                {
                    NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldDisplayNameDuplicate);
                    cancelArgs.Cancel = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                cancelArgs.Cancel = true;
                throw new InvalidOperationException("Failed to rename template", ex);
            }
        }

        bool IRichReportCalculatedFieldModelOwner.IsDuplicateFieldDisplayName(Guid? id, string name)
            => Storage.IsDuplicateDisplayName(id, name);

        async Task IRichReportCalculatedFieldModelOwner.SaveAsync(RichReportCalculatedFieldModel model)
        {
            ArgumentGuardHelper.ArgumentNotNull(model, nameof(model));

            var saved = await Storage.SaveAsync(model.ToCalculatedFieldInfo());
            if (saved == null)
                return;

            FieldsSource.AddOrUpdate(new RichReportCalculatedFieldModel(saved));
            _editControl.Designer.OnCalculatedDisplayFieldChanged(saved.FieldName);
        }

        #endregion
    }
}

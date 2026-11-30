using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using DevExpress.XtraReports;
using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.Helpers;
using ISoft.Mvvm.Services;
using ISoft.Mvvm.ViewModel.Wizard;
using ISoft.Printing.Shared.Data;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Export;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Helpers;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Validation;
using ISoft.Utils.Data;
using ISoft.Utils.DataAnnotations;
using ISoft.Utils.DataModel;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Packaging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ISoft.Wpf.RichReports.ViewModels
{
    public class RichReportTemplateImportOptionsPage : WizardPageViewModelBase<RichReportTemplateImportWizardViewModel>
    {
        [RequiredValidation]
        [BindableProperty(OnPropertyChangedMethodName = nameof(OnFilePathChanged))]
        public virtual string FilePath { get; set; }

        private RichReportCalculatedFieldImportMode mode;
        public RichReportCalculatedFieldImportMode ImportMode
        {
            get => mode;
            set
            {
                mode = value;
                this.RaisePropertyChanged(x => x.ImportMode);
                OnModeChanged();
            }
        }

        public virtual IReadOnlyList<string> TemplateValidationErrors { get; set; }

        public virtual IReadOnlyList<string> Warnings { get; protected set; } = [];

        public virtual IReadOnlyList<string> UnknownFields { get; protected set; } = [];

        public virtual RichReportTemplatePackagePreviewInfo PreviewInfo { get; protected set; }

        public virtual bool HasTemplateValidationErrors { get; set; }

        public virtual bool IsTemplateValid { get; set; }

        // Bindable list-to-visibility helpers (avoid converter plumbing).
        public virtual bool HasWarnings => Warnings.Count > 0;

        public virtual bool HasUnknownFields => UnknownFields.Count > 0;

        public RichReportTemplateImportOptionsPage()
        {
            mode = RichReportCalculatedFieldImportMode.TemplateDocumentFieldsOnly;
        }

        protected void OnFilePathChanged()
        {
            // Fire-and-forget is acceptable here: it's a UI property-change handler.
            this.GetService<IProcessDialogService>()
                .LoadDataWithCancelableWaitIndicatorAsync(
                    asyncAction: LoadAndAnalyzeAsync,
                    continueAction: _ => { });
        }

        private void OnModeChanged()
        {
            ParentViewModel.CalculatedFieldsPage.IsDirty = true;
        }

        private async Task LoadAndAnalyzeAsync(CancellationToken ct)
        {
            ResetState();

            if (string.IsNullOrWhiteSpace(FilePath))
                return;

            try
            {
                if (!await LoadAsync(ct))
                    return;    // load succeeded but validation failed → errors already reported

                await AnalyzeAsync(ct);
                IsTemplateValid = true;
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
            finally
            {
                this.RaisePropertyChanged(x => x.IsTemplateValid);
            }
        }

        private void ResetState()
        {
            var wizard = ParentViewModel;

            wizard.CalculatedFieldsPage.IsDirty = true;
            wizard.ValidationResult = null;
            wizard.AnalysisResult = null;

            HasTemplateValidationErrors = false;
            IsTemplateValid = false;
            TemplateValidationErrors = null;
            PreviewInfo = null;
        }

        /// <summary>Loads the template package and validates it. Returns false if validation failed
        /// (with <see cref="TemplateValidationErrors"/> populated). Throws on I/O errors.</summary>
        private async Task<bool> LoadAsync(CancellationToken ct)
        {
            var wizard = ParentViewModel;
            var validation = await wizard.GetImportingService().ValidatePackageAsync(FilePath, ct);

            if (!validation.IsValid)
            {
                HasTemplateValidationErrors = true;
                TemplateValidationErrors = validation.Issues
                    .Where(x => x.Severity == RichReportValidationSeverity.Error)
                    .Select(e => e.Message)
                    .ToList();

                this.RaisePropertyChanged(x => x.TemplateValidationErrors);
                return false;
            }

            wizard.ValidationResult = validation;

            return true;
        }

        /// <summary>Analyzes the already-loaded package and populates the preview info.
        /// Requires <see cref="LoadAsync"/> to have succeeded.</summary>
        private async Task AnalyzeAsync(CancellationToken ct)
        {
            var wizard = ParentViewModel;
            var validation = wizard.ValidationResult;
            var package = validation.Package;

            if (package == null || validation == null) return;

            var analysis = await wizard.GetImportingService().AnalyzePackageAsync(package, ct);

            wizard.AnalysisResult = analysis;

            PreviewInfo = new RichReportTemplatePackagePreviewInfo
            {
                TemplateName = package.Template.Name,
                TemplateVersion = package.Template.Version ?? "(none)",
                TemplateThumbnail = ImageThumbnailHelper.CreateThumbnail(package.Template.Thumbnail, 150, 150),
                CurrentVersion = validation.VersionCheckResult.CurrentVersion,
                ExportedByApp = package.AppExportData is null
                    ? "(unknown)"
                    : $"{package.AppExportData.AppName} v{package.AppExportData.AppVersion}",
                ExportedAtUtc = package.ExportDateUtc.ToString("g"),
                TotalFieldCount = analysis.DocumentAnalysis.TotalFieldCount,
                UnknownFieldCount = analysis.DocumentAnalysis.UnknownFields.Count,
                CalculatedFieldCount = analysis.DocumentAnalysis.ReferencedCalculatedFields.Count,
                UpgradeRequired = validation.UpgradeRequired
            };

            UnknownFields = analysis.DocumentAnalysis.UnknownFields.ToList();

            Warnings = validation.Issues
                                 .Where(i => i.Severity != RichReportValidationSeverity.Error)
                                 .Select(i => i.Message)
                                 .Concat(analysis.DocumentAnalysis.Warnings)
                                 .ToList();

            // Raise these after Populate():
            this.RaisePropertyChanged(x => x.HasWarnings);
            this.RaisePropertyChanged(x => x.HasUnknownFields);
        }

        // Wizard will allow Next only when Analysis is populated.
        protected override bool IsValid() => IsTemplateValid;
    }

    public class RichReportTemplateImportCalculatedFieldsOptionsPage : WizardPageViewModelBase<RichReportTemplateImportWizardViewModel>
    {
        public ObservableCollection<RichReportCalculatedFieldRowItem> Fields { get; } = [];

        public bool HasConflicts => Fields.Any(f => f.RequiresDecision);

        public bool HasAnyFields => Fields.Count > 0;

        /// <summary>Set to true when the wizard data changes and the page must be repopulated.</summary>
        public bool IsDirty { get; set; } = true;

        public override void PageLoaded()
        {
            try
            {
                if (!IsDirty)
                    return;

                IsDirty = false;
                Populate();
            }
            catch (Exception ex)
            {
                IsDirty = true;
                OnException(ex);
            }
        }

        protected override bool TryNext()
        {
            var model = ParentViewModel.Model;
            if (model == null) return true;

            foreach (var field in Fields)
            {
                var displayName = field.Action == RichReportCalculatedFieldImportAction.Rename ? field.RenamedTo : field.Conflict.PackageField?.DisplayName;

                if(string.IsNullOrWhiteSpace(displayName))
                {
                    NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldDisplayNameRequired);
                    return false;
                }

                if ((field.Action == RichReportCalculatedFieldImportAction.Import || field.Action == RichReportCalculatedFieldImportAction.Rename) &&
                    model.IsDuplicateCalculatedFieldDisplayName(field.Conflict.PackageField?.Id, displayName))
                {
                    NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldDisplayNameDuplicate);
                    return false;
                }
            }

            return base.TryNext();
        }

        private void Populate()
        {
            Fields.Clear();

            var conflicts = GetCalculatedFieldConflicts();

            // Existing report-side display names are needed to generate rename suggestions.
            // They must include *all* report fields, even ones without a conflict, so we can't
            // rely on the filtered list below.
            var existingNames = conflicts
                .Where(c => c.ReportField is not null)
                .Select(c => c.ReportField.DisplayName)
                .ToArray();

            foreach (var conflict in conflicts)
            {
                if (conflict.Kind == RichReportCalculatedFieldConflictKind.Identical)
                    continue;

                var suggested = RichReportCalculatedFieldHelper.SuggestDisplayRename(conflict.PackageField.DisplayName, existingNames);
                Fields.Add(new RichReportCalculatedFieldRowItem(conflict, suggested));
            }

            this.RaisePropertyChanged(x => x.HasConflicts);
            this.RaisePropertyChanged(x => x.HasAnyFields);
        }

        /// <summary>Returns an empty list (never <c>null</c>) when prerequisites are missing.</summary>
        private IReadOnlyList<RichReportCalculatedFieldConflict> GetCalculatedFieldConflicts()
        {
            var wizard = ParentViewModel;
            var package = wizard.ValidationResult.Package;
            var analysis = wizard.AnalysisResult;
            if (package is null || analysis is null)
                return [];

            var reportFields = wizard.Model?.GetCalculatedFields()?.ToList() ?? [];
            var packageFields = SelectPackageFields(
                wizard.OptionsPage.ImportMode, package, analysis);

            return new RichReportCalculatedFieldsConflictDetector()
                .DetectConflicts(packageFields, reportFields);
        }

        private static IReadOnlyList<IRichReportCalculatedFieldInfo> SelectPackageFields(
            RichReportCalculatedFieldImportMode mode,
            RichReportTemplatePackage package,
            RichReportTemplatePackageAnalysisResult analysisResult)
        {
            var all = package.CalculatedFields ?? [];

            if (mode != RichReportCalculatedFieldImportMode.TemplateDocumentFieldsOnly)
                return all;

            // TemplateDocumentFieldsOnly mode: only fields actually referenced by the document.
            //var byName = all
            //    .Where(f => f.IsValid())
            //    .ToDictionary(f => f.Id);

            return all.Where(x => analysisResult.DocumentAnalysis.ReferencedCalculatedFields.Contains(x.FieldName)).ToList();

            //return analysisResult.DocumentAnalysis.ReferencedCalculatedFields
            //    .Where(f=>byName.ContainsKey(f.ConvertToGuidSafe()))
            //    .Select(n => byName[n.ConvertToGuidSafe()])
            //    .ToList();
        }
    }

    public class RichReportTemplateImportPreviewPage : WizardPageViewModelBase<RichReportTemplateImportWizardViewModel>
    {

    }

    public class RichReportTemplateImportProcessPage : ProgressWizardPageViewModelBase<RichReportTemplateImportResult, RichReportTemplateImportWizardViewModel>
    {
        protected override async Task<RichReportTemplateImportResult> GetProcessTask(CancellationToken token)
        {
            var wizard = ParentViewModel;

            // Snapshot the resolutions from the calculated-fields page.
            var calculatedFieldImportItems = wizard.CalculatedFieldsPage.Fields.Select(f => f.ToImportItem()).ToList();

            var request = new RichReportTemplateImportRequest
            {
                Package = wizard.ValidationResult.Package,
                CalculatedFields = calculatedFieldImportItems
            };

            var options = new RichReportTemplatePackageImportOptions
            {
                TemplateIdentityPolicy = wizard.IdentityPolicy,
                UpgradeTemplateIfNeeded = true
            };

            var progress = new Progress<ProgressData>(p =>
            {
                PrimaryProgress.ProgressValue = p.Progress;
                PrimaryProgress.ProgressInfo = p.Message;
            });

            return await wizard
                          .GetImportingService()
                          .ImportAsync(request, options, progress, token);
        }

        protected override void OnProcessCompleted(RichReportTemplateImportResult result)
        {
            base.OnProcessCompleted(result);

            // Hand the final template to the designer — this is the ONLY
            // place in the whole pipeline that mutates designer state.
            var wizard = ParentViewModel;
            if (result is not null)
            {
                Close();
                await wizard.ImportAsync(result.Template);
            }
        }
    }

    public class RichReportTemplateImportWizardViewModel : WizardViewModelBase
    {
        protected RichReportTemplateImportWizardViewModel()
        {
            OptionsPage = CreatePageViewModel<RichReportTemplateImportOptionsPage>();
            CalculatedFieldsPage = CreatePageViewModel<RichReportTemplateImportCalculatedFieldsOptionsPage>();
            ProcessPage = CreatePageViewModel<RichReportTemplateImportProcessPage>();
        }

        public RichReportTemplateImportOptionsPage OptionsPage { get; }
        public RichReportTemplateImportCalculatedFieldsOptionsPage CalculatedFieldsPage { get; }
        public RichReportTemplateImportProcessPage ProcessPage { get; }

        internal IRichReportTemplateImportOwner LegacyOwner { get; private set; }

        internal IRichReportDocumentTemplateImportOwner DocumentOwner { get; private set; }

        internal IRichReportModel Model => DocumentOwner?.Model;

        internal IRichReportDocument Document => DocumentOwner?.Document;

        internal Task ImportAsync(IRichReportTemplate template)
            => DocumentOwner != null
                ? DocumentOwner.ImportAsync(template)
                : LegacyOwner.ImportAsync(template);

        // ---- shared wizard state ----
        //internal RichReportTemplatePackage Package { get; set; }

        internal RichReportTemplatePackageValidationResult ValidationResult { get; set; }

        internal RichReportTemplatePackageAnalysisResult AnalysisResult { get; set; }

        internal RichTemplateIdentityPolicy IdentityPolicy { get; set; } = RichTemplateIdentityPolicy.RegenerateIdAndRename;

        internal IRichReportTemplateImportingService GetImportingService()
        {
            if (Document != null)
                return Document.GetRequiredService<IRichReportTemplateImportingService>();

            return LegacyOwner.Report.GetRequiredService<IRichReportTemplateImportingService>();
        }

        protected override List<object> CreatePagesSource() =>
            [OptionsPage, CalculatedFieldsPage, ProcessPage];

        protected override void OnParameterChanged(object parameter)
        {
            base.OnParameterChanged(parameter);
            if (parameter is IRichReportDocumentTemplateImportOwner documentOwner)
            {
                DocumentOwner = documentOwner;
                LegacyOwner = null;
            }
            else
            {
                LegacyOwner = ArgumentGuardHelper.ArgumentNotNullMatchType<IRichReportTemplateImportOwner>(parameter);
                DocumentOwner = null;
            }
        }
    }
}

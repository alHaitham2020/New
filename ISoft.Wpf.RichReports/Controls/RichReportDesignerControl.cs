﻿using DevExpress.Mvvm.UI.Native;
using DevExpress.Utils.Serializing;
using DevExpress.Xpf.Core.Serialization;
using ISoft.Mvvm.Helpers;
using ISoft.Mvvm.Native;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Designer;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using ISoft.Utils.Mvvm;
using ISoft.Wpf.RichReports.Controllers;
using ISoft.Wpf.RichReports.Controls.Backstage;
using ISoft.Wpf.RichReports.Models;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ISoft.Wpf.RichReports.Controls
{
    [TemplatePart(Name = PART_FieldsPanel, Type = typeof(RichReportDesignerFieldsPanel))]
    [TemplatePart(Name = PART_RichEdit, Type = typeof(RichReportDesignerEditorControl))]
    public class RichReportDesignerControl : Control, IRichReportDesignerControl, IRichReportDocumentDesignerControl, IBackstageOwner<RichReportDesignerBackstageTab>
    {
        private const string PART_RichEdit = "PART_RichEdit";
        private const string PART_FieldsPanel = "PART_FieldsPanel";
        private const string SerilizationId = "RichReportDesigner_Ctrl";

        #region DependencyProperties
        public static readonly DependencyProperty DesignerProperty;

        public static readonly DependencyProperty DisplayFieldsProperty;
        private static readonly DependencyPropertyKey DisplayFieldsPropertyKey;

        public static readonly DependencyProperty ReportProperty;
        public static readonly DependencyProperty DocumentSessionProperty;
        public static readonly DependencyProperty AutoUpdateWindowTitleProperty;
        public static readonly DependencyProperty ShowFieldsPanelProperty;

        public static readonly DependencyProperty DisplayFieldsBuilderProperty;

        public static readonly DependencyProperty IsBackstageOpenedProperty;
        public static readonly DependencyProperty BackstageTabIndexProperty;
        public static readonly DependencyProperty DefaultNewTemplateNameProperty;

        public static readonly DependencyProperty ActiveReportTemplateProperty;
        private static readonly DependencyPropertyKey ActiveReportTemplatePropertyKey;

        public static readonly DependencyProperty CommandsProperty;
        public static readonly DependencyProperty ActualCommandsProperty;
        private static readonly DependencyPropertyKey ActualCommandsPropertyKey;

        #endregion

        static RichReportDesignerControl()
        {
            DependencyPropertyRegistrator<RichReportDesignerControl>
                .New()
                .OverrideDefaultStyleKey()
                .RegisterAttached("GetDesigner", out DesignerProperty, (RichReportDesignerControl)null, (Action<RichReportDesignerControl>)null, (FrameworkPropertyMetadataOptions?)FrameworkPropertyMetadataOptions.Inherits)
                .RegisterReadOnly<RichDisplayFieldGroupCollection>(nameof(DisplayFields), out DisplayFieldsPropertyKey, out DisplayFieldsProperty, defaultValue: null)
                .Register<IRichReportDesignerDisplayFieldsBuilder>(nameof(DisplayFieldsBuilder), out DisplayFieldsBuilderProperty, new RichReportDesignerDisplayFieldsBuilder())
                .Register<IXpfRichReport>(nameof(Report), out ReportProperty, null, delegate (RichReportDesignerControl d)
                {
                    d.OnReportSourceChanged(d.Report);
                })
                .Register<XpfRichReportDesignerDocumentSession>(nameof(DocumentSession), out DocumentSessionProperty, null, delegate (RichReportDesignerControl d, DependencyPropertyChangedEventArgs e)
                {
                    d.OnDocumentSessionSourceChanged(e);
                })
                .RegisterReadOnly<IRichReportTemplate>(nameof(ActiveReportTemplateProperty), out ActiveReportTemplatePropertyKey, out ActiveReportTemplateProperty, defaultValue: null)
                .Register<RichReportDesignerCommands>(nameof(Commands), out CommandsProperty, null, delegate (RichReportDesignerControl d, DependencyPropertyChangedEventArgs e)
                {
                    d.OnCommandsChanged(e);
                })
                .RegisterReadOnly<RichReportDesignerCommands>(nameof(ActualCommands), out ActualCommandsPropertyKey, out ActualCommandsProperty, null)
                .Register(nameof(AutoUpdateWindowTitle), out AutoUpdateWindowTitleProperty, true)
                .Register(nameof(BackstageTabIndex), out BackstageTabIndexProperty, -1)
                .Register(nameof(IsBackstageOpened), out IsBackstageOpenedProperty, false)
                .Register<string>(nameof(DefaultNewTemplateName), out DefaultNewTemplateNameProperty, null)
                .Register(nameof(ShowFieldsPanel), out ShowFieldsPanelProperty, true)
                .OverrideMetadata(DXSerializer.EnabledProperty, true)
                .OverrideMetadata(DXSerializer.SerializationIDProperty, SerilizationId);
        }

        public RichReportDesignerControl()
        {
            InitializeDependencyProperties();

            _backstageManager = BackstageManager<RichReportDesignerBackstageTab>.Create(this);
            Controller = new RichDesignerController(this);
            Commands = new RichReportDesignerCommands(this);/*FormatStringUITypeEditor*/
        }

        #region Dependency Property Accessors

        /// <summary>
        /// Gets the designer associated with a dependency object.
        /// </summary>
        public static RichReportDesignerControl GetDesigner(DependencyObject element) =>
            (RichReportDesignerControl)element.GetValue(DesignerProperty);

        /// <summary>
        /// Sets the designer for a dependency object.
        /// </summary>
        public static void SetDesigner(DependencyObject element, RichReportDesignerControl value) =>
            element.SetValue(DesignerProperty, value);

        #endregion

        #region Events Handelrs Proprties
        /// <summary>
        /// Occurs when a template is saved.
        /// </summary>
        public event EventHandler<RichReportDesignerTemplateSavedEventArgs> TemplateSaved;

        /// <summary>
        /// Occurs when the current template changes.
        /// </summary>
        public event EventHandler<RichReportDesignerTemplateEventArgs> CurrentTemplateChanged;
        #endregion

        #region Proprties Fields
        private readonly RichDesignerController Controller;
        //private bool isDisposed;
        private bool isDesignerLoaded;
        private readonly IBackstageManager<RichReportDesignerBackstageTab> _backstageManager;
        private RichReportDesignerFieldsPanel fieldsPanel;
        private RichReportDesignerEditorControl editor;

        #endregion

        #region Proprties

        public bool IsLoading { get; private set; }

        public bool IsReady => !IsLoading
            && (Document != null || Report != null)
            && ActiveReportTemplate != null;

        /// <summary>
        /// Gets or sets the document session used by the Model → Document architecture.
        /// The session owns the active document; the designer only observes it.
        /// </summary>
        public XpfRichReportDesignerDocumentSession DocumentSession
        {
            get => (XpfRichReportDesignerDocumentSession)GetValue(DocumentSessionProperty);
            set => SetValue(DocumentSessionProperty, value);
        }

        public IXpfRichReportModel Model => DocumentSession?.Model;

        public IRichReportDocument Document => DocumentSession?.Document;

        // used in designer xaml
        public RichReportDesignerEditorControl EditControl
        {
            get
            {
                if (editor == null)
                {
                    ApplyTemplate();
                }

                return editor!;
            }
        }

        //protected internal RichEditSearchPanel RichEditSearchPanel
        //{
        //    get
        //    {
        //        ApplyTemplate();
        //        return GetTemplateChild("SearchPanel") as RichEditSearchPanel;
        //    }
        //}

        public RichDisplayFieldGroupCollection DisplayFields => (RichDisplayFieldGroupCollection)GetValue(DisplayFieldsProperty);

        public IRichReportTemplate ActiveReportTemplate => (IRichReportTemplate)GetValue(ActiveReportTemplateProperty);

        public IXpfRichReport Report
        {
            get => (IXpfRichReport)GetValue(ReportProperty);
            set => SetValue(ReportProperty, value);
        }

        public IRichReportDesignerDisplayFieldsBuilder DisplayFieldsBuilder
        {
            get
            {
                return (IRichReportDesignerDisplayFieldsBuilder)GetValue(DisplayFieldsBuilderProperty);
            }
            set
            {
                SetValue(DisplayFieldsBuilderProperty, value);
            }
        }

        public bool AutoUpdateWindowTitle
        {
            get
            {
                return (bool)GetValue(AutoUpdateWindowTitleProperty);
            }
            set
            {
                SetValue(AutoUpdateWindowTitleProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the designer commands.
        /// </summary>
        public RichReportDesignerCommands Commands
        {
            get => (RichReportDesignerCommands)GetValue(CommandsProperty);
            set => SetValue(CommandsProperty, value);
        }

        /// <summary>
        /// Gets the actual commands instance.
        /// </summary>
        public RichReportDesignerCommands ActualCommands =>
            (RichReportDesignerCommands)GetValue(ActualCommandsProperty);

        public bool IsBackstageOpened
        {
            get
            {
                return (bool)GetValue(IsBackstageOpenedProperty);
            }
            set
            {
                SetValue(IsBackstageOpenedProperty, value);
            }
        }

        public int BackstageTabIndex
        {
            get
            {
                return (int)GetValue(BackstageTabIndexProperty);
            }
            set
            {
                SetValue(BackstageTabIndexProperty, value);
            }
        }

        public string DefaultNewTemplateName
        {
            get
            {
                return (string)GetValue(DefaultNewTemplateNameProperty);
            }
            set
            {
                SetValue(DefaultNewTemplateNameProperty, value);
            }
        }

        [XtraSerializableProperty()]
        public bool ShowFieldsPanel
        {
            get => (bool)GetValue(ShowFieldsPanelProperty);
            set => SetValue(ShowFieldsPanelProperty, value);
        }

        #endregion

        #region Ovverieds
        public override void OnApplyTemplate()
        {
            isDesignerLoaded = false;
            IsLoading = true;
            base.OnApplyTemplate();
            InitializeVisualComponents();
            isDesignerLoaded = true;
            IsLoading = false;

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                Controller.Editor.Install(fieldsPanel, editor);
                if (Document != null)
                    RegisterEditorServices();
            }
        }

        #endregion

        #region privet Actions
        private void InitializeVisualComponents()
        {
            fieldsPanel = GetTemplateChild(PART_FieldsPanel) as RichReportDesignerFieldsPanel;
            editor = GetTemplateChild(PART_RichEdit) as RichReportDesignerEditorControl;
        }

        private void RegisterEditorServices()
        {
            if (editor == null)
                return;

            if (Document != null)
                Document.CopyRequiredEditorDesignServices(editor);
            else
                Report?.CopyRequiredEditorDesignServices(editor);
        }

        internal T GetService<T>() where T : class
        {
            return Document?.GetService<T>() ?? Report?.GetService<T>() ?? default;
        }

        private void EnsureEditorLoaded()
        {
            if (editor==null)
                throw new InvalidOperationException("inner editor is not loaded");
        }

        private void InitializeDependencyProperties()
        {
            SetDesigner(this, this);
            SetValue(DisplayFieldsPropertyKey, new RichDisplayFieldGroupCollection());
            SetValue(ActualCommandsPropertyKey, null);
        }

        private void OnException(Exception ex)
        {
            ex?.ShowExceptionMessage();
        }

        private void BuildDisplayFields(IXpfRichReport report)
        {
            DisplayFields.LoadFromSource(DisplayFieldsBuilder.Build(report));
        }

        private void BuildDisplayFields(IRichReportModel model, IRichReportDocument document)
        {
            DisplayFields.LoadFromSource(DisplayFieldsBuilder.Build(model, document));
        }

        private void RefreshTemplatesSource(IXpfRichReport report)
        {
            report.DefaultTemplatesSource?.LoadIfNotLoaded();
            report.StoreTemplatesSource?.LoadIfNotLoaded();
        }

        private void RefreshTemplatesSource(IXpfRichReportModel model)
        {
            model.DefaultTemplatesSource?.LoadIfNotLoaded();
            model.StoreTemplatesSource?.LoadIfNotLoaded();
        }

        private void LoadTemplateSource(IRichReportTemplate template)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            ExecuteWithDispatcherAsync(delegate
            {
                GetService<IRichEditWaitIndicationService>()
                         ?.ShowWaitIndicatorAsync(async () =>
                         {
                             IsLoading = true;
                             await Task.Delay(500);
                             Controller.TemplateController.LoadTemplateSource(template);
                             IsLoading = false;

                         }, RichReportConstants.LoadTemplateState);

            }, DispatcherPriority.Loaded);
        }

        //protected virtual void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        if (_editor != null)
        //        {
        //            DettachFromEditor();
        //            _editor.Dispose();
        //        }
        //    }

        //    isDisposed = true;
        //}

        //public void Dispose()
        //{
        //    Dispose(disposing: true);
        //    GC.SuppressFinalize(this);
        //}

        //~RichReportDesignerControl()
        //{
        //    Dispose(disposing: false);
        //}

        #endregion

        #region Property Change Handelrs
        private void OnCommandsChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is RichReportDesignerCommands newCommands)
            {
                newCommands.Attach(this);
                SetValue(ActualCommandsPropertyKey, newCommands);
            }

            if (e.OldValue is RichReportDesignerCommands oldCommands)
            {
                oldCommands.Detach();
            }
        }

        private void OnReportSourceChanged(IXpfRichReport report)
        {
            // Once a document session is supplied, the legacy facade is no longer the
            // source of editor state. Keeping the old path here preserves existing clients.
            if (DocumentSession != null)
                return;

            if (report == null)
            {
                DisplayFields.Clear();
                return;
            }

            IsLoading = true;
            try
            {
                RegisterEditorServices();
                BuildDisplayFields(report);
                RefreshTemplatesSource(report);
                LoadTemplateSource(report.DesignerTemplate);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void OnDocumentSessionSourceChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is XpfRichReportDesignerDocumentSession oldSession)
                oldSession.DocumentChanged -= OnDocumentSessionChanged;

            if (e.NewValue is XpfRichReportDesignerDocumentSession newSession)
                newSession.DocumentChanged += OnDocumentSessionChanged;

            OnDocumentSessionChanged(this, EventArgs.Empty);
        }

        private void OnDocumentSessionChanged(object sender, EventArgs e)
        {
            if (DocumentSession == null || Document == null)
            {
                DisplayFields.Clear();
                ((IRichReportDesignerControl)this).RaiseActiveTemplateChanged(null);
                return;
            }

            IsLoading = true;
            try
            {
                RegisterEditorServices();

                // A session owns the runtime document, while the RichEdit control owns the
                // visual editing surface. Keep both synchronized whenever the session opens
                // or replaces its document.
                var template = DocumentSession.Template;
                if (template != null)
                {
                    if (editor == null)
                        ApplyTemplate();

                    if (editor != null && !editor.LoadDocumentOrCreateNew(template.Content))
                        throw new InvalidOperationException("The report template content could not be loaded into the designer editor.");

                    editor?.UpdateChangeState(false);
                }

                BuildDisplayFields(Model, Document);
                RefreshTemplatesSource(Model);
                ((IRichReportDesignerControl)this).RaiseActiveTemplateChanged(template);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion

        #region Display Fields

        internal void HighlightsFields()
        {
            try
            {
                Controller.Fields.HighlightsFields();
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        internal void ClearFieldsHighlights()
        {
            try
            {
                Controller.Fields.ClearHighlightsFields();
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        internal void InsertField(IRichDisplayField field)
        {
            try
            {
                Controller.Fields.InsertFieldAtCaretPosition(field);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
        }

        #endregion

        #region Commands
        internal Task NewAsync() => Controller.TemplateController.NewAsync();

        internal bool CanNew() => Controller.TemplateController.CanNew();

        internal Task OpenDefaultAsync(IRichReportTemplatePreviewItem item) => Controller.TemplateController.OpenDefaultAsync(item);

        internal bool CanOpenDefault(IRichReportTemplatePreviewItem item) => Controller.TemplateController.CanOpenDefault(item);

        /// <summary>Opens a template through the document session.</summary>
        public Task OpenAsync(IRichReportTemplate template)
        {
            if (DocumentSession == null)
                throw new InvalidOperationException("A document session is required to open a template.");

            return DocumentSession.OpenAsync(template);
        }

        /// <summary>Closes the active document through its owning session.</summary>
        public Task CloseAsync()
        {
            if (DocumentSession == null)
                return Task.CompletedTask;

            return DocumentSession.CloseAsync();
        }

        public void RefreshDisplayFields()
        {
            ((IRichReportDesignerControl)this).RefreshDisplayFields();
        }

        internal Task OpenAsync(IRichReportTemplatePreviewItem item) => Controller.TemplateController.OpenAsync(item);

        internal bool CanOpen(IRichReportTemplatePreviewItem item) => Controller.TemplateController.CanOpen(item);

        internal Task SaveAsync() => Controller.TemplateController.SaveAsync();

        internal bool CanSave() => Controller.TemplateController.CanSave();

        internal Task SaveAsAsync(string name) => Controller.TemplateController.SaveAsAsync(name);

        internal bool CanSaveAs(string name) => Controller.TemplateController.CanSaveAs(name);

        internal Task ExportAsync() => Controller.TemplateController.Export();

        internal bool CanExport() => Controller.TemplateController.CanExport();

        internal Task ImportAsync() => Controller.TemplateController.ImportAsync();

        internal bool CanImport() => Controller.TemplateController.CanImport();

        internal Task ShowPrintPreviewAsync() => Controller.TemplateController.ShowPrintPreviewAsync();

        internal bool CanShowPreview() => Controller.TemplateController.CanShowPreview();

        #endregion

        #region IRichDocumentDesignerControl

        bool IRichReportDesignerControl.IsRightToLeft => FlowDirection.IsRightToLeft();

        bool IRichReportDesigner.IsInDesignTime => DesignerProperties.GetIsInDesignMode(this);

        IRichReportModel IRichReportDocumentDesigner.Model => Model;

        IRichReportDocument IRichReportDocumentDesigner.Document => Document;

        Task IRichReportDocumentDesignerControl.SaveAsync() => SaveAsync();

        Task IRichReportDocumentDesignerControl.SaveAsAsync(string name) => SaveAsAsync(name);

        Task IRichReportDocumentDesignerControl.ShowPrintPreviewAsync() => ShowPrintPreviewAsync();

        IRichReport IRichReportDesigner.Report => Report;

        IRichReportTemplate IRichReportDesigner.ActiveReportTemplate => ActiveReportTemplate;

        IBackstageManager<RichReportDesignerBackstageTab> IRichReportDesignerControl.BackstageManager => _backstageManager;

        IRichReportDesignerInnerEditor IRichReportDocumentDesignerControl.InnerEditor => editor;

        string IRichReportDocumentDesignerControl.DefaultNewTemplateName
        {
            get => DefaultNewTemplateName;
            set => DefaultNewTemplateName = value;
        }

        IBackstageManager<RichReportDesignerBackstageTab> IRichReportDocumentDesignerControl.BackstageManager => _backstageManager;

        void IRichReportDocumentDesignerControl.RaiseActiveTemplateChanged(IRichReportTemplate template)
            => ((IRichReportDesignerControl)this).RaiseActiveTemplateChanged(template);

        void IRichReportDocumentDesignerControl.RaiseTemplateSaved(IRichReportTemplate template, bool isNew)
            => ((IRichReportDesignerControl)this).RaiseTemplateSaved(template, isNew);

        void IRichReportDocumentDesignerControl.HandleException(Exception exception)
            => OnException(exception);

        IRichDisplayFieldGroupCollection IRichReportDesigner.DisplayFields => DisplayFields;

        IRichReportDesignerInnerEditor IRichReportDesigner.InnerEditor => editor;

        T IRichReportDesigner.GetService<T>() => GetService<T>();

        Task IRichReportDesigner.ShowPreviewAsync() => ShowPrintPreviewAsync();

        bool IRichReportDesigner.CanShowPreview() => CanShowPreview();

        Task IRichReportDesigner.SaveAsync() => SaveAsync();

        bool IRichReportDesigner.CanSave() => CanSave();

        Window IRichReportDesignerControl.GetWindow() => Window.GetWindow(this);

        void IRichReportDesignerControl.RaiseActiveTemplateChanged(IRichReportTemplate template)
        {
            SetValue(ActiveReportTemplatePropertyKey, template);

            CurrentTemplateChanged?.Invoke(this, new RichReportDesignerTemplateEventArgs(template));

            if (AutoUpdateWindowTitle)
            {
                template.DoIfNotNull(t =>
                {
                    ((IRichReportDesignerControl)this).GetWindow().DoIfNotNull(x => x.Title = t.GetDesignerTitle());
                });
            }
        }

        void IRichReportDesignerControl.RaiseTemplateSaved(IRichReportTemplate template, bool isNew)
        {
            TemplateSaved?.Invoke(this, new RichReportDesignerTemplateSavedEventArgs(template, isNew));

            var source = Model != null ? Model.StoreTemplatesSource : Report?.StoreTemplatesSource;
            source.DoIfNotNull(async s =>
            {
                try
                {
                    DataChangeMessageType changedType = isNew ? DataChangeMessageType.Insert : DataChangeMessageType.Update;
                    await s.OnItemChangedAsync(changedType, template.Id);
                }
                catch (Exception ex)
                {
                    ((IRichReportDesigner)this).HandleException(ex);
                }
            });
        }

        void IRichReportDesignerControl.ExecuteWithDispatcher(Action action, DispatcherPriority priority)
        {
            Dispatcher.BeginInvoke(action, priority);
        }

        public Task ExecuteWithDispatcherAsync(Action action, DispatcherPriority priority)
        {
            return Dispatcher.InvokeAsync(action, priority).Task;
        }

        void IRichReportDesigner.HandleException(Exception ex) => OnException(ex);

        void IRichReportDesigner.OnCalculatedDisplayFieldChanged(string fieldName)
        {
            if (Document != null)
                Document.OnCalculatedFieldChanged(fieldName);
            else
                Report?.OnCalculatedFieldChanged(fieldName);

            var calculatedFieldProperty = Document?.CalculatedFieldProperties.FindByName(fieldName)
                ?? Report?.CalculatedFieldProperties.FindByName(fieldName);
            if (calculatedFieldProperty == null) return;

            if (DisplayFields.FindGroupByCategory(RichFieldGroupCategory.CalculatedFields) is not RichDisplayFieldGroup group) return;

            group.AddOrUpdateField(DisplayFieldsBuilder.CreateCalculatedField(calculatedFieldProperty, group));
            group.EnsureVisible();

            var field = group.Fields.FindByFieldProperty(fieldName);
            if (field == null) return;

            Controller.Fields.UpdateDocumentField(field);
            DisplayFields.InvalidateCache();
        }

        void IRichReportDesigner.OnCalculatedDisplayFieldRemoved(string fieldName)
        {
            if (Document != null)
                Document.OnCalculatedFieldRemoved(fieldName);
            else
                Report?.OnCalculatedFieldRemoved(fieldName);

            if (DisplayFields.FindGroupByCategory(RichFieldGroupCategory.CalculatedFields) is not RichDisplayFieldGroup group) return;

            var field = group.Fields.FindByFieldProperty(fieldName);
            if (field == null) return;

            group.RemoveField(field);
            group.EnsureInVisible();
            
            DisplayFields.InvalidateCache();
        }

        bool IRichReportDesigner.CanRemoveCalculatedField(string fieldName)
        {
            var group = DisplayFields.FindGroupByCategory(RichFieldGroupCategory.CalculatedFields);
            if (group == null) return true;

            var field = group.Fields.FindByFieldProperty(fieldName);
            return field == null || !Controller.Fields.IsDocumentContainsField(field);
        }

        void IRichReportDesignerControl.RefreshDisplayFields()
        {
            if (Document != null && Model != null)
            {
                Document.RefreshCalculatedFields();
                BuildDisplayFields(Model, Document);
                return;
            }

            if (Report == null) return;

            Report.RefreshCalculatedFields();
            BuildDisplayFields(Report);
        }

        #endregion
    }
}

using DevExpress.Data.Controls.ExpressionEditor;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.UI.Native;
using DevExpress.Office.Utils;
using DevExpress.Utils.Serializing;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Serialization;
using DevExpress.Xpf.ExpressionEditor;
using DevExpress.Xpf.Printing;
using DevExpress.Xpf.RichEdit;
using DevExpress.Xpf.RichEdit.Localization;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Layout;
using DevExpress.XtraRichEdit.API.Native;
using DevExpress.XtraRichEdit.Localization;
using DevExpress.XtraRichEdit.Services;
using ISoft.Core.UI.Helpers;
using ISoft.Printing.Core.Xpf.Helpers;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Expressions;
using ISoft.RichEdit.Localization;
using ISoft.RichReports.Abstractions.Editor;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Designer;
using ISoft.RichReports.Models;
using ISoft.RichReports.Services.Editor.Implementations;
using ISoft.Utils.Helpers;
using ISoft.Utils.Localization;
using ISoft.Wpf.RichReports.Editor.Commands;
using ISoft.Wpf.RichReports.Editor.Keyboards;
using ISoft.Wpf.RichReports.Editor.Services;
using ISoft.Wpf.RichReports.Localization;
using ISoft.Wpf.RichReports.ViewModels;
using ISoft.Wpf.RichReports.Views;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ISoft.Wpf.RichReports.Controls
{
    /// <summary>
    /// represent a internal hosted rich editor thats inhert from devexpress wpf richeditcontrol
    /// </summary>
    public class RichReportDesignerEditorControl : RichEditControl, IRichReportDesignerEditor, IRichReportDesignerInnerEditor
    {
        private const string SerilizationId = "RichReportDesignerEditor_Ctrl";

        public static readonly DependencyProperty XpfCommandProviderProperty;
        public static readonly DependencyProperty FieldHighlightingEnabledProperty;

        static RichReportDesignerEditorControl() 
        {
            XpfRichEditLocalizer.Active = new XpfRichEditControlLocalizer();
            XtraRichEditLocalizer.Active = new XtraRichEditControlLocalizer();

            //RichEditControlCompatibility.

            DependencyPropertyRegistrator<RichReportDesignerEditorControl>
             .New()
             .Register(nameof(FieldHighlightingEnabled), out FieldHighlightingEnabledProperty, false, d => d.OnFieldHighlightingEnabledChanged())
             .Register<XpfRichCommandProvider>(nameof(XpfCommandProvider), out XpfCommandProviderProperty, null)
             .OverrideMetadata(DXSerializer.EnabledProperty, true)
             .OverrideMetadata(DXSerializer.SerializationIDProperty, SerilizationId);
        }

        public RichReportDesignerEditorControl() : base()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            
            keyboardGuard = new RichEditFieldKeyboardGuard(this);
            XpfCommandProvider = new XpfRichCommandProvider(this);
        }

        #region Proprties

        private RichEditFieldKeyboardGuard keyboardGuard;

        public XpfRichCommandProvider XpfCommandProvider
        {
            get => (XpfRichCommandProvider)GetValue(XpfCommandProviderProperty);
            set => SetValue(XpfCommandProviderProperty, value);
        }

        [XtraSerializableProperty()]
        public bool FieldHighlightingEnabled
        {
            get => (bool)GetValue(FieldHighlightingEnabledProperty);
            set => SetValue(FieldHighlightingEnabledProperty, value);
        }

        public bool IsInDesignMode => DesignerProperties.GetIsInDesignMode(this);

        public bool IsSelectionInMainDocument => !IsSelectionInTextBox && !IsSelectionInHeaderOrFooter && !IsSelectionInComment;

        #endregion

        #region Ovverides
        public new static RichReportDesignerEditorControl GetRichEdit(DependencyObject element)
        {
            return (RichReportDesignerEditorControl)element.GetValue(RichEditProperty);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ConfigureDefaultBehavior();
        }

        protected override void AddServicesPlatformSpecific()
        {
            base.AddServicesPlatformSpecific();

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                ReplaceService<IRichEditCommandFactoryService>(new RichEditorCommandsFactoryService(this));
                AddService(typeof(IRichEditExpressionContextFactoryService), new RichEditExpressionContextFactoryService(this, ExpressionEditorContextHelper.GetContext));
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                XpfCommandProvider.Dispose();
                if(keyboardGuard != null)
                {
                    keyboardGuard.UnInstall();
                    keyboardGuard = null;
                }
            }

            base.Dispose(disposing);
        }

        protected override void ShowDXDialog(
            UserControl form,
            FrameworkElement rootElement,
            DialogClosedDelegate onDialogClosed,
            string title,
            ResizeMode resizeMode,
            Func<bool> onOkClickDelegate = null)
        {
            if (form != null)
            {
                form.FlowDirection = IsParentRightToLeft() ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            }

            base.ShowDXDialog(form, rootElement, onDialogClosed, title, resizeMode, onOkClickDelegate);
        }
        #endregion

        #region Actions

        internal void ConfigureDefaultBehavior()
        {
            var isRightToLeft = IsParentRightToLeft();

            BeginUpdate();
            try
            {
                DocumentViewDirection = isRightToLeft ? DocumentViewDirection.RightToLeft : DocumentViewDirection.LeftToRight;
                Options.Fields.HighlightMode = FieldsHighlightMode.Never;
                //Options.Fields.HighlightColor = Color.White;

                Options.Fields.UpdateFieldsOnPaste = true;
                Options.Fields.UpdateFieldsInTextBoxes = true;
                Options.Fields.UseCurrentCultureDateTimeFormat = false;
                Options.Fields.ThrowExceptionOnInvalidFormatSwitch = true;

                Options.Behavior.KeepTextHighlightingOnClearFormatting = true;
                Options.Behavior.ForeColorSource = RichEditBaseValueSource.Auto;
                Options.Behavior.FontSource = RichEditBaseValueSource.Auto;

                Options.Behavior.ShowPopupMenu = DocumentCapability.Enabled;
                Options.Behavior.RightToLeftTextDirection = DocumentCapability.Enabled;

                //BehaviorOptions.Zooming = DocumentCapability.Enabled;
                //BehaviorOptions.MinZoomFactor = 0.1f;
                //BehaviorOptions.MaxZoomFactor = 5f;

                Options.Behavior.Zooming = DocumentCapability.Enabled;
                Options.Behavior.MinZoomFactor = 0.1f;
                Options.Behavior.MaxZoomFactor = 5f;
                Options.MailMerge.ViewMergedData = false;
               
                ConfigureDocumentDefaultProperties(isRightToLeft);
            }
            finally
            {
                EndUpdate();
            }
        }

        internal void ConfigureDocumentDefaultProperties(bool isRightToLeft)
        {
            // Set default character formatting (font)
            Document.DefaultCharacterProperties.FontName = ThemeFontsHelper.TajawalFontName;
            Document.DefaultCharacterProperties.FontSize = 12;

            Document.DefaultTableProperties.RightToLeftTableLayout = isRightToLeft;

            // Set default paragraph formatting (layout)
            Document.DefaultParagraphProperties.LineSpacingType = ParagraphLineSpacing.Sesquialteral;
            Document.DefaultParagraphProperties.RightToLeft = isRightToLeft;
        }

        public void ExportToImage(Stream stream)
        {
            ExportToImage(stream, new ImageExportOptions());
        }

        public void ExportToImage(Stream stream, ImageExportOptions imageExportOptions)
        {
            this.ExecuteLinkActionWithDispose(delegate (LegacyPrintableComponentLink link)
            {
                link.ExportToImage(stream, imageExportOptions);
            });
        }

        public byte[] ExportToImage()
        {
            return StreamSerializationHelper.SerializeToByte(ExportToImage);
        }

        public DocumentPosition GetDropPosition(System.Drawing.Point point)
        {
            System.Drawing.Point documentPoint = Units.PixelsToDocuments(point, DpiX, DpiY);
            DocumentPosition position = GetPositionFromPoint(documentPoint);

            if (position != null)
                return position;

            return GetHitTestElementPosition(point);
        }

        public DocumentPosition GetHitTestElementPosition(System.Drawing.Point point)
        {
            PageLayoutPosition layoutPosition = ActiveView.GetDocumentLayoutPosition(point);

            if (layoutPosition == null)
                return null;

            LayoutPage page = DocumentLayout.GetPage(layoutPosition.PageIndex);
            if (page == null)
                return null;

            var hitTest = new HitTestManager(DocumentLayout);
            RichEditHitTestResult result = hitTest.HitTest(page, layoutPosition.Position);

            if (result?.LayoutElement is not RangedLayoutElement element)
                return null;

            var box = element as Box;

            // Use Start, not End, to avoid spilling into the next cell/row
            return Document.GetActiveSubDocument().GetPositionFromFixedRange(element.Range, box?.RightToLeft);
        }

        public DocumentPosition GetLayoutElementPosition(RangedLayoutElement element)
        {
            var subDocument = DocumentLayout.BeginUpdateDocument(element);
            try
            {
                var box = element as Box;
                return subDocument.GetPositionFromFixedRange(element.Range, box?.RightToLeft);
            }
            finally
            {
                DocumentLayout.EndUpdateDocument(subDocument);
            }
        }

        public RichEditBrushBase CreateBrush(System.Drawing.Color color)
        {
            return new RichEditBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
        }

        public RichEditPenBase CreatePen(System.Drawing.Color color, int thickness)
        {
            return new RichEditPen(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B), thickness);
        }
        #endregion

        #region IRichReportDesignerEditor

        IRichReportDesigner IRichReportDesignerEditor.Designer => RichReportDesignerControl.GetDesigner(this);

        void IRichReportDesignerEditor.ShowCalculatedFieldsForm()
        {
            RichCalculatedFieldsEditorViewModel viewModel = RichCalculatedFieldsEditorViewModel.Create(this);

            RichCalculatedFieldsEditorForm view = new()
            {
                DataContext = viewModel
            };

            ShowDialog(view, null, RichEditFormTitles.CalculatedFieldsEditor);
        }

        void IRichReportDesignerEditor.ShowCalculatedFieldModelForm(RichReportCalculatedFieldModel model, IRichReportCalculatedFieldModelOwner owner)
        {
            ExpressionEditorContext context = GetService<IRichEditExpressionContextFactoryService>().Create();
            RichCalculatedFieldForm view = new(context, model, owner);

            async void onDialogClosed(bool? dialogResult)
            {
                if (dialogResult.HasValue && dialogResult.Value)
                {
                    await owner.SaveAsync(model);
                }
            }

            ShowDialog(view, this, onDialogClosed, RichEditFormTitles.CalculatedField);
        }

        #endregion

        #region IRichReportDesignerEditorSurface
        bool IRichReportDesignerInnerEditor.HasChanged => Modified;

        DevExpress.XtraRichEdit.API.Native.Document IRichReportDesignerInnerEditor.Document => Document;

        bool IRichReportDesignerInnerEditor.LoadDocumentOrCreateNew(byte[] content)
            => content == null ? CreateNewDocument(false) : LoadDocumentTemplate(content);

        byte[] IRichReportDesignerInnerEditor.GetDocumentThumbnail() => ExportToImage();

        byte[] IRichReportDesignerInnerEditor.Save() => SaveDocument(DocumentFormat.Rtf);

        void IRichReportDesignerInnerEditor.UpdateChangeState(bool change) => Modified = change;
        #endregion

        #region Privet Actions

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            XpfCommandProvider.Invalidate();
            XpfCommandProvider.Initialize();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            XpfCommandProvider.Invalidate();
        }

        protected bool IsParentRightToLeft()
        {
            return RichReportDesignerControl.GetDesigner(this)?.With(x => x as IRichReportDesignerControl)?.IsRightToLeft ?? FlowDirectionHelper.IsRightToLeft();
        }

        public void OnFieldHighlightingEnabledChanged()
        {
            if(!FieldHighlightingEnabled)
            {
                RichReportDesignerControl.GetDesigner(this).ClearFieldsHighlights();
            }
            else
            {
                RichReportDesignerControl.GetDesigner(this).HighlightsFields();
            }
        }

        
        #endregion
    }
}

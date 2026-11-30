using DevExpress.Xpf.Accordion;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Layout;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Designer.Fields;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Controls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ISoft.Wpf.RichReports.Controllers
{
    /// <summary>
    /// Owns all editor-side interactions for the rich report designer:
    /// editor lifecycle wiring, focus management, and field drag-and-drop
    /// from the fields panel into the editor.
    /// </summary>
    internal sealed class RichDesignerEditorController
    {
        private const string FieldDropFormat = "RichFieldDropFormate"; // keep the string value!

        private readonly RichReportDesignerControl _designer;

        private RichReportDesignerFieldsPanel _fieldsPanel;
        private RichReportDesignerEditorControl _editor;

        private Point _dragStartPoint;
        private IRichDisplayField _draggedField;

        public RichDesignerEditorController(RichReportDesignerControl designer)
        {
            ArgumentGuardHelper.ArgumentNotNull(designer, nameof(designer));
            _designer = designer;
        }

        /// <summary>Full install: editor lifecycle + drag-drop from fields panel.</summary>
        public void Install(RichReportDesignerFieldsPanel fieldsPanel, RichReportDesignerEditorControl editorControl)
        {
            Uninstall();

            _fieldsPanel = fieldsPanel;
            _editor = editorControl;

            AttachToEditor();
            AttachToFieldsPanel();
        }

        public void Uninstall()
        {
            DetachFromEditor();
            DetachFromFieldsPanel();

            _fieldsPanel = null;
            _editor = null;
            _draggedField = null;
        }

        #region Attach / Detach

        private void AttachToEditor()
        {
            if (_editor == null) return;

            _editor.Loaded += OnEditorLoaded;
            _editor.CalculateDocumentVariable += OnEditorCalculateDocumentVariable;
            _editor.InitializeDocument += OnEditorInitializeDocument;
            _editor.DocumentLoaded += OnEditorDocumentLoaded;
            _editor.BeforePagePaint += OnEditorBeforePagePaint;

            _editor.DragEnter += OnEditorDragEnter;
            _editor.DragOver += OnEditorDragOver;
            _editor.Drop += OnEditorDrop;
        }

        private void DetachFromEditor()
        {
            if (_editor == null) return;

            _editor.Loaded -= OnEditorLoaded;
            _editor.CalculateDocumentVariable -= OnEditorCalculateDocumentVariable;
            _editor.InitializeDocument -= OnEditorInitializeDocument;
            _editor.DocumentLoaded -= OnEditorDocumentLoaded;
            _editor.BeforePagePaint -= OnEditorBeforePagePaint;

            _editor.DragEnter -= OnEditorDragEnter;
            _editor.DragOver -= OnEditorDragOver;
            _editor.Drop -= OnEditorDrop;
        }

        private void AttachToFieldsPanel()
        {
            if (_fieldsPanel == null) return;

            _fieldsPanel.PreviewMouseLeftButtonDown += OnFieldsPanelMouseLeftButtonDown;
            _fieldsPanel.PreviewMouseMove += OnFieldsPanelMouseMove;
            _fieldsPanel.PreviewMouseDoubleClick += OnFieldsPanelMouseDoubleClick;
        }

        private void DetachFromFieldsPanel()
        {
            if (_fieldsPanel == null) return;

            _fieldsPanel.PreviewMouseLeftButtonDown -= OnFieldsPanelMouseLeftButtonDown;
            _fieldsPanel.PreviewMouseMove -= OnFieldsPanelMouseMove;
            _fieldsPanel.PreviewMouseDoubleClick -= OnFieldsPanelMouseDoubleClick;
        }

        #endregion

        #region Editor lifecycle handlers

        private void OnEditorLoaded(object sender, RoutedEventArgs e)
            => SetEditorFocus();

        private void OnEditorDocumentLoaded(object sender, EventArgs e)
            => _designer.HighlightsFields();

        private void OnEditorInitializeDocument(object sender, EventArgs e)
            => _editor.ConfigureDocumentDefaultProperties(_designer.FlowDirection.IsRightToLeft());

        private void OnEditorCalculateDocumentVariable(object sender, CalculateDocumentVariableEventArgs e)
            => _designer.GetService<IRichEditDocumentVariablePropertiesManagerService>()?.Calculate(e);

        // can be invoked by _editor.Refresh()
        private void OnEditorBeforePagePaint(object sender, BeforePagePaintEventArgs e)
        {
            // Only apply custom drawing to the screen, not the printer
            if (e.CanvasOwnerType != CanvasOwnerType.Control || !_designer.IsReady)
                return;

            e.Painter = new PagePainter();
        }

        #endregion

        #region Drag & Drop — source: fields panel

        private void OnFieldsPanelMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
            _draggedField = FindAccordionItem(e.OriginalSource as DependencyObject)?.DataContext as IRichDisplayField;
        }

        private void OnFieldsPanelMouseMove(object sender, MouseEventArgs e)
        {
            if (_draggedField == null || e.LeftButton != MouseButtonState.Pressed) return;
            if (!DragDropHelper.ShouldStartDrag(_dragStartPoint, e.GetPosition(null))) return;

            var field = _draggedField;
            _draggedField = null; // consume so subsequent moves don't restart the drag

            DragDrop.DoDragDrop(_fieldsPanel, new DataObject(FieldDropFormat, field), DragDropEffects.Copy);
        }

        private void OnFieldsPanelMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FindAccordionItem(e.OriginalSource as DependencyObject)?.DataContext is not IRichDisplayField field)
                return; // header / scrollbar / empty area → let the accordion handle it

            _draggedField = null; // prevent an accidental drag after a double-click
            e.Handled = true;
            InsertDocumentField(field);
        }

        #endregion

        #region Drag & Drop — target: editor

        private void OnEditorDragEnter(object sender, DragEventArgs e)
            => _editor.Focus();

        private void OnEditorDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;

            if (!TryGetField(e.Data, out _))
            {
                e.Effects = DragDropEffects.None;
                return;
            }

            var point = e.GetPosition(_editor);
            var caret = _editor.GetDropPosition(new System.Drawing.Point((int)point.X, (int)point.Y));
            if (caret == null)
            {
                e.Effects = DragDropEffects.None;
                return;
            }

            _editor.Document.CaretPosition = caret;
            _editor.ScrollToCaret();
            e.Effects = DragDropEffects.Copy;
        }

        private void OnEditorDrop(object sender, DragEventArgs e)
        {
            e.Handled = true;

            if (TryGetField(e.Data, out var field))
                InsertDocumentField(field);
        }

        private void InsertDocumentField(IRichDisplayField field)
        {
            _editor.Focus();
            _designer.InsertField(field);
        }

        #endregion

        #region Helpers

        private void SetEditorFocus() => _editor?.FocusKeyCodeTextBox();

        private static bool TryGetField(IDataObject data, out IRichDisplayField field)
        {
            field = data != null && data.GetDataPresent(FieldDropFormat)
                ? data.GetData(FieldDropFormat) as IRichDisplayField
                : null;

            return field != null;
        }

        private static AccordionItem FindAccordionItem(DependencyObject source)
        {
            for (var node = source; node != null; node = VisualTreeHelper.GetParent(node))
            {
                if (node is ScrollViewer) return null; // inside the content area, not the item
                if (node is AccordionItem item) return item;
            }
            return null;
        }

        #endregion
    }
}

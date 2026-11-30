using DevExpress.XtraRichEdit.API.Native;
using ISoft.Mvvm.Helpers;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Extensions;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Designer.Fields;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Controls;
using System;
using System.Drawing;

namespace ISoft.Wpf.RichReports.Controllers
{
    internal sealed class RichDesignerFieldController
    {
        private readonly IRichReportDesignerControl _designer;

        private Document Document => _designer.InnerEditor.Document;

        private IRichEditDocumentFieldManagerService FieldManagerService => _designer.GetService<IRichEditDocumentFieldManagerService>();

        private bool HighlightingEnabled => _designer.InnerEditor.FieldHighlightingEnabled;

        public RichDesignerFieldController(IRichReportDesignerControl designer)
        {
            _designer = designer ?? throw new ArgumentNullException(nameof(designer));
        }

        #region Public API — Formatting

        public void ClearHighlightsFields()
        {
            Document.ExecuteOperation(doc =>
            {
                FieldManagerService.ExecuteWithDocumentFields(doc, (sd, result) =>
                {
                    result.Field.Update();

                    var display = _designer.DisplayFields.FindField(result.FieldCode);
                    if (display != null)
                    {
                        ClearFieldHighlight(sd, result.Field, display.BackgroundColor);
                    }
                });
            });
        }

        public void HighlightsFields()
        {
            if (!HighlightingEnabled) return;

            Document.ExecuteOperation(doc =>
            {
                FieldManagerService.ExecuteWithDocumentFields(doc, (sd, result) =>
                {
                    result.Field.Update();

                    var display = _designer.DisplayFields.FindField(result.FieldCode);
                    if (display != null)
                    {
                        SetFieldHighlight(sd, result.Field, display.BackgroundColor);
                    }
                });
            });
        }

        /// <summary>Returns true if the given field (by FieldKey) exists in the document.</summary>
        public bool IsDocumentContainsField(IRichDisplayField displayField)
            => displayField != null
               && FieldManagerService.IsDocumentContainsField(Document, displayField);

        /// <summary>Re-applies formatting for a single field across all its occurrences.</summary>
        public void UpdateDocumentField(IRichDisplayField displayField)
        {
            if (displayField == null) return;

            Document.ExecuteOperation(doc =>
            {
                var matches = FieldManagerService.FindDocumentFields(doc, displayField);

                foreach (var result in matches)
                {
                    result.Field.Update();
                    SetFieldHighlight(result.Field, displayField.BackgroundColor);
                }
            });
        }

        #endregion

        #region Public API — Insertion

        /// <summary>Inserts a field at the current caret position.</summary>
        public void InsertFieldAtCaretPosition(IRichDisplayField field)
            => InsertField(field, Document.CaretPosition);

        /// <summary>Inserts a field at an explicit document position (used by drag &amp; drop).</summary>
        public void InsertField(IRichDisplayField field, DocumentPosition position)
        {
            if (field == null) throw new ArgumentNullException(nameof(field));
            if (position == null) return;

            if (field.PreventMultipleInsertion && IsDocumentContainsField(field))
            {
                NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldDuplicateInDocument);
                return;
            }

            if (field.IsDetailField)
                InsertDetailField(field, position);
            else
                InsertFieldAtPosition(position, field);
        }

        #endregion

        #region Private — Formatting helpers

        private void ClearFieldHighlight(SubDocument sd, Field field, Color color)
        {
            var parentOrField = field.GetTopLevelParent();
            ClearHighlight(sd, parentOrField.ResultRange, color);
        }

        private void SetFieldHighlight(Field field, Color color)
        {
            var parentOrField = field.GetTopLevelParent();
            UpdateHighlight(parentOrField.ResultRange, color);
        }

        private void SetFieldHighlight(SubDocument sd, Field field, Color color)
        {
            var parentOrField = field.GetTopLevelParent();
            UpdateHighlight(sd, parentOrField.ResultRange, color);
        }

        /// <summary>Applies a highlight color to a range (no-op if range or highlighting disabled).</summary>
        private void UpdateHighlight(DocumentRange range, Color color)
        {
            if (range == null || !HighlightingEnabled) return;

            range.DoWithSubDocument(d =>
            {
                UpdateHighlight(d, range, color);
            });
        }

        private void UpdateHighlight(SubDocument sd, DocumentRange range, Color color)
        {
            if (range == null || !HighlightingEnabled) return;

            var cp = sd.BeginUpdateCharacters(range);
            try
            {
                cp.HighlightColor = color;
            }
            finally
            {
                sd.EndUpdateCharacters(cp);
            }
        }

        private void ClearHighlight(DocumentRange range, Color color)
        {
            if (range == null) return;

            range.DoWithSubDocument(d =>
            {
               ClearHighlight(d, range, color);
            });
        }

        private void ClearHighlight(SubDocument sd,DocumentRange range, Color color)
        {
            if (range == null) return;

            var cp = sd.BeginUpdateCharacters(range);
            try
            {
                cp.HighlightColor = cp.HighlightColor == color ? sd.PageBackColor : cp.BackColor;
            }
            finally
            {
                sd.EndUpdateCharacters(cp);
            }
        }
        #endregion

        #region Private — Insertion core

        /// <summary>
        /// Detail (collection) fields must live inside a table cell, and all data
        /// fields sharing a row must use the same DataMember.
        /// </summary>
        private void InsertDetailField(IRichDisplayField field, DocumentPosition position)
        {
            var cell = position.WithSubDocument(d => d.Tables).GetTableCell(position);
            if (cell == null)
            {
                NotificationManagerHelper.ShowError(RichFieldDisplayErrors.FieldMustBeInTable);
                return;
            }

            if (FieldManagerService.RowHasDifferentDataTables(cell.Row, field.DataMember))
            {
                NotificationManagerHelper.ShowError(RichFieldDisplayErrors.TableRowDiffrentDataMembers);
                return;
            }

            InsertFieldAtPosition(position, field);
        }

        /// <summary>
        /// Inserts the field next to any existing field it overlaps, separating them
        /// with a space. Falls back to a plain insertion when no overlap is found.
        /// </summary>
        private void InsertFieldAtPosition(DocumentPosition position, IRichDisplayField displayField)
        {
            ArgumentGuardHelper.ArgumentNotNull(position, nameof(position));
            ArgumentGuardHelper.ArgumentNotNull(displayField, nameof(displayField));

            // 1. If the drop position lands inside an existing field, insert next to it.
            var existing = position.FindFieldContainsPosition();
            var target = existing == null
                ? position
                : ResolvePositionAroundExisting(existing, position);

            // must execute in block
            Document.ExecuteOperation(doc =>
            {
                // 2. Create the field.
                var field = CreateField(target, displayField)
                    ?? throw new InvalidOperationException(
                        $"Failed to create a document field of type {displayField.FieldType}.");

                // 3. Surround with spaces and refresh.
                var endRange = field.Range.WithSubDocument(d =>
                {
                    d.InsertSingleLineText(field.Range.Start, " ");
                    return d.InsertSingleLineText(field.Range.End, " ");
                });

                field.Update();
                SetFieldHighlight(field, displayField.BackgroundColor);

                doc.CaretPosition = endRange.End;
            });
        }

        /// <summary>
        /// When dropping onto an existing field, inserts a separating space on the
        /// side closest to the drop point and returns the new insertion position.
        /// </summary>
        private static DocumentPosition ResolvePositionAroundExisting(Field existing, DocumentPosition dropPosition)
        {
            int dropIndex = dropPosition.ToInt();
            int visibleStart = existing.ResultRange.Start.ToInt();
            int visibleMid = visibleStart + (existing.ResultRange.Length / 2);

            return dropIndex <= visibleMid ? existing.Range.Start : existing.Range.End;
        }

        private Field CreateField(DocumentPosition position, IRichDisplayField displayField)
            => FieldManagerService.CreateFieldWithOptions(position, displayField.CreateFieldOptions());

        #endregion
    }
}

using DevExpress.XtraRichEdit.API.Native;
using System;
using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Native
{
    public static class RichDocumentDiscovery
    {
        /// <summary>The header/footer variants we inspect, in a stable order.</summary>
        private static readonly HeaderFooterType[] HeaderFooterTypes =
        [
            HeaderFooterType.First,
            HeaderFooterType.Odd,
            HeaderFooterType.Even
        ];

        private sealed class RichNativeFieldInfo : IRichDocField
        {
            public RichNativeFieldInfo(Field field, SubDocumentType documentType, bool scanTextboxSubDocument = true)
            {
                Field = field;
                DocumentType = documentType;
            }

            public Field Field { get; }
            public SubDocumentType DocumentType { get; }
        }

        #region Public API

        /// <summary>
        /// Collects fields from the document according to the specified scope,
        /// including fields nested inside text boxes on the body, headers and footers.
        /// </summary>
        public static IRichFieldCollection GetFields(
            this Document document,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            var results = new RichFieldCollection();
            if (document == null) return results;

            ForEachSubDocument(document, scope, sd => AddFields(sd, results));
            return results;
        }

        /// <summary>
        /// Collects tables from the document according to the specified scope,
        /// including tables nested inside text boxes on the body, headers and footers.
        /// </summary>
        public static IList<Table> GetTables(
            this Document document,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            var results = new List<Table>();
            if (document == null) return results;

            ForEachSubDocument(document, scope, sd => AddTables(sd, results));
            return results;
        }

        /// <summary>
        /// Runs <paramref name="action"/> against every in-scope sub-document
        /// (body, headers, footers) and the sub-document of every text box they contain.
        /// </summary>
        public static void ProcessSubDocuments(
            this Document document,
            Action<SubDocument> action,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (action == null) throw new ArgumentNullException(nameof(action));

            ForEachSubDocument(document, scope, action);
        }

        /// <summary>
        /// Runs <paramref name="action"/> against every in-scope sub-document
        /// (including text boxes) and returns the projected results.
        /// </summary>
        public static List<TR> ProcessSubDocumentsWithResult<TR>(
            this Document document,
            Func<SubDocument, TR> action,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (action == null) throw new ArgumentNullException(nameof(action));

            var results = new List<TR>();
            ForEachSubDocument(document, scope, sd => results.Add(action(sd)));
            return results;
        }

        /// <summary>
        /// Returns the sub-document types whose content satisfies
        /// <paramref name="predicate"/>. Since SubDocument instances are only valid
        /// inside the update window, only their type is returned, not the object.
        /// </summary>
        public static List<SubDocumentType> FindSubDocuments(
            this Document document,
            Func<SubDocument, bool> predicate,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));

            var hits = new List<SubDocumentType>();
            ForEachSubDocument(document, scope, sd =>
            {
                if (predicate(sd))
                    hits.Add(sd.GetSubDocumentType());   // captured NOW, while still open
            });
            return hits;
        }

        /// <summary>
        /// Returns <c>true</c> if any in-scope sub-document (including text boxes)
        /// satisfies <paramref name="predicate"/>. The predicate must do all its
        /// inspection inside the call — it must not retain the SubDocument.
        /// </summary>
        public static bool AnySubDocument(
            this Document document,
            Func<SubDocument, bool> predicate,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All )
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));

            bool found = false;
            ForEachSubDocument(document, scope, sd =>
            {
                if (!found && predicate(sd))
                    found = true;
            });
            return found;
        }

        /// <summary>True as soon as any in-scope sub-document matches; short-circuits.</summary>
        public static bool AnySubDocumentWhile(
            this Document document,
            Func<SubDocument, bool> predicate,
            RichDocumentSearchScope scope = RichDocumentSearchScope.All)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));

            return !ForEachSubDocumentWhile(document, scope, sd => !predicate(sd));
        }
        #endregion

        #region While
        /// <summary>Walks sub-documents; returns <c>false</c> to stop early.</summary>
        private static bool ForEachSubDocumentWhile(
            Document document,
            RichDocumentSearchScope scope,
            Func<SubDocument, bool> visitor)
        {
            bool scanTextboxSubDocument = (scope & RichDocumentSearchScope.TextBox) != 0;

            if ((scope & RichDocumentSearchScope.Body) != 0)
            {
                if (!VisitSubDocumentAndTextBoxesWhile(document, visitor, scanTextboxSubDocument))
                    return false;
            }

            if ((scope & RichDocumentSearchScope.AllHeadersAndFooters) != 0)
            {
                foreach (Section section in document.Sections)
                {
                    foreach (HeaderFooterType type in HeaderFooterTypes)
                    {
                        if (IsHeaderInScope(scope, type))
                        {
                            bool stop = false;
                            ProcessHeaderFooter(section, type, true, sd =>
                            {
                                if (!VisitSubDocumentAndTextBoxesWhile(sd, visitor, scanTextboxSubDocument))
                                    stop = true;
                            });
                            if (stop) return false;
                        }

                        if (IsFooterInScope(scope, type))
                        {
                            bool stop = false;
                            ProcessHeaderFooter(section, type, false, sd =>
                            {
                                if (!VisitSubDocumentAndTextBoxesWhile(sd, visitor, scanTextboxSubDocument))
                                    stop = true;
                            });
                            if (stop) return false;
                        }
                    }
                }
            }

            return true;
        }

        private static bool VisitSubDocumentAndTextBoxesWhile(SubDocument subDoc, Func<SubDocument, bool> visitor, bool scanTextboxSubDocument)
        {
            if (!visitor(subDoc)) return false;

            if (!scanTextboxSubDocument) return true;

            ShapeCollection shapes = subDoc.Shapes;
            for (int i = 0, count = shapes.Count; i < count; i++)
            {
                SubDocument textBoxDoc = shapes[i].ShapeFormat?.TextBox?.Document;
                if (textBoxDoc != null && !visitor(textBoxDoc))
                    return false;
            }

            return true;
        }

        #endregion

        #region Core traversal

        /// <summary>
        /// Visits every in-scope <see cref="SubDocument"/> (body, headers, footers)
        /// plus every text-box sub-document they own.
        /// </summary>
        private static void ForEachSubDocument(
            Document document,
            RichDocumentSearchScope scope,
            Action<SubDocument> action)
        {
            bool scanTextboxSubDocument = (scope & RichDocumentSearchScope.TextBox) != 0;

            // 1. Body
            if ((scope & RichDocumentSearchScope.Body) != 0)
                VisitSubDocumentAndTextBoxes(document, action, scanTextboxSubDocument);

            // 2. Headers & footers across all sections
            if ((scope & RichDocumentSearchScope.AllHeadersAndFooters) != 0)
            {
                foreach (Section section in document.Sections)
                {
                    foreach (HeaderFooterType type in HeaderFooterTypes)
                    {
                        if (IsHeaderInScope(scope, type))
                            ProcessHeaderFooter(section, type, isHeader: true,
                                sd => VisitSubDocumentAndTextBoxes(sd, action, scanTextboxSubDocument));

                        if (IsFooterInScope(scope, type))
                            ProcessHeaderFooter(section, type, isHeader: false,
                                sd => VisitSubDocumentAndTextBoxes(sd, action, scanTextboxSubDocument));
                    }
                }
            }
        }

        /// <summary>
        /// Invokes <paramref name="action"/> on <paramref name="subDoc"/> and then on the
        /// sub-document of every text box anchored in it. Text boxes cannot contain other
        /// text boxes (per DevExpress), so a single level is sufficient.
        /// </summary>
        private static void VisitSubDocumentAndTextBoxes(SubDocument subDoc, Action<SubDocument> action, bool scanTextboxSubDocument)
        {
            action(subDoc);

            if (!scanTextboxSubDocument) return;

            ShapeCollection shapes = subDoc.Shapes;
            for (int i = 0, count = shapes.Count; i < count; i++)
            {
                SubDocument textBoxDoc = shapes[i].ShapeFormat?.TextBox?.Document;
                if (textBoxDoc != null)
                    action(textBoxDoc);
            }
        }

        // ---------------------------------------------------------------- Field / table collection

        private static void AddFields(SubDocument subDoc, RichFieldCollection results)
        {
            SubDocumentType documentType = subDoc.GetSubDocumentType();
            FieldCollection fields = subDoc.Fields;

            for (int i = 0, count = fields.Count; i < count; i++)
                results.Add(new RichNativeFieldInfo(fields[i], documentType));
        }

        private static void AddTables(SubDocument subDoc, List<Table> results)
        {
            TableCollection tables = subDoc.Tables;

            for (int i = 0, count = tables.Count; i < count; i++)
                results.Add(tables[i]);
        }

        // ---------------------------------------------------------------- Scope helpers

        private static bool IsHeaderInScope(RichDocumentSearchScope scope, HeaderFooterType type) => type switch
        {
            HeaderFooterType.First => (scope & RichDocumentSearchScope.HeaderFirst) != 0,
            HeaderFooterType.Odd => (scope & RichDocumentSearchScope.HeaderOdd) != 0,
            HeaderFooterType.Even => (scope & RichDocumentSearchScope.HeaderEven) != 0,
            _ => false,
        };

        private static bool IsFooterInScope(RichDocumentSearchScope scope, HeaderFooterType type) => type switch
        {
            HeaderFooterType.First => (scope & RichDocumentSearchScope.FooterFirst) != 0,
            HeaderFooterType.Odd => (scope & RichDocumentSearchScope.FooterOdd) != 0,
            HeaderFooterType.Even => (scope & RichDocumentSearchScope.FooterEven) != 0,
            _ => false,
        };

        // ---------------------------------------------------------------- Header / footer update

        private static void ProcessHeaderFooter(
            Section section,
            HeaderFooterType type,
            bool isHeader,
            Action<SubDocument> action)
        {
            SubDocument subDoc = null;

            try
            {
                if (isHeader)
                {
                    if (!section.HasHeader(type)) return;
                    subDoc = section.BeginUpdateHeader(type);
                }
                else
                {
                    if (!section.HasFooter(type)) return;
                    subDoc = section.BeginUpdateFooter(type);
                }

                if (subDoc != null)
                    action(subDoc);
            }
            finally
            {
                if (subDoc != null)
                {
                    if (isHeader) section.EndUpdateHeader(subDoc);
                    else section.EndUpdateFooter(subDoc);
                }
            }
        }

        #endregion
    }
}

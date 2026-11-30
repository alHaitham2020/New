using DevExpress.XtraRichEdit.Fields;
using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using System;
using System.Collections.Generic;

namespace ISoft.RichEdit.Documents.Fields
{
    public class RichEditDocumentPropertyField : DocumentPropertyField, IRichEditField
    {
        private string _displayName;

        public string DisplayName => _displayName;

        public string DefaultDisplayName => PropertyName;

        private static readonly Dictionary<string, Func<PieceTable, object>> missiedGetters = CreateMissideGetters();

        private static Dictionary<string, Func<PieceTable, object>> CreateMissideGetters()
        {
            Dictionary<string, Func<PieceTable, object>> dictionary = new Dictionary<string, Func<PieceTable, object>>();
            dictionary.Add(RichDocumentPropertyNames.Version, GetVersion);
            dictionary.Add(RichDocumentPropertyNames.AppVersion, GetAppVersion);
            return dictionary;
        }

        public new static CalculatedFieldBase Create()
        {
            return new RichEditDocumentPropertyField();
        }

        protected override FieldMailMergeType MailMergeType()
        {
            return FieldMailMergeType.MailMerge;
        }

        protected override string GetDefaultMailMergeFieldText()
        {
            string fieldDisplayName = this.CalculateDisplayName();

            if (string.IsNullOrWhiteSpace(fieldDisplayName))
            {
                return GetDefaultInvalidValueText();
            }

            return fieldDisplayName;
        }

        public override void Initialize(PieceTable pieceTable, InstructionCollection switches)
        {
            base.Initialize(pieceTable, switches);

            IRichEditDocumentPropertiesManagerService service = pieceTable.DocumentModel.GetService<IRichEditDocumentPropertiesManagerService>();
            _displayName = service?.GetDisplayName(PropertyName);
        }

        protected override object GetPropertyValue(PieceTable sourcePieceTable)
        {
            // ovverdes to skip this CustomProperties customProperties = sourcePieceTable.DocumentModel.CustomProperties;

            if (!string.IsNullOrEmpty(PropertyName) && missiedGetters.TryGetValue(PropertyName, out var value2))
            {
                return value2(sourcePieceTable);
            }

            if (!string.IsNullOrEmpty(PropertyName) && PropertyGetters.TryGetValue(PropertyName, out var value))
            {
                return value(sourcePieceTable);
            }

            return null;
        }

        protected static object GetVersion(PieceTable pieceTable)
        {
            return pieceTable.DocumentModel.DocumentProperties.Version;
        }

        protected static object GetAppVersion(PieceTable pieceTable)
        {
            return pieceTable.DocumentModel.DocumentProperties.AppVersion;
        }
    }
}

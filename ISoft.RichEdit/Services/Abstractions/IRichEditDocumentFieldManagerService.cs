using DevExpress.XtraRichEdit.API.Native;
using ISoft.Office.Images;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Options;
using ISoft.RichEdit.Fields.Search;
using System;
using System.Collections.Generic;
namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentFieldManagerService
    {
        Field CreateFieldWithCommonOptions(DocumentPosition position, RichEditFieldType fieldType, string firstArgument, RichEditFieldFormat? format = null);

        Field CreateDateField(DocumentPosition position, RichEditFieldFormat? format = null);

        Field CreateTimeField(DocumentPosition position, RichEditFieldFormat? format = null);

        Field CreateFieldInCell(TableCell cell, IRichFieldCode fieldCode, bool atStart);

        Field CreateIfField(DocumentPosition position, string expression, string trueText, string falseText);

        Field CreateMergeField(DocumentPosition position, string fieldPath, RichEditFieldFormat? format = null);

        Field CreateMergePictureField(DocumentPosition position, string fieldPath);

        Field CreateNumPagesField(DocumentPosition position);

        Field CreatePageField(DocumentPosition position);

        Field CreateTableEndField(DocumentPosition position, string tableName);

        Field CreateTableStartField(DocumentPosition position, string tableName);

        Field CreateFieldWithOptions(DocumentPosition position, object options);

        Field CreatePictureField(DocumentPosition position, string uri);

        Field CreatePictureField(DocumentPosition position, RichIncludePictureFieldOptions options);

        Field CreatePictureFieldFromImageUri(DocumentPosition position, ImageUri uri);

        Field CreateMergePictureField(DocumentPosition position, RichMergeFieldOptions mergeFieldOptions, RichIncludePictureFieldOptions pictureFieldOptions);

        Field CreateNestedField(DocumentPosition position, RichNestedFieldOptions options);

        Field CreateDateField(DocumentPosition position, RichDateBasedFieldOptions options);

        void UpdateFieldFormat(Document document, Field field, RichEditFieldFormatType formatType, string format);

        string ExtractDataTableName(TableRow row);

        IRichFieldFindResultCollection FindDataTableMergeFields(Document document);

        IRichFieldFindResultCollection FindMergeFields(Document document);

        IRichFieldFindResultCollection FindRowStartEndFields(TableRow row);

        IRichFieldFindResultCollection FindTableEndFields(Document document);

        IRichFieldFindResultCollection FindTableStartFields(Document document);

        List<string> GetAllDataTablesName(Document document);

        List<string> GetAllMergeDataFieldPaths(Document document);

        IRichFieldCode GetFieldCode(string rawCode);

        IRichFieldCode GetFieldCode(SubDocument doc, DocumentRange range);

        string GetFieldFormat(Document document, Field field);

        RichEditFieldType GetFieldType(string rawCode);

        bool RowHasDataTableFields(TableRow row);

        bool TableHasDifferentDataTables(Table table, string sourceTableName);

        bool HasFormat(Document document, Field field, string format);

        bool IsValidFieldCode(string rawCode);

        void RemoveAllMergeFields(Document document);

        void RemoveField(Document document, Field field);

        void RemoveFieldFormat(Document document, Field field);

        void RemoveFieldsByType(Document document, RichEditFieldType fieldType);

        bool RowHasTableRegions(Document document, TableRow row, string collectionPath);

        IRichFieldFindResultCollection FindCellFields(TableCell cell);

        IRichFieldFindResultCollection FindAllDocumentFields(Document document);

        IRichFieldFindResultCollection FindRowFields(TableRow row);

        IRichFieldFindResultCollection FindTableFields(Table table);

        IRichFieldFindResultCollection FindFieldsAtRange(DocumentRange range);

        IRichFieldFindResultCollection FindDocumentFields(Document document, Func<IRichFieldCode, bool> filter, RichDocumentSearchScope scope = RichDocumentSearchScope.All);

        IRichFieldFindResultCollection FindDocumentFields(Document document, RichDocumentSearchScope scope);

        void ExecuteWithDocumentFields(Document document, Action<SubDocument, IRichFieldFindResult> action, RichDocumentSearchScope scope = RichDocumentSearchScope.All);

        void ExecuteWithDocumentFields(Document document, Func<IRichFieldCode, bool> filter, Action<SubDocument, IRichFieldFindResult> action, RichDocumentSearchScope scope = RichDocumentSearchScope.All);

        bool IsDocumentContainsField(Document document, Func<IRichFieldCode, bool> filter, RichDocumentSearchScope scope = RichDocumentSearchScope.All);

        bool RowHasDifferentDataTables(TableRow row, string sourceTableName);

        IRichFieldCode GetFieldCode(Field field);

        RichEditFieldType GetFieldType(Field field);

        void UpdateAllFields(Document document);

        void UpdateFieldFormat(Document document, Field field, RichEditFieldFormat format);

        void UpdateMergeFieldPath(Document document, Field field, string newPath);

        Field GetSelectedField(Document document);

        void RemoveSelectedField(Document document);

        void UpdateFieldArgument(Document document, Field field, int index, string newArg);

        void UpdateFieldSwitch(Document document, Field field, string switchCode, string switchValue);

        void UpdateSwitchValue(Document document, Field field, string switchCode, string newValue, bool addIfMissing = true);

    }
}

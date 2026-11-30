using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.Fields.Options;

namespace ISoft.RichEdit.Fields.Codes
{
    public interface IRichFieldCodeBuilder
    {
        IRichFieldCode CreateFieldWithOptions(object options);

        IRichFieldCode CreateFieldWithCommonOptions(RichEditFieldType fieldType, string firstArguemnt, RichEditFieldFormat? format = null);

        IRichFieldCode CreateIfField(string expression1, string cmOperator, string expression2);

        IRichFieldCode CreateMergeField(string fieldPath, RichEditFieldFormat? format = null);

        IRichFieldCode CreateDocumentPropertyField(string propertyName, RichEditFieldFormat? format = null);

        IRichFieldCode CreateCustomPropertyField(string propertyName, RichEditFieldFormat? format = null);

        IRichFieldCode CreateDocumentVariableField(string variableName, RichEditFieldFormat? format = null);

        IRichFieldCode CreateTableEnd(string collectionPath);

        IRichFieldCode CreateTableStart(string collectionPath);

        IRichFieldCode CreateNumPagesField();

        IRichFieldCode CreatePageField();

        IRichFieldCode CreatePictureField(string uri);

        IRichFieldCode CreateMergeField(RichMergeFieldOptions options);

        IRichFieldCode CreateDocumentPropertyField(RichDocPropertyFieldOptions options);

        IRichFieldCode CreateCustomPropertyField(RichDocCustomPropertyFieldOptions options);

        IRichFieldCode CreateDocumentVariableField(RichDocVariableFieldOptions options);

        IRichFieldCode CreateIfField(RichIfFieldOptions options);

        IRichFieldCode CreateDateField(RichDateBasedFieldOptions options);

        IRichFieldCode CreateDateField(RichEditFieldFormat? format = null);

        IRichFieldCode CreateTimeField(RichEditFieldFormat? format = null);

        IRichFieldCode CreatePictureField(RichIncludePictureFieldOptions options);

        IRichFieldCode CreateField(RichEditFieldType fieldType);

        string GetFieldSwitchesBuildString(object options);

        string GetFieldArgumentsBuildString(object options);
    }
}

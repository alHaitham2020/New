namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentFieldsDisplayNameService
    {
        string GetDocPropertyDisplayName(string propertyName);

        string GetCustomPropertyDisplayName(string propertyName);

        string GetVariableDisplayName(string variableName);

        string GetDataFieldDisplayName(string fieldName);
    }
}

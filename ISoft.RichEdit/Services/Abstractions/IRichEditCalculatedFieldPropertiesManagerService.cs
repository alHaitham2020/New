using ISoft.RichEdit.RichProperties;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditCalculatedFieldPropertiesManagerService
    {
        IRichCalculatedFieldProperties Properties { get; }

        string GetFieldDisplayName(string fieldName);

        string GetFieldExpression(string fieldName);

        bool TryGetFieldExpression(string fieldName, out string expression);
    }
}

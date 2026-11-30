using ISoft.RichEdit.RichProperties;

namespace ISoft.RichEdit.Abstractions
{
    public interface IRichEditFieldPropertiesProvider
    {
        IRichDocumentProperties DocumentProperties { get; }

        IRichDocumentCustomProperties DocumentCustomProperties { get; }

        IRichDocumentVariablesProperties DocumentVariablesProperties { get; }

        IRichCalculatedFieldProperties CalculatedFieldProperties { get; }
    }
}

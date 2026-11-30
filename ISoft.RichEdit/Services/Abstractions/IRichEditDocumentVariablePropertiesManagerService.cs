using DevExpress.XtraRichEdit;

namespace ISoft.RichEdit.Services.Abstractions
{
    public interface IRichEditDocumentVariablePropertiesManagerService
    {
        string GetDisplayName(string variableName);

        void Calculate(CalculateDocumentVariableEventArgs e);
    }
}

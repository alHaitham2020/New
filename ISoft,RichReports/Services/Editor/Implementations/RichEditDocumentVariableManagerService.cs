using DevExpress.XtraRichEdit;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    public class RichEditDocumentVariableManagerService : IRichEditDocumentVariablePropertiesManagerService
    {
        private readonly IRichReport _report;
        private readonly IRichReportDocument _document;

        public RichEditDocumentVariableManagerService(IRichReport report)
        {
            _report = report ?? throw new System.ArgumentNullException(nameof(report));
        }

        public RichEditDocumentVariableManagerService(IRichReportDocument document)
        {
            _document = document ?? throw new System.ArgumentNullException(nameof(document));
        }

        private IRichDocumentVariablesProperties Properties => _document != null ? _document.DocumentVariablesProperties : _report.DocumentVariablesProperties;

        public string GetDisplayName(string variableName)
        {
            return Properties
                     .GetProperty(variableName)?.DisplayName ?? null;
        }

        public virtual void Calculate(CalculateDocumentVariableEventArgs e)
        {
            var property = Properties.GetProperty(e.VariableName);
            if (property != null)
            {
                e.Value = property.GetDisplayValue();
                e.Handled = true;
            }
        }
    }

}

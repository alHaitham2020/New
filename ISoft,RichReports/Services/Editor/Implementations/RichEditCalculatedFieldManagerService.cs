using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    public class RichEditCalculatedFieldManagerService : IRichEditCalculatedFieldPropertiesManagerService
    {
        private readonly IRichReport _report;
        private readonly IRichReportDocument _document;

        public RichEditCalculatedFieldManagerService(IRichReport report)
        {
            _report = report ?? throw new System.ArgumentNullException(nameof(report));
        }

        public RichEditCalculatedFieldManagerService(IRichReportDocument document)
        {
            _document = document ?? throw new System.ArgumentNullException(nameof(document));
        }

        private IRichCalculatedFieldProperties FieldProperties => _document != null ? _document.CalculatedFieldProperties : _report.CalculatedFieldProperties;

        public IRichCalculatedFieldProperties Properties => FieldProperties;

        public string GetFieldDisplayName(string fieldName)
        {
            return FieldProperties.FindByName(fieldName)?.DisplayName ?? string.Empty;
        }

        public string GetFieldExpression(string fieldName)
        {
            return FieldProperties.FindByName(fieldName)?.Expression ?? null;
        }

        public bool TryGetFieldExpression(string fieldName, out string expression)
        {
            var result = FieldProperties.TryGet(fieldName, out var fieldProperty);
            expression = fieldProperty?.Expression ?? null;

            return result && expression != null;
        }
    }
}

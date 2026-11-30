using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    public class RichEditDocumentFieldsDisplayNameService : IRichEditDocumentFieldsDisplayNameService
    {
        private readonly IRichReport _report;

        public RichEditDocumentFieldsDisplayNameService(IRichReport report)
        {
            _report = report;
        }

        public string GetCustomPropertyDisplayName(string propertyName)
        {
            return _report
                 .DocumentCustomProperties
                 .GetProperty(propertyName)?.DisplayName ?? string.Empty;
        }

        public string GetDocPropertyDisplayName(string propertyName)
        {
            return _report
                  .DocumentProperties
                  .GetProperty(propertyName)?.DisplayName ?? null;
        }

        public string GetVariableDisplayName(string variableName)
        {
            return _report
                     .DocumentVariablesProperties
                     .GetProperty(variableName)?.DisplayName ?? null;
        }

        public string GetDataFieldDisplayName(string fieldName)
        {
            return _report
                 .DataFields
                 .FindFieldByPath(fieldName)?.DisplayName ?? string.Empty;
        }
    }

}

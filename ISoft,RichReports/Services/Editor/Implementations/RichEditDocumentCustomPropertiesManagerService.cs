using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Models.Reports;
using System.Linq;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    public class RichEditDocumentCustomPropertiesManagerService : IRichEditDocumentCustomPropertiesManagerService
    {
        private readonly IRichReport _report;

        public RichEditDocumentCustomPropertiesManagerService(IRichReport report)
        {
            _report = report;
        }

        public string GetDisplayName(string propertyName)
        {
            return _report
                     .DocumentCustomProperties
                     .GetProperty(propertyName)?.DisplayName ?? string.Empty;
        }

        public virtual void UpdateProperties(DocumentCustomProperties docProperties)
        {
            var customProperties = _report.DocumentCustomProperties.ToList();
            foreach(var property in customProperties)
            {
                docProperties[property.Name] = property.GetDisplayValue();
            }
        }
    }
}

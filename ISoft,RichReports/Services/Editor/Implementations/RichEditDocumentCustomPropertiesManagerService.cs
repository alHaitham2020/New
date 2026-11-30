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
        private readonly IRichReportDocument _document;

        public RichEditDocumentCustomPropertiesManagerService(IRichReport report)
        {
            _report = report ?? throw new System.ArgumentNullException(nameof(report));
        }

        public RichEditDocumentCustomPropertiesManagerService(IRichReportDocument document)
        {
            _document = document ?? throw new System.ArgumentNullException(nameof(document));
        }

        private IRichDocumentCustomProperties Properties => _document != null ? _document.DocumentCustomProperties : _report.DocumentCustomProperties;

        public string GetDisplayName(string propertyName)
        {
            return Properties
                     .GetProperty(propertyName)?.DisplayName ?? string.Empty;
        }

        public virtual void UpdateProperties(DocumentCustomProperties docProperties)
        {
            var customProperties = Properties.ToList();
            foreach(var property in customProperties)
            {
                docProperties[property.Name] = property.GetDisplayValue();
            }
        }
    }
}

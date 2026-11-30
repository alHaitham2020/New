using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Constants;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using System;

namespace ISoft.RichReports.Services.Editor.Implementations
{
    public class RichEditDocumentPropertiesManagerService : IRichEditDocumentPropertiesManagerService
    {
        private readonly IRichReport _report;
        private readonly IRichReportDocument _document;

        public RichEditDocumentPropertiesManagerService(IRichReport report)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        public RichEditDocumentPropertiesManagerService(IRichReportDocument document)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
        }

        private IReportInfo ReportInfo => _document != null ? _document.Model.ReportInfo : _report.ReportInfo;
        private IRichReportProperties ReportProperties => _document != null ? _document.Model.Properties : _report.Properties;
        private IRichDocumentProperties DocumentProperties => _document != null ? _document.DocumentProperties : _report.DocumentProperties;

        public string GetDisplayName(RichDocumentPropertyId id)
        {
            return DocumentProperties
                     .GetProperty(id)?.DisplayName ?? null;
        }

        public string GetDisplayName(string name)
        {
            return DocumentProperties
                     .GetProperty(name)?.DisplayName ?? null;
        }

        public virtual void UpdatePreviewProperties(DocumentProperties properties, object template)
        {
            properties.Subject = ReportInfo.Name;
            properties.Title = ReportInfo.Title;
            properties.LastPrinted = DateTime.Now;

            template.CastToOrThrow<IRichReportTemplate>().DoIfNotNull(t =>
            {
                properties.Identifier = t.Id.TryConvertToString();
                properties.Template = t.Name;
                properties.Version = t.Version;
            });
        }

        public virtual void UpdateDesignProperties(DocumentProperties properties, object template)
        {
            properties.Subject = ReportInfo.Name;
            properties.Title = ReportInfo.Title;
            properties.Application = ReportProperties.AppInfo.AppName;
            properties.AppVersion = ReportProperties.AppInfo.AppVersion;
            properties.LastModifiedBy = ReportProperties.UserName;
            properties.Category = RichReportConstants.RichReportTemplateCategory;
            properties.Modified = DateTime.Now;
            
            template.CastToOrThrow<IRichReportTemplate>().DoIfNotNull(t =>
            {
                properties.Identifier = t.Id.TryConvertToString();
                properties.Template = t.Name;
                properties.Version = t.Version;
            });
        }
    }
}

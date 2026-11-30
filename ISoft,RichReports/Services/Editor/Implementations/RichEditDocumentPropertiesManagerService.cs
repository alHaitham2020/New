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

        public RichEditDocumentPropertiesManagerService(IRichReport report)
        {
            _report = report;
        }

        public string GetDisplayName(RichDocumentPropertyId id)
        {
            return _report
                     .DocumentProperties
                     .GetProperty(id)?.DisplayName ?? null;
        }

        public string GetDisplayName(string name)
        {
            return _report
                     .DocumentProperties
                     .GetProperty(name)?.DisplayName ?? null;
        }

        public virtual void UpdatePreviewProperties(DocumentProperties properties, object template)
        {
            properties.Subject = _report.ReportInfo.Name;
            properties.Title = _report.ReportInfo.Title;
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
            properties.Subject = _report.ReportInfo.Name;
            properties.Title = _report.ReportInfo.Title;
            properties.Application = _report.Properties.AppInfo.AppName;
            properties.AppVersion = _report.Properties.AppInfo.AppVersion;
            properties.LastModifiedBy = _report.Properties.UserName;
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

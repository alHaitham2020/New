using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Data.Sources;
using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Context
{
    public interface IRichReportContextBuilder
    {
        IRichReportContextBuilder WithReportInfo(IReportInfo reportInfo);

        IRichReportContextBuilder WithDataSource(
            IRichReportDataSource dataSource);

        IRichReportContextBuilder WithTemplateStorage(
            IRichReportTemplateStorage storage);

        IRichReportContextBuilder WithCalculatedFieldStorage(
            IRichReportCalculatedFieldStorage storage);

        IRichReportContextBuilder WithTemplateInfoProvider(
            IRichReportTemplateInfoProvider provider);

        IRichReportContextBuilder WithDefaultTemplateInfoProvider(
            IRichDefaultTemplateInfoProvider provider);

        IRichReportContextBuilder WithPermissionsInfo(
            IRichReportPrintPermissionInfo permissions);

        IRichReportContextBuilder WithProperties(
            IRichReportProperties properties);

        IRichReportContextBuilder WithDocumentProperties(
            IRichDocumentProperties properties);

        IRichReportContextBuilder WithCustomProperties(
            IRichDocumentCustomProperties properties);

        IRichReportContextBuilder WithVariableProperties(
            IRichDocumentVariablesProperties properties);

        IRichReportContext Build();
    }

}

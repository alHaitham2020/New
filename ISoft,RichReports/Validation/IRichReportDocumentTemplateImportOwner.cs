using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    /// <summary>Import target for the document-oriented designer.
    /// Unlike <see cref="IRichReportTemplateImportOwner"/>, this contract has no legacy report dependency.
    /// </summary>
    public interface IRichReportDocumentTemplateImportOwner
    {
        IRichReportModel Model { get; }

        IRichReportDocument Document { get; }

        Task ImportAsync(IRichReportTemplate template);
    }
}

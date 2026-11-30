using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportTemplateImportOwner
    {
        IRichReport Report { get; }

        Task ImportAsync(IRichReportTemplate template);
    }
}

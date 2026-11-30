using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Models.Reports;
using System.Threading.Tasks;

namespace ISoft.RichReports.Designer
{
    public interface IRichReportDesignerDisplayFieldsBuilder
    {
        IRichDisplayFieldGroup[] Build(IRichReport report);

        Task<IRichDisplayFieldGroup[]> BuildAsync(IRichReport report);

        IRichDisplayField CreateCalculatedField(IRichCalculatedFieldProperty property, RichDisplayFieldGroup parentGroup);
    }
}

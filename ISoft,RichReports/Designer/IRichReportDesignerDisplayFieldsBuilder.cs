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

        /// <summary>
        /// Builds the field catalog for the document-oriented architecture. Shared data fields
        /// come from the model; template-specific properties and editor services come from the
        /// active document.
        /// </summary>
        IRichDisplayFieldGroup[] Build(IRichReportModel model, IRichReportDocument document);

        Task<IRichDisplayFieldGroup[]> BuildAsync(IRichReportModel model, IRichReportDocument document);

        IRichDisplayField CreateCalculatedField(IRichCalculatedFieldProperty property, RichDisplayFieldGroup parentGroup);
    }
}

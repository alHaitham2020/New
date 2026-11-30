using ISoft.RichReports.Models.Reports;

namespace ISoft.RichReports.Designer
{
    /// <summary>
    /// Document-oriented designer contract.
    /// This contract deliberately does not inherit <see cref="IRichReportDesigner"/>
    /// and therefore does not require an <see cref="IRichReport"/> instance.
    /// Legacy designer implementations can continue to use IRichReportDesigner,
    /// while new implementations can expose only the shared model and active document.
    /// </summary>
    public interface IRichReportDocumentDesigner
    {
        /// <summary>Shared report configuration, data catalog and template storage.</summary>
        IRichReportModel Model { get; }

        /// <summary>The template-specific document currently edited by the designer.</summary>
        IRichReportDocument Document { get; }
    }
}

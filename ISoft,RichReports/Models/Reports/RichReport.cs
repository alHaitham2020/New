using ISoft.RichReports.Context;

namespace ISoft.RichReports.Models.Reports
{
    /// <summary>
    /// a rich report for all platform
    /// </summary>
    public class RichReport : RichReportBase<IRichReportContext>
    {
        #region Constructors
        internal RichReport(IRichReportContext context) : base(context)
        {

        }
        #endregion

        #region Proprties
        #endregion

        #region Ovverides
        protected internal override RichReportManagerBase CreateReportManager()
        {
            return new RichReportManager(this);
        }
        #endregion
    }
}

namespace ISoft.RichReports.Core.Templates.Export
{
    public sealed class RichReportExportData
    {
        /// <summary>Fixed: original used <c>int?</c> while <c>IRichReportTemplate.Id</c> is <c>Guid?</c>.</summary>
        public int? Id { get; set; }
    }
}

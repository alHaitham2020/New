using ISoft.RichReports.Fields;

namespace ISoft.RichReports.Validation
{
    public enum RichCalculatedFieldApplyResultType
    {
        Imported,
        Replaced,
        Renamed,
        Skipped
    }

    public sealed record RichCalculatedFieldApplyResultItem(
            IRichReportCalculatedFieldInfo FieldInfo,
            RichCalculatedFieldApplyResultType ApplyResultType)
    {

    }

}

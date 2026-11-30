using ISoft.RichEdit.Fields.Codes;

namespace ISoft.RichReports.Designer.Fields
{
    /// <summary>
    /// Compares a display field / field code pair against an edit-field configuration.
    /// </summary>
    public interface IRichDisplayFieldToEditFieldEqualityComparer
    {
        bool Match(IRichDisplayField field, IRichFieldCode code);
    }
}
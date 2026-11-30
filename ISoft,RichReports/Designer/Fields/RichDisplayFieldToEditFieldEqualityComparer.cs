using ISoft.RichEdit.Fields.Codes;
using System;

namespace ISoft.RichReports.Designer.Fields
{
    /// <summary>
    /// Matches a field by one of its edit-field properties.
    /// </summary>
    public sealed class RichDisplayFieldToEditFieldEqualityComparer : IRichDisplayFieldToEditFieldEqualityComparer
    {
        public static readonly RichDisplayFieldToEditFieldEqualityComparer Default = new();

        public bool Match(IRichDisplayField field, IRichFieldCode code)
        {
            if (field.FieldInfo != code.FieldInfo)
            {
                return false;
            }

            return (!code.FieldInfo.SupportProperty || string.Equals(field.FieldProperty, code.FieldProperty, StringComparison.OrdinalIgnoreCase));
        }
    }
}
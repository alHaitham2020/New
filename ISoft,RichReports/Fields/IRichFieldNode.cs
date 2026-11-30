using ISoft.Office.Images;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichReports.Data.Fields;
using ISoft.Utils.Enumrations;

namespace ISoft.RichReports.Fields
{
    public interface IRichFieldNode : IRichNode
    {
        IRichFieldGroup ParentGroup { get;}

        string FieldProperty { get;}

        string DataMember { get; }

        RichEditFieldFormat? FieldFormat { get; }

        object NullValue { get;}

        RichFieldDataTypeCategory DataTypeCategory { get; }

        DataTypeKind DataTypeKind { get; }

        ImageUriSchemeType ImageSchemeType { get; }

        string FieldDataName { get; }

        bool IsDetailField { get; }

        bool HasFormat { get; }

        bool IsImageField { get; }
    }
}

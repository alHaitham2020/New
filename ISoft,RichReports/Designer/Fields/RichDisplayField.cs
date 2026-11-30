using ISoft.Office.Images;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using System;

namespace ISoft.RichReports.Designer.Fields
{
    public class RichDisplayField : RichDisplayFieldBase
    {
        public RichDisplayField(RichEditFieldInfo fieldInfo) : base(fieldInfo)
        {

        }

        public RichDisplayField(
            RichEditFieldInfo fieldInfo,
            string name,
            string displayName,
            string path,
            string fieldProperty,
            Type dataType,
            IRichDisplayFieldGroup parentGroup,
            RichEditFieldFormat? format = null,
            ImageUriSchemeType? imageUriSchemeType = null,
            bool? isVisible = null) : base(fieldInfo, name, displayName, path, fieldProperty, dataType, parentGroup, format, imageUriSchemeType, isVisible)
        {

        }
    }
}

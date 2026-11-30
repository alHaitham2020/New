using ISoft.Office.Images;
using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichReports.Core.Abstractions.Fields;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Fields;
using ISoft.Utils.Extentions;
using System;
using System.Drawing;

namespace ISoft.RichReports.Designer.Fields
{
    public abstract class RichDisplayFieldBase : RichFieldNodeBase, IRichDisplayField
    {
        #region Fields
        private readonly RichEditFieldInfo _fieldInfo;
        #endregion

        #region Proprties
        public RichEditFieldInfo FieldInfo => _fieldInfo;

        public RichEditFieldType FieldType => _fieldInfo.FieldType;

        public bool IsNestedPictureField => FieldType != RichEditFieldType.IncludePictureField && IsImageField;

        public new IRichDisplayFieldGroup ParentGroup
        {
            get
            {
                return base.ParentGroup as IRichDisplayFieldGroup;
            }
            set
            {
                base.ParentGroup = value;
            }
        }

        Color IRichFieldHighlightInfo.BackgroundColor => ParentGroup.BackgroundColor;

        Color IRichFieldHighlightInfo.FontColor => ParentGroup.FontColor;

        public bool PreventMultipleInsertion { get; set; }

        #endregion

        protected RichDisplayFieldBase(RichEditFieldInfo fieldInfo)
        {
            _fieldInfo = fieldInfo;
        }

        protected RichDisplayFieldBase(
            RichEditFieldInfo fieldInfo,
            string name,
            string displayName,
            string path,
            string fieldProperty,
            Type dataType,
            IRichDisplayFieldGroup parentGroup,
            RichEditFieldFormat? format = null,
            ImageUriSchemeType? imageUriSchemeType = null,
            bool? isVisible = null)
        {
            _fieldInfo = fieldInfo;
            Name = name;
            DisplayName = displayName;
            Path = path;
            FieldProperty = fieldProperty;
            DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
            ParentGroup = parentGroup ?? throw new ArgumentNullException(nameof(parentGroup));
            FieldFormat = format;
            ImageSchemeType = imageUriSchemeType ?? ImageUriSchemeType.None;
            DataTypeKind = dataType.GetUnderlyingTypeOrType().GetDataTypeKind();
            DataTypeCategory = dataType.GetUnderlyingTypeOrType().GetFieldCategory(ImageSchemeType);
            IsVisible = isVisible ?? true;
        }

        public virtual object CreateFieldOptions()
        {
            return RichDisplayFieldOptionsFactory.CreateOptions(this);
        }

        public virtual bool IsMatch(IRichFieldCode code)
        {
            return RichDisplayFieldToEditFieldEqualityComparer.Default.Match(this, code);
        }
    }
}

using ISoft.Office.Images;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichReports.Data.Fields;
using ISoft.Utils.Enumrations;

namespace ISoft.RichReports.Fields
{
    public abstract class RichFieldNodeBase : RichNodeBase, IRichFieldNode
    {
        #region Feilds
        private string _fieldProperty;
        private bool _isDetailField;
        private string _dataMember;
        private RichEditFieldFormat? _fieldFormat;
        private object _nullValue;
        private DataTypeKind _dataTypeKind = DataTypeKind.None;
        private RichFieldDataTypeCategory _dataTypeCategory = RichFieldDataTypeCategory.None;
        private ImageUriSchemeType _imageSchemeType = ImageUriSchemeType.None;
        #endregion

        #region Proprties
        public DataTypeKind DataTypeKind
        {
            get => _dataTypeKind;
            set { _dataTypeKind = value; }
        }

        public RichFieldDataTypeCategory DataTypeCategory
        {
            get => _dataTypeCategory;
            set { _dataTypeCategory = value; }
        }

        public string FieldProperty
        {
            get => _fieldProperty;
            set { _fieldProperty = value; }
        }

        public RichEditFieldFormat? FieldFormat
        {
            get => _fieldFormat;
            set => _fieldFormat = value;
        }

        public object NullValue
        {
            get => _nullValue;
            set { _nullValue = value; }
        }

        public bool IsDetailField
        {
            get => _isDetailField;
            set { _isDetailField = value; }
        }

        public string DataMember
        {
            get => _dataMember;
            set => _dataMember = value;
        }

        public ImageUriSchemeType ImageSchemeType
        {
            get => _imageSchemeType;
            set => _imageSchemeType = value;
        }

        /// <summary>
        /// if IsDetailField (is Row in table) then name else full path
        /// If the field is a detail field, return just the name without the parent table name (dataMember)
        /// Name without parent tablename (dataMember) for ex (AttachmentTable.Number) => (Number)
        /// </summary>
        public string FieldDataName => IsDetailField ? Name : Path;

        public virtual bool IsImageField => ImageSchemeType != ImageUriSchemeType.None;

        public bool HasFormat => !RichEditFieldFormat.IsNullOrEmpty(FieldFormat);

        public override bool IsGroup => false;

        #endregion
    }
}

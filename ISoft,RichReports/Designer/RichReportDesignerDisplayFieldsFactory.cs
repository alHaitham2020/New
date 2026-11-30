using ISoft.Office.Images;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.Fields.Formatting;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Localization;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Designer
{
    public class RichReportDesignerDisplayFieldsFactory : IRichReportDesignerDisplayFieldsFactory
    {
        #region Constants
        private const string SystemFieldsGroupName = "SystemFields";
        private const string DocumentPropertiesGroupName = "DocumentProperties";
        private const string CustomPropertiesGroupName = "CustomProperties";
        private const string DocumentVariablesGroupName = "DocumentVariables";
        private const string CalculatedFieldsGroupName = "CalculatedFields";
        #endregion

        #region Supported Field Types
        private static readonly HashSet<RichEditFieldType> SupportedFields =
        [
            RichEditFieldType.AuthorField,
            RichEditFieldType.CreateDateField,
            RichEditFieldType.CustomPropertyField,
            RichEditFieldType.ExpressionEditCalculatedField,
            RichEditFieldType.DateField,
            RichEditFieldType.DocPropertyField,
            RichEditFieldType.DocVariableField,
            RichEditFieldType.HyperlinkField,
            RichEditFieldType.IncludePictureField,
            RichEditFieldType.InfoField,
            RichEditFieldType.LastSavedByField,
            RichEditFieldType.MergeField,
            RichEditFieldType.NumPagesField,
            RichEditFieldType.PageField,
            RichEditFieldType.PrintDateField,
            RichEditFieldType.SaveDateField,
            RichEditFieldType.SeqField,
            RichEditFieldType.SubjectField,
            RichEditFieldType.SymbolField,
            RichEditFieldType.TimeField,
            RichEditFieldType.TitleField,
        ];

        private static readonly RichEditFieldType[] SystemFieldTypes =
        [
            RichEditFieldType.PageField,
            RichEditFieldType.NumPagesField,
            RichEditFieldType.DateField,
            RichEditFieldType.TimeField,
            RichEditFieldType.PrintDateField,
        ];
        #endregion

        #region Validations
        public static bool IsSupportedFieldType(RichEditFieldType fieldType)
            => SupportedFields.Contains(fieldType);
        #endregion

        #region Group Creation
        public virtual RichDisplayFieldGroup CreateGroup(
            string name,
            string displayName,
            string path,
            RichFieldGroupCategory groupCategory,
            Type? dataType = null,
            IRichDisplayFieldGroup parentGroup = null,
            bool? isVisible = null)
            => new(name, displayName, path, groupCategory, dataType, parentGroup, isVisible);

        public virtual RichDisplayFieldGroup CreateSystemFieldGroup(IRichEditFieldsManagerService service)
        {
            var group = CreateGroup(
                SystemFieldsGroupName,
                GetGroupDisplayName(RichReportStringId.Designer_Fields_SystemFieldsGroupDisplayName),
                SystemFieldsGroupName,
                RichFieldGroupCategory.SystemFields);

            foreach (var fieldType in SystemFieldTypes)
                AddSystemField(group, fieldType, service);

            group.EnsureInVisible();
            return group;
        }

        public virtual RichDisplayFieldGroup CreateDocumentFieldsGroup(IRichDocumentProperties properties)
            => CreatePropertyGroup(
                DocumentPropertiesGroupName,
                RichReportStringId.Designer_Fields_DocumentFieldsGroupDisplayName,
                RichFieldGroupCategory.DocumentProperties,
                RichEditFieldType.DocPropertyField,
                properties.GetAllProperties(),
                CreateDocumentPropertyField);

        public virtual RichDisplayFieldGroup CreateCustomFieldsGroup(IRichDocumentCustomProperties customProperties)
            => CreatePropertyGroup(
                CustomPropertiesGroupName,
                RichReportStringId.Designer_Fields_CustomFieldsGroupDisplayName,
                RichFieldGroupCategory.CustomProperties,
                RichEditFieldType.CustomPropertyField,
                customProperties,
                CreateCustomPropertyField);

        public virtual RichDisplayFieldGroup CreateVariableFieldsGroup(IRichDocumentVariablesProperties variableProperties)
            => CreatePropertyGroup(
                DocumentVariablesGroupName,
                RichReportStringId.Designer_Fields_VariableFieldsGroupDisplayName,
                RichFieldGroupCategory.DocumentVariables,
                RichEditFieldType.DocVariableField,
                variableProperties,
                CreateDocumentVariableField);

        public virtual RichDisplayFieldGroup CreateCalculatedFieldsGroup(IRichCalculatedFieldProperties calculatedProperties)
            => CreatePropertyGroup(
                CalculatedFieldsGroupName,
                RichReportStringId.Designer_Fields_CalculatedFieldsGroupDisplayName,
                RichFieldGroupCategory.CalculatedFields,
                RichEditFieldType.ExpressionEditCalculatedField,
                calculatedProperties,
                CreateCalculatedField);

        public virtual IEnumerable<RichDisplayFieldGroup> CreateDataFieldGroups(IRichDataFieldGroupCollection dataGroups)
        {
            var fieldInfo = GetFieldInfo(RichEditFieldType.MergeField);

            foreach (var dataGroup in dataGroups)
            {
                var displayGroup = CreateGroup(
                    dataGroup.Name,
                    dataGroup.DisplayName,
                    dataGroup.Path,
                    RichFieldGroupCategory.DataFields,
                    dataType: dataGroup.DataType,
                    isVisible: dataGroup.IsVisible);

                foreach (var dataField in dataGroup.Fields)
                    displayGroup.AddField(CreateDataField(fieldInfo, dataField, displayGroup));

                displayGroup.EnsureInVisible();
                yield return displayGroup;
            }
        }

        /// <summary>
        /// Shared skeleton for all property-driven groups (document, custom, variable, calculated).
        /// </summary>
        private RichDisplayFieldGroup CreatePropertyGroup<T>(
            string name,
            RichReportStringId displayNameId,
            RichFieldGroupCategory category,
            RichEditFieldType fieldType,
            IEnumerable<T> items,
            Func<RichEditFieldInfo, T, RichDisplayFieldGroup, RichDisplayField> createField)
        {
            var group = CreateGroup(name, GetGroupDisplayName(displayNameId), name, category);
            var fieldInfo = GetFieldInfo(fieldType);

            foreach (var item in items)
                group.AddOrUpdateField(createField(fieldInfo, item, group));

            group.EnsureInVisible();
            return group;
        }
        #endregion

        #region Field Creation
        private void AddSystemField(
            RichDisplayFieldGroup group,
            RichEditFieldType fieldType,
            IRichEditFieldsManagerService service)
        {
            EnsureSupported(fieldType);

            if (!service.TryGetFieldInfo(fieldType, out var fieldInfo))
                throw new InvalidOperationException($"The target fieldType {fieldType} does not have info.");

            group.AddField(CreateSystemField(fieldInfo, service.GetFieldDisplayName(fieldType), group));
        }

        public RichDisplayField CreateSystemField(
            RichEditFieldInfo fieldInfo,
            string displayName,
            RichDisplayFieldGroup group)
        {
            EnsureSupported(fieldInfo.FieldType);

            return CreateField(
                fieldInfo: fieldInfo,
                name: fieldInfo.FieldName,
                displayName: displayName,
                fieldProperty: null,
                dataType: fieldInfo.Type,
                parentGroup: group,
                format: fieldInfo.DefaultFormat,
                isVisible: true);
        }

        public RichDisplayField CreateDataField(IRichDataField dataField, RichDisplayFieldGroup parentGroup)
            => CreateDataField(GetFieldInfo(RichEditFieldType.MergeField), dataField, parentGroup);

        protected RichDisplayField CreateDataField(
            RichEditFieldInfo fieldInfo,
            IRichDataField dataField,
            RichDisplayFieldGroup parentGroup)
            => new(fieldInfo)
            {
                Name = dataField.Name,
                DisplayName = dataField.DisplayName,
                Path = dataField.Path,
                FieldProperty = dataField.FieldProperty,
                DataMember = dataField.DataMember,
                DataTypeCategory = dataField.DataTypeCategory,
                DataType = dataField.DataType,
                DataTypeKind = dataField.DataTypeKind,
                ImageSchemeType = dataField.ImageSchemeType,
                FieldFormat = dataField.FieldFormat,
                IsDetailField = dataField.IsDetailField,
                IsVisible = dataField.IsVisible,
                NullValue = dataField.NullValue,
                ParentGroup = parentGroup,
                PreventMultipleInsertion = false,
            };

        public RichDisplayField CreateDocumentPropertyField(
            IRichDocumentProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreateDocumentPropertyField(GetFieldInfo(RichEditFieldType.DocPropertyField), property, parentGroup);

        protected RichDisplayField CreateDocumentPropertyField(
            RichEditFieldInfo fieldInfo,
            IRichDocumentProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreatePropertyField(
                fieldInfo: fieldInfo,
                name: property.Name,
                displayName: property.DisplayName,
                dataType: property.PropertyType,
                parentGroup: parentGroup,
                imageUriSchemeType: null,
                format: property.Format,
                isVisible: property.IsVisible);

        public RichDisplayField CreateCustomPropertyField(
            IRichDocumentCustomProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreateCustomPropertyField(GetFieldInfo(RichEditFieldType.CustomPropertyField), property, parentGroup);

        protected RichDisplayField CreateCustomPropertyField(
            RichEditFieldInfo fieldInfo,
            IRichDocumentCustomProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreatePropertyField(
                fieldInfo: fieldInfo,
                name: property.Name,
                displayName: property.DisplayName,
                dataType: property.PropertyType,
                parentGroup: parentGroup,
                imageUriSchemeType: property.ImageUriSchemeType,
                format: property.Format,
                isVisible: property.IsVisible);

        public RichDisplayField CreateDocumentVariableField(
            IRichDocumentVariableProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreateDocumentVariableField(GetFieldInfo(RichEditFieldType.DocVariableField), property, parentGroup);

        protected RichDisplayField CreateDocumentVariableField(
            RichEditFieldInfo fieldInfo,
            IRichDocumentVariableProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreatePropertyField(
                fieldInfo: fieldInfo,
                name: property.Name,
                displayName: property.DisplayName,
                dataType: property.PropertyType,
                parentGroup: parentGroup,
                imageUriSchemeType: property.ImageUriSchemeType,
                format: property.Format,
                isVisible: property.IsVisible);

        public RichDisplayField CreateCalculatedField(
            IRichCalculatedFieldProperty property,
            RichDisplayFieldGroup parentGroup)
            => CreateCalculatedField(GetFieldInfo(RichEditFieldType.ExpressionEditCalculatedField), property, parentGroup);

        protected RichDisplayField CreateCalculatedField(
            RichEditFieldInfo fieldInfo,
            IRichCalculatedFieldProperty property,
            RichDisplayFieldGroup parentGroup)
        {
            var field = CreatePropertyField(
                fieldInfo: fieldInfo,
                name: property.Name,
                displayName: property.DisplayName,
                dataType: property.PropertyType,
                parentGroup: parentGroup,
                imageUriSchemeType: null,
                format: property.Format,
                isVisible: property.IsVisible);

            field.IsDetailField = property.HasValidDataMember;
            field.DataMember = property.HasValidDataMember ? property.DataMember : string.Empty;

            return field;
        }

        private static RichDisplayField CreatePropertyField(
            RichEditFieldInfo fieldInfo,
            string name,
            string displayName,
            Type dataType,
            RichDisplayFieldGroup parentGroup,
            ImageUriSchemeType? imageUriSchemeType = null,
            RichEditFieldFormat? format = null,
            bool? isVisible = null)
            => CreateField(
                fieldInfo: fieldInfo,
                name: name,
                displayName: displayName,
                fieldProperty: name, // the property name is the field property
                dataType: dataType,
                parentGroup: parentGroup,
                imageUriSchemeType: imageUriSchemeType,
                format: format,
                isVisible: isVisible);

        private static RichDisplayField CreateField(
            RichEditFieldInfo fieldInfo,
            string name,
            string displayName,
            string fieldProperty,
            Type dataType,
            RichDisplayFieldGroup parentGroup,
            ImageUriSchemeType? imageUriSchemeType = null,
            RichEditFieldFormat? format = null,
            bool? isVisible = null)
            => new(
                fieldInfo: fieldInfo,
                name: name,
                displayName: displayName,
                path: RichFieldDataPathHelper.BuildPath(parentGroup.Path, name),
                fieldProperty: fieldProperty,
                dataType: dataType,
                parentGroup: parentGroup,
                format: format,
                imageUriSchemeType: imageUriSchemeType,
                isVisible: isVisible);

        private static void EnsureSupported(RichEditFieldType fieldType)
        {
            if (!IsSupportedFieldType(fieldType))
                throw new ArgumentException(
                    $"Field type '{fieldType}' is not supported by the report designer.",
                    nameof(fieldType));
        }

        private static string GetGroupDisplayName(RichReportStringId id)
            => RichReportLocalizer.GetString(id);

        private static RichEditFieldInfo GetFieldInfo(RichEditFieldType fieldType)
            => RichEditFieldInfoProvider.GetRequiredFieldInfoByType(fieldType);
        #endregion
    }
}

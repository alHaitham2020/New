using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Designer
{
    public interface IRichReportDesignerDisplayFieldsFactory
    {
        RichDisplayFieldGroup CreateGroup(
            string name,
            string displayName,
            string path,
            RichFieldGroupCategory groupCategory,
            Type dataType = null,
            IRichDisplayFieldGroup parentGroup = null,
            bool? isVisible = null);

        RichDisplayFieldGroup CreateSystemFieldGroup(IRichEditFieldsManagerService service);

        RichDisplayFieldGroup CreateDocumentFieldsGroup(IRichDocumentProperties properties);

        RichDisplayFieldGroup CreateCustomFieldsGroup(IRichDocumentCustomProperties customProperties);

        RichDisplayFieldGroup CreateVariableFieldsGroup(IRichDocumentVariablesProperties variableProperties);

        RichDisplayFieldGroup CreateCalculatedFieldsGroup(IRichCalculatedFieldProperties calculatedProperties);

        IEnumerable<RichDisplayFieldGroup> CreateDataFieldGroups(IRichDataFieldGroupCollection dataGroups);


        RichDisplayField CreateSystemField(RichEditFieldInfo fieldInfo, string displayName, RichDisplayFieldGroup group);

        RichDisplayField CreateDocumentPropertyField(IRichDocumentProperty property, RichDisplayFieldGroup parentGroup);

        RichDisplayField CreateCustomPropertyField(IRichDocumentCustomProperty property, RichDisplayFieldGroup parentGroup);

        RichDisplayField CreateDocumentVariableField(IRichDocumentVariableProperty property, RichDisplayFieldGroup parentGroup);

        RichDisplayField CreateCalculatedField(IRichCalculatedFieldProperty property, RichDisplayFieldGroup parentGroup);

        RichDisplayField CreateDataField(IRichDataField dataField, RichDisplayFieldGroup parentGroup);
    }
}

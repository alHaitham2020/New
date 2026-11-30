using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Designer.Fields;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Drawing;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ISoft.RichReports.Designer
{
    public class RichReportDesignerDisplayFieldsBuilder : IRichReportDesignerDisplayFieldsBuilder
    {
        private readonly IRichReportDesignerDisplayFieldsFactory _factory;

        public RichReportDesignerDisplayFieldsBuilder(IRichReportDesignerDisplayFieldsFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        internal RichReportDesignerDisplayFieldsBuilder() : this(new RichReportDesignerDisplayFieldsFactory())
        {

        }

        public async Task<IRichDisplayFieldGroup[]> BuildAsync(IRichReport report)
            => await Task.Run(() => Build(report));

        public IRichDisplayFieldGroup[] Build(IRichReport report)
        {
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));

            var groups = new List<RichDisplayFieldGroup>();

            if (report.TryGetService<IRichEditFieldsManagerService>(out var service))
                groups.Add(_factory.CreateSystemFieldGroup(service));

            if (report.DocumentProperties.HasProprties)
                groups.Add(_factory.CreateDocumentFieldsGroup(report.DocumentProperties));

            if (report.DocumentCustomProperties.HasProprties)
                groups.Add(_factory.CreateCustomFieldsGroup(report.DocumentCustomProperties));

            if (report.DocumentVariablesProperties.HasProprties)
                groups.Add(_factory.CreateVariableFieldsGroup(report.DocumentVariablesProperties));

            if (report.CalculatedFieldProperties.HasProprties)
                groups.Add(_factory.CreateCalculatedFieldsGroup(report.CalculatedFieldProperties));

            if (report.DataFields.HasDataGroups)
                groups.AddRange(_factory.CreateDataFieldGroups(report.DataFields));

            groups.ApplyDistinctColorFamilies();

            return groups.ToArray();
        }

        public async Task<IRichDisplayFieldGroup[]> BuildAsync(IRichReportModel model, IRichReportDocument document)
            => await Task.Run(() => Build(model, document));

        public IRichDisplayFieldGroup[] Build(IRichReportModel model, IRichReportDocument document)
        {
            ArgumentGuardHelper.ArgumentNotNull(model, nameof(model));
            ArgumentGuardHelper.ArgumentNotNull(document, nameof(document));

            if (!ReferenceEquals(document.Model, model))
                throw new ArgumentException("The active document belongs to a different report model.", nameof(document));

            var groups = new List<RichDisplayFieldGroup>();

            if (document.TryGetService<IRichEditFieldsManagerService>(out var service))
                groups.Add(_factory.CreateSystemFieldGroup(service));

            if (document.DocumentProperties.HasProprties)
                groups.Add(_factory.CreateDocumentFieldsGroup(document.DocumentProperties));

            if (document.DocumentCustomProperties.HasProprties)
                groups.Add(_factory.CreateCustomFieldsGroup(document.DocumentCustomProperties));

            if (document.DocumentVariablesProperties.HasProprties)
                groups.Add(_factory.CreateVariableFieldsGroup(document.DocumentVariablesProperties));

            if (document.CalculatedFieldProperties.HasProprties)
                groups.Add(_factory.CreateCalculatedFieldsGroup(document.CalculatedFieldProperties));

            if (model.DataFields.HasDataGroups)
                groups.AddRange(_factory.CreateDataFieldGroups(model.DataFields));

            groups.ApplyDistinctColorFamilies();
            return groups.ToArray();
        }

        public RichDisplayFieldGroup CreateCalculatedFieldsGroup(IRichCalculatedFieldProperties properties)
        {
            ArgumentGuardHelper.ArgumentNotNull(properties, nameof(properties));

            return _factory.CreateCalculatedFieldsGroup(properties);
        }

        public IRichDisplayField CreateCalculatedField(IRichCalculatedFieldProperty property, RichDisplayFieldGroup parentGroup)
        {
            ArgumentGuardHelper.ArgumentNotNull(property, nameof(property));

            return _factory.CreateCalculatedField(property, parentGroup);
        }
    }
}

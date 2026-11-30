using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Models.Data;
using ISoft.RichReports.Core.Printing;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Data.Sources;
using ISoft.RichReports.Models.Reports;
using System;
using System.Collections.Generic;

namespace ISoft.RichReports.Context
{
    public class RichReportContextBuilder : IRichReportContextBuilder
    {
        #region Required dependencies

        private IReportInfo _reportInfo;
        private IRichReportDataSource _dataSource;
        private IRichReportTemplateStorage _templateStorage;
        private IRichReportCalculatedFieldStorage _calculatedFieldStorage;

        #endregion

        #region Editable dependencies

        private IRichReportTemplateInfoProvider _templateInfoProvider;
        private IRichDefaultTemplateInfoProvider _defaultTemplateInfoProvider;

        #endregion

        #region Optional dependencies

        private IRichReportPrintPermissionInfo _permissionInfo;
        private IRichReportProperties _reportProperties;

        private IRichDocumentProperties _documentProperties;
        private IRichDocumentCustomProperties _customProperties;
        private IRichDocumentVariablesProperties _documentVariablesProperties;

        #endregion

        #region Fluent configuration

        public IRichReportContextBuilder WithReportInfo(IReportInfo reportInfo)
        {
            _reportInfo = reportInfo
                ?? throw new ArgumentNullException(nameof(reportInfo));

            return this;
        }

        public IRichReportContextBuilder WithDataSource(
            IRichReportDataSource dataSource)
        {
            _dataSource = dataSource
                ?? throw new ArgumentNullException(nameof(dataSource));

            return this;
        }

        public IRichReportContextBuilder WithTemplateStorage(
            IRichReportTemplateStorage storage)
        {
            _templateStorage = storage
                ?? throw new ArgumentNullException(nameof(storage));

            return this;
        }

        public IRichReportContextBuilder WithCalculatedFieldStorage(
            IRichReportCalculatedFieldStorage storage)
        {
            _calculatedFieldStorage = storage
                ?? throw new ArgumentNullException(nameof(storage));

            return this;
        }

        public IRichReportContextBuilder WithTemplateInfoProvider(
            IRichReportTemplateInfoProvider provider)
        {
            _templateInfoProvider = provider
                ?? throw new ArgumentNullException(nameof(provider));

            return this;
        }

        public IRichReportContextBuilder WithDefaultTemplateInfoProvider(
            IRichDefaultTemplateInfoProvider provider)
        {
            _defaultTemplateInfoProvider = provider;
            return this;
        }

        public IRichReportContextBuilder WithPermissionsInfo(
            IRichReportPrintPermissionInfo permissions)
        {
            _permissionInfo = permissions;
            return this;
        }

        public IRichReportContextBuilder WithProperties(
            IRichReportProperties properties)
        {
            _reportProperties = properties;
            return this;
        }

        public IRichReportContextBuilder WithDocumentProperties(
            IRichDocumentProperties properties)
        {
            _documentProperties = properties;
            return this;
        }

        public IRichReportContextBuilder WithCustomProperties(
            IRichDocumentCustomProperties properties)
        {
            _customProperties = properties;
            return this;
        }

        public IRichReportContextBuilder WithVariableProperties(
            IRichDocumentVariablesProperties properties)
        {
            _documentVariablesProperties = properties;
            return this;
        }

        #endregion

        #region Build
        /// <summary>
        /// Creates a context intended for editable report operations.
        /// TemplateInfoProvider is required.
        /// DefaultTemplateInfoProvider is optional.
        /// </summary>
        public IRichReportContext Build()
        {
            ValidateEditableRequiredFields();

            InitializeOptionalProperties();

            BuildReportProperties(_customProperties, _reportProperties);

            return new RichReportContext
            {
                ReportInfo = _reportInfo,
                DataSource = _dataSource,
                TemplateStorage = _templateStorage,
                CalculatedFieldStorage = _calculatedFieldStorage,

                TemplateInfoProvider = _templateInfoProvider,
                DefaultTemplateInfoProvider = _defaultTemplateInfoProvider,

                PermissionInfo = _permissionInfo,
                Properties = _reportProperties,

                DocumentProperties = _documentProperties,
                DocumentCustomProperties = _customProperties,
                DocumentVariableProperties = _documentVariablesProperties
            };
        }

        #endregion

        #region Validation

        private void ValidateCommonRequiredFields()
        {
            var missing = new List<string>();

            if (_reportInfo == null)
                missing.Add(nameof(_reportInfo));

            if (_dataSource == null)
                missing.Add(nameof(_dataSource));

            if (_templateStorage == null)
                missing.Add(nameof(_templateStorage));

            if (_calculatedFieldStorage == null)
                missing.Add(nameof(_calculatedFieldStorage));

            if (missing.Count > 0)
            {
                throw new InvalidOperationException(
                    "Required context dependencies are missing: " +
                    string.Join(", ", missing));
            }
        }

        private void ValidateEditableRequiredFields()
        {
            ValidateCommonRequiredFields();

            if (_templateInfoProvider == null)
            {
                throw new InvalidOperationException(
                    "Required context dependency is missing: " +
                    nameof(_templateInfoProvider));
            }
        }

        #endregion

        #region Initialization

        private void InitializeOptionalProperties()
        {
            if (_permissionInfo == null)
                _permissionInfo = new DefaultRichReportPrintPermissionInfo();

            if (_documentProperties == null)
                _documentProperties = new RichDocumentProperties();

            if (_customProperties == null)
                _customProperties = new RichDocumentCustomProperties();

            if (_documentVariablesProperties == null)
                _documentVariablesProperties = new RichDocumentVariablesProperties();

            if (_reportProperties == null)
                _reportProperties = new RichReportProperties();
        }

        protected virtual void BuildReportProperties(
            IRichDocumentCustomProperties customProperties,
            IRichReportProperties reportProperties)
        {
            ReportCustomPropertiesBuilder.AddReportProperties(
                customProperties,
                reportProperties);
        }

        #endregion
    }
}

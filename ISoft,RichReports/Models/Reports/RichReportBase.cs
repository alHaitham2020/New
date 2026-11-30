using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.Abstractions;
using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Context;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Data.Sources;
using ISoft.RichReports.Helpers;
using ISoft.Utils.DataModel;
using System;
using System.ComponentModel.Design;
using System.Linq;

namespace ISoft.RichReports.Models.Reports
{
    /// <summary>
    /// Base report strategy providing core printing functionality across all platforms.
    /// </summary>
    /// <remarks>
    /// This abstract class serves as the foundation for platform-specific rich report implementations.
    /// It exposes report data (fields, calculated fields), manages a service container for dependency
    /// resolution, and orchestrates print/preview/export operations through a dedicated print manager.
    /// Derived classes are expected to register platform-specific services and handle data validation results.
    /// </remarks>
    public abstract class RichReportBase<TContext> : ObservableObject, IRichReport, IDisposable where TContext : IRichReportContext
    {
        #region Fields

        /// <summary>
        /// The platform-agnostic report context that provides access to data source, template storage,
        /// calculated field storage, report metadata, and document properties.
        /// </summary>
        private readonly TContext _context;

        /// <summary>
        /// The service container used to register, resolve, and replace services required by the report.
        /// </summary>
        private RichReportManagerBase _reportManager;

        /// <summary>
        /// Lazily initialized collection of data fields loaded from the report's data source.
        /// </summary>
        private RichDataFieldGroupCollection _dataFields;

        /// <summary>
        /// Lazily initialized collection of calculated field properties synchronized from storage.
        /// </summary>
        private RichCalculatedFieldProperties _calculatedFields;

        /// <summary>
        /// Tracks whether this instance has already been disposed to prevent duplicate cleanup.
        /// </summary>
        private bool _disposed;

        private bool _initialized;

        private RichReportOptions _options;
        #endregion

        #region Properties

        /// <summary>
        /// Gets the underlying report context used by derived classes to access platform-specific data.
        /// </summary>
        protected TContext ReportContext => _context;

        /// <summary>
        /// Gets the collection of data fields available in the report.
        /// On first access, the collection is created and populated from the data source.
        /// </summary>
        public IRichDataFieldGroupCollection DataFields
        {
            get
            {
                // Lazy-load the field collection from the underlying data source once.
                if (_dataFields == null)
                {
                    LoadDataFields();
                }

                return _dataFields!;
            }
        }

        /// <summary>
        /// Gets the collection of calculated field properties.
        /// On first access, the collection is created and populated from the calculated field storage,
        /// translating stored field definitions into runtime property objects.
        /// </summary>
        public IRichCalculatedFieldProperties CalculatedFieldProperties
        {
            get
            {
                // Lazy-load the calculated fields from persistent storage.
                if (_calculatedFields == null)
                {
                    LoadCalculatedFields();
                }

                return _calculatedFields!;
            }
        }

        public IRichReportOptions Options => _options;

        /// <summary>
        /// Gets report metadata (title, etc.) exposed through the <see cref="IRichReport"/> contract.
        /// </summary>
        IReportInfo IRichReport.ReportInfo => _context.ReportInfo;

        /// <summary>
        /// Gets the report data source exposed through the <see cref="IRichReport"/> contract.
        /// </summary>
        IRichReportDataSource IRichReport.DataSource => _context.DataSource;

        /// <summary>
        /// Gets the template storage used to load/save report templates.
        /// </summary>
        IRichReportTemplateStorage IRichReport.TemplateStorage => _context.TemplateStorage;

        /// <summary>
        /// Gets the calculated field storage used to persist calculated field definitions.
        /// </summary>
        IRichReportCalculatedFieldStorage IRichReport.CalculatedFieldStorage => _context.CalculatedFieldStorage;

        /// <summary>
        /// Gets the print permission information that controls printing rights.
        /// </summary>
        IRichReportPrintPermissionInfo IRichReport.PermissionInfo => _context.PermissionInfo;

        /// <summary>
        /// Gets general report properties.
        /// </summary>
        IRichReportProperties IRichReport.Properties => _context.Properties;

        IRichReportAppInfo IRichReport.AppInfo => _context.Properties.AppInfo;

        /// <summary>
        /// Gets the document properties (author, title, etc.) for the report's document.
        /// </summary>
        IRichDocumentProperties IRichEditFieldPropertiesProvider.DocumentProperties => _context.DocumentProperties;

        /// <summary>
        /// Gets custom user-defined document properties.
        /// </summary>
        IRichDocumentCustomProperties IRichEditFieldPropertiesProvider.DocumentCustomProperties => _context.DocumentCustomProperties;

        /// <summary>
        /// Gets the document variables (e.g., mail-merge style variables) for the report's document.
        /// </summary>
        IRichDocumentVariablesProperties IRichEditFieldPropertiesProvider.DocumentVariablesProperties => _context.DocumentVariableProperties;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RichReportBase"/> class.
        /// Creates the service manager and print manager, then triggers runtime initialization
        /// (which registers all required services).
        /// </summary>
        /// <param name="context">The report context supplying platform-specific data and services.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        protected RichReportBase(TContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

        }

        #endregion

        #region Public Actions

        /// <summary>
        /// Called by the report factory after the report has been constructed.
        /// </summary>
        internal void Initialize()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);

            if (_initialized)
                return;

            _options = CreateOptions();
            _reportManager = CreateReportManager();
            try
            {
                _reportManager.Initialize();

                OnInitialized();

                _initialized = true;
            }
            catch
            {
                _reportManager.Dispose();
                _reportManager = null;
                throw;
            }
        }

        // Finalizer: only unmanaged resources should be released here; managed cleanup lives in Dispose(bool).
        ~RichReportBase()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method.
            Dispose(disposing: false);
        }

        /// <summary>
        /// Releases all resources used by the current instance.
        /// </summary>
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method.
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Abstract Actions
        /// <summary>
        /// Factory method for creating the service manager. Override to supply a custom container.
        /// </summary>
        internal protected abstract RichReportManagerBase CreateReportManager();
        #endregion

        #region Protected Actions

        /// <summary>
        /// Runtime initialization hook. Registers all services required by the report.
        /// Derived classes can override to add additional initialization logic.
        /// </summary>
        protected virtual void OnInitialized()
        {

        }

        protected void EnsureInitialized()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);

            if (!_initialized)
                throw new InvalidOperationException(
                    "The report has not been initialized.");
        }

        protected RichReportOptions CreateOptions()
        {
            return new();
        }

        /// <summary>
        /// Performs core resource cleanup. Disposes the service manager and clears the reference.
        /// </summary>
        protected internal virtual void DisposeCore()
        {
            if (_reportManager != null)
            {
                _reportManager.Dispose();
                _reportManager = null;
            }
        }

        /// <summary>
        /// Disposes managed and (optionally) unmanaged resources.
        /// </summary>
        /// <param name="disposing">
        /// <c>true</c> when called from <see cref="Dispose()"/>; <c>false</c> when called from the finalizer.
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Only dispose managed resources when invoked from the public Dispose path.
                    DisposeCore();
                }
                _disposed = true;
            }
        }

        #endregion

        #region IRichServiceContainer

        /// <summary>
        /// Resolves a service of the specified type from the underlying service container.
        /// </summary>
        /// <typeparam name="T">The service contract type.</typeparam>
        /// <returns>The service instance, or <c>null</c> if not registered.</returns>
        public virtual T GetService<T>() where T : class
        {
            if (_reportManager != null)
            {
                return _reportManager.GetService<T>();
            }

            return null;
        }

        /// <summary>
        /// Determines whether a service of the specified type is registered.
        /// </summary>
        /// <typeparam name="T">The service contract type.</typeparam>
        /// <returns><c>true</c> if the service is available; otherwise <c>false</c>.</returns>
        public virtual bool HasService<T>() where T : class
        {
            return _reportManager != null && _reportManager.HasService<T>();
        }

        /// <summary>
        /// Replaces (or adds) a service instance of the specified type.
        /// </summary>
        /// <typeparam name="T">The service contract type.</typeparam>
        /// <param name="newService">The new service instance to register.</param>
        /// <returns>The previous service instance, if any.</returns>
        public virtual T ReplaceService<T>(T newService) where T : class
        {
            if (_reportManager != null)
            {
                return _reportManager.ReplaceService<T>(newService);
            }

            return null;
        }

        /// <summary>
        /// Attempts to resolve a service of the specified type.
        /// </summary>
        /// <typeparam name="T">The service contract type.</typeparam>
        /// <param name="service">Receives the resolved service instance if available.</param>
        /// <returns><c>true</c> if the service was resolved; otherwise <c>false</c>.</returns>
        public bool TryGetService<T>(out T service) where T : class
        {
            return _reportManager.TryGetService<T>(out service);
        }

        /// <summary>
        /// Resolves a required service from the container or throws
        /// <see cref="InvalidOperationException"/> when it is not registered.
        /// </summary>
        public T GetRequiredService<T>() where T : class
            => GetService<T>() ?? throw new InvalidOperationException($"Required service '{typeof(T).Name}' is not registered.");

        #endregion

        #region IRichEditorServicesProvider
        /// <summary>
        /// Copies the services required for the preview workflow into the specified target container.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public void CopyRequiredEditorPreviewServices(IServiceContainer targetContainer)
        {
            EnsureInitialized();
            _reportManager.CopyRequiredEditorPreviewServices(targetContainer);
        }

        /// <summary>
        /// Copies the services required for the designer workflow into the specified target container.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public void CopyRequiredEditorDesignServices(IServiceContainer targetContainer)
        {
            EnsureInitialized();
            _reportManager.CopyRequiredEditorDesignServices(targetContainer);
        }

        /// <summary>
        /// Copies all services required by the report (manager services, data providers, and DevExpress built-in
        /// services) into the specified target container so that the target can operate independently.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public void CopyRequiredEditorServices(IServiceContainer targetContainer)
        {
            EnsureInitialized();
            _reportManager.CopyRequiredEditorServices(targetContainer);
        }
        #endregion

        #region IRichReportTemplateExportInfoProvider
        string IRichReport.GetUniqueId()
        {
            var id = $"{_context.ReportInfo.Id}{_context.Properties.AppInfo.AppId}";

            return TemplateHashing.ComputeReportUniqueId(id);
        }
        #endregion

        #region CalculatedFields
        void IRichReport.RefreshCalculatedFields() => LoadCalculatedFields();

        /// <summary>
        /// Called when a calculated field is changed externally; updates the runtime property collection
        /// with the latest stored definition.
        /// </summary>
        /// <param name="fieldName">The name of the calculated field that changed.</param>
        void IRichReport.OnCalculatedFieldChanged(string fieldName)
        {
            if (_calculatedFields != null)
            {
                var field = _context.CalculatedFieldStorage?.FindById(fieldName);
                if (field != null)
                {
                    // Add the field or update it in place if it already exists.
                    _calculatedFields.AddOrUpdate(field.ToProperty());
                }
            }
        }

        /// <summary>
        /// Called when a calculated field is removed externally; removes it from the runtime property collection.
        /// </summary>
        /// <param name="fieldName">The name of the removed calculated field.</param>
        void IRichReport.OnCalculatedFieldRemoved(string fieldName)
        {
            if (_calculatedFields != null)
            {
                _calculatedFields.RemoveByKey(fieldName);
            }
        }

        #endregion

        #region Lazy initialisers

        private void LoadDataFields()
        {
            if (_dataFields == null)
            {
                _dataFields = new RichDataFieldGroupCollection();
            }

            _dataFields.LoadFromSource(_context.DataSource.GetDataFields());
        }

        private void LoadCalculatedFields()
        {
            if (_calculatedFields == null)
            {
                _calculatedFields = new RichCalculatedFieldProperties();
            }

            var storage = _context.CalculatedFieldStorage;
            if (storage is null) return;

            _calculatedFields.LoadFrom(storage.GetCalculatedFields().Select(x => x.ToProperty()));
        }

        #endregion
    }
}

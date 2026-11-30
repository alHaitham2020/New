using DevExpress.XtraRichEdit.Model;
using ISoft.Printing.Shared.Data;
using ISoft.RichEdit.Abstractions;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichEdit.Services.Implementations;
using ISoft.RichReports.Context;
using ISoft.RichReports.Core.Abstractions.Printing;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Data.Sources;
using ISoft.RichReports.Helpers;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Packaging;
using ISoft.RichReports.Services.Editor.Implementations;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Services.Reports.Implementations;
using ISoft.Utils.DataModel;
using ISoft.Utils.Services;
using System;
using System.ComponentModel.Design;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Models.Reports
{
    public interface IRichReportDocument : IRichServiceContainer, IDisposable
    {
        IRichReportModel Model { get; }

        /// <summary>
        /// The immutable template snapshot used to create this document.
        /// The document owns this run-time snapshot; the model owns the shared template storage.
        /// </summary>
        RichReportRunTemplate RunTemplate { get; }

        IRichDocumentProperties DocumentProperties { get; }

        IRichDocumentCustomProperties DocumentCustomProperties { get; }

        IRichDocumentVariablesProperties DocumentVariablesProperties { get; }

        IRichCalculatedFieldProperties CalculatedFieldProperties { get; }

        /// <summary>Reloads calculated-field definitions from the shared model storage.</summary>
        void RefreshCalculatedFields();

        /// <summary>Synchronizes one changed calculated-field definition into this document.</summary>
        void OnCalculatedFieldChanged(string fieldName);

        /// <summary>Removes one calculated-field definition from this document.</summary>
        void OnCalculatedFieldRemoved(string fieldName);
    }

    /// <summary>Internal ownership contract used to keep a shared model alive while documents exist.</summary>
    internal interface IRichReportModelDocumentLifetime
    {
        void AcquireDocumentLease();
        void ReleaseDocumentLease();
    }

    public interface IRichReportModel
    {
        /// <summary>Initializes shared model services and platform-specific template sources.</summary>
        void Initialize();

        IRichReportDataSource DataSource { get; }

        IRichDataFieldGroupCollection DataFields { get; }

        IRichReportProperties Properties { get; }

        IReportInfo ReportInfo { get; }

        IRichReportAppInfo AppInfo { get; }

        IRichReportOptions Options { get; }

        IRichReportPrintPermissionInfo PermissionInfo { get; }

        /// <summary>
        /// Shared template storage. Template-specific mutable state belongs to IRichReportDocument.
        /// </summary>
        IRichReportTemplateStorage TemplateStorage { get; }

        internal IRichReportCalculatedFieldStorage CalculatedFieldStorage { get; }

        /// <summary>Returns calculated-field definitions shared by all documents of this model.</summary>
        System.Collections.Generic.IReadOnlyList<IRichReportCalculatedFieldInfo> GetCalculatedFields();

        /// <summary>Checks whether a display name is already used by another calculated field.</summary>
        bool IsDuplicateCalculatedFieldDisplayName(Guid? fieldId, string displayName);

        IRichReportDocument CreateDocument(RichReportRunTemplate runTemplate);

        Task<IRichReportDocument> CreateDocumentAsync(Guid? templateId, CancellationToken cancellationToken = default);

        Task<IRichReportDocument> CreateDocumentAsync(IRichReportTemplate template, CancellationToken cancellationToken = default);

        string GetUniqueId();
    }

    public abstract class RichReportDocumentBase : ObjectBase, IRichReportDocument, IDisposable
    {
        #region Fields
        private readonly IRichReportModel _model;
        private readonly IRichReportModelDocumentLifetime _modelLifetime;
        private int _modelLeaseReleased;
        /// <summary>
        /// The service container used to register, resolve, and replace services required by the report.
        /// </summary>
        private RichReportDocumentManagerBase _documentManager;

        /// <summary>
        /// Lazily initialized collection of calculated field properties synchronized from storage.
        /// </summary>
        private RichCalculatedFieldProperties _calculatedFields;
        private RichDocumentCustomProperties _customProperties;
        private RichDocumentVariablesProperties _variableProperties;
        private RichDocumentProperties _documentProperties;

        /// <summary>
        /// Run-time template snapshot from which this document was created.
        /// </summary>
        private RichReportRunTemplate _runTemplate;

        /// <summary>
        /// Tracks whether this instance has already been disposed to prevent duplicate cleanup.
        /// </summary>
        private bool _disposed;
        private int _disposeStarted;

        private bool _initialized;

        #endregion

        #region Properties
        protected IRichReportModel Model => _model;

        /// <summary>
        /// Gets the collection of calculated field properties.
        /// On first access, the collection is created and populated from the calculated field storage,
        /// translating stored field definitions into runtime property objects.
        /// </summary>
        public IRichCalculatedFieldProperties CalculatedFieldProperties
        {
            get
            {
                if(_calculatedFields==null)
                {
                    _calculatedFields = GetCalculatedFieldProperties();
                }

                return _calculatedFields!;
            }
        }

        public IRichDocumentCustomProperties CustomProperties
        {
            get
            {
                if (_customProperties == null)
                {
                    _customProperties = GetCustomProperties();
                }

                return _customProperties!;
            }
        }

        public IRichDocumentVariablesProperties VariableProperties
        {
            get
            {
                if (_variableProperties == null)
                {
                    _variableProperties = GetVariableProperties();
                }

                return _variableProperties!;
            }
        }

        public IRichDocumentProperties DocumentProperties
        {
            get
            {
                if(_documentProperties==null)
                {
                    _documentProperties = GetDocumentProperties();
                }

                return _documentProperties!;
            }
        }

        IRichDocumentCustomProperties IRichReportDocument.DocumentCustomProperties => CustomProperties;

        IRichDocumentVariablesProperties IRichReportDocument.DocumentVariablesProperties => VariableProperties;

        IRichReportModel IRichReportDocument.Model => Model;

        public RichReportRunTemplate RunTemplate => _runTemplate;
        #endregion

        #region Constructors

        protected RichReportDocumentBase(IRichReportModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _modelLifetime = model as IRichReportModelDocumentLifetime;
            if (_modelLifetime != null)
                _modelLifetime.AcquireDocumentLease();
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

            _documentManager = CreateDocumentManager();
            try
            {
                _documentManager.Initialize();

                OnInitialized();

                _initialized = true;
            }
            catch
            {
                _documentManager.Dispose();
                _documentManager = null;
                throw;
            }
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
        internal protected abstract RichReportDocumentManagerBase CreateDocumentManager();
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
                throw new InvalidOperationException("The report has not been initialized.");
        }

        protected virtual RichCalculatedFieldProperties GetCalculatedFieldProperties()
        {
            return new RichCalculatedFieldProperties();
        }

        protected virtual RichDocumentCustomProperties GetCustomProperties()
        {
            return new RichDocumentCustomProperties();
        }

        protected virtual RichDocumentVariablesProperties GetVariableProperties()
        {
            return new RichDocumentVariablesProperties();
        }

        protected virtual RichDocumentProperties GetDocumentProperties()
        {
            return new RichDocumentProperties();
        }

        /// <summary>
        /// Performs core resource cleanup. Disposes the service manager and clears the reference.
        /// </summary>
        protected internal virtual void DisposeCore()
        {
            var manager = _documentManager;
            _documentManager = null;
            if (manager != null)
                manager.Dispose();
        }

        /// <summary>
        /// Disposes managed and (optionally) unmanaged resources.
        /// </summary>
        /// <param name="disposing">
        /// <c>true</c> when called from <see cref="Dispose()"/>; <c>false</c> when called from the finalizer.
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            if (Interlocked.Exchange(ref _disposeStarted, 1) != 0)
                return;

            // Mark first so re-entrant or concurrent Dispose calls cannot dispose the same
            // document manager twice, even when a service throws during cleanup.
            _disposed = true;
            try
            {
                if (disposing)
                {
                    // Only dispose managed resources when invoked from the public Dispose path.
                    DisposeCore();
                }
            }
            finally
            {
                ReleaseModelLease();
            }
        }

        private void ReleaseModelLease()
        {
            if (_modelLifetime != null && Interlocked.Exchange(ref _modelLeaseReleased, 1) == 0)
                _modelLifetime.ReleaseDocumentLease();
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
            if (_documentManager != null)
            {
                return _documentManager.GetService<T>();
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
            return _documentManager != null && _documentManager.HasService<T>();
        }

        /// <summary>
        /// Replaces (or adds) a service instance of the specified type.
        /// </summary>
        /// <typeparam name="T">The service contract type.</typeparam>
        /// <param name="newService">The new service instance to register.</param>
        /// <returns>The previous service instance, if any.</returns>
        public virtual T ReplaceService<T>(T newService) where T : class
        {
            if (_documentManager != null)
            {
                return _documentManager.ReplaceService<T>(newService);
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
            if (_documentManager == null)
            {
                service = null;
                return false;
            }

            return _documentManager.TryGetService<T>(out service);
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
            _documentManager.CopyRequiredEditorPreviewServices(targetContainer);
        }

        /// <summary>
        /// Copies the services required for the designer workflow into the specified target container.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public void CopyRequiredEditorDesignServices(IServiceContainer targetContainer)
        {
            EnsureInitialized();
            _documentManager.CopyRequiredEditorDesignServices(targetContainer);
        }

        /// <summary>
        /// Copies all services required by the report (manager services, data providers, and DevExpress built-in
        /// services) into the specified target container so that the target can operate independently.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public void CopyRequiredEditorServices(IServiceContainer targetContainer)
        {
            EnsureInitialized();
            _documentManager.CopyRequiredEditorServices(targetContainer);
        }
        #endregion

        public void LoadDocumentTemplate(RichReportRunTemplate template)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);

            if (_initialized)
                throw new InvalidOperationException("A document template must be loaded before the document is initialized.");

            if (_runTemplate != null)
                throw new InvalidOperationException("A document can be initialized from only one template.");

            // Access the lazy properties first: LoadFrom must never target a null backing field.
            if (template.CalculatedFields != null)
                CalculatedFieldProperties.LoadFrom(template.CalculatedFields.Select(x => x.ToProperty()));

            if (template.CustomProperties != null)
                CustomProperties.LoadFrom(template.CustomProperties);

            if (template.VariableProperties != null)
                VariableProperties.LoadFrom(template.VariableProperties);
            _runTemplate = template;
        }

        /// <summary>
        /// Reloads the calculated-field snapshot for this document. The definitions are shared
        /// in storage, but the resulting property collection belongs to this document instance.
        /// </summary>
        public void RefreshCalculatedFields()
        {
            EnsureInitialized();
            var storage = _model.CalculatedFieldStorage;
            if (storage == null)
                return;

            ((RichCalculatedFieldProperties)CalculatedFieldProperties)
                .LoadFrom(storage.GetCalculatedFields().Select(x => x.ToProperty()));
        }

        /// <summary>Updates a calculated field in this document from shared storage.</summary>
        public void OnCalculatedFieldChanged(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
                throw new ArgumentException("A calculated-field name is required.", nameof(fieldName));

            EnsureInitialized();
            var field = _model.CalculatedFieldStorage?.FindById(fieldName);
            if (field != null)
                ((RichCalculatedFieldProperties)CalculatedFieldProperties).AddOrUpdate(field.ToProperty());
        }

        /// <summary>Removes a calculated field from this document snapshot.</summary>
        public void OnCalculatedFieldRemoved(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
                throw new ArgumentException("A calculated-field name is required.", nameof(fieldName));

            EnsureInitialized();
            ((RichCalculatedFieldProperties)CalculatedFieldProperties).RemoveByKey(fieldName);
        }

        public async Task SaveAsync()
        {
            //await _model.TemplateStorage.SaveAsync()
        }
    }

    /// <summary>
    /// Base report strategy providing core printing functionality across all platforms.
    /// </summary>
    /// <remarks>
    /// This abstract class serves as the foundation for platform-specific rich report implementations.
    /// It exposes report data (fields, calculated fields), manages a service container for dependency
    /// resolution, and orchestrates print/preview/export operations through a dedicated print manager.
    /// Derived classes are expected to register platform-specific services and handle data validation results.
    /// </remarks>
    public abstract class RichReportModelBase<TContext> : ObservableObject, IRichReportModel, IRichReportModelDocumentLifetime, IDisposable where TContext : IRichReportContext
    {
        #region Fields

        /// <summary>
        /// The platform-agnostic report context that provides access to data source, template storage,
        /// calculated field storage, report metadata, and document properties.
        /// </summary>
        private readonly TContext _context;

        /// <summary>
        /// Lazily initialized collection of data fields loaded from the report's data source.
        /// </summary>
        private RichDataFieldGroupCollection _dataFields;

        /// <summary>
        /// Tracks whether this instance has already been disposed to prevent duplicate cleanup.
        /// </summary>
        private bool _disposed;
        private readonly object _lifetimeSync = new object();
        private int _activeDocumentCount;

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
                // The collection is shared by all documents created from this model.
                // Protect its lazy initialization so concurrent first access cannot load it twice.
                lock (_lifetimeSync)
                {
                    ThrowIfDisposedUnderLock();
                    if (_dataFields == null)
                        LoadDataFields();

                    return _dataFields!;
                }
            }
        }

        public IRichReportOptions Options => _options;

        /// <summary>
        /// Gets report metadata (title, etc.) exposed through the <see cref="IRichReport"/> contract.
        /// </summary>
        IReportInfo IRichReportModel.ReportInfo => _context.ReportInfo;

        /// <summary>
        /// Gets the report data source exposed through the <see cref="IRichReport"/> contract.
        /// </summary>
        IRichReportDataSource IRichReportModel.DataSource => _context.DataSource;

        /// <summary>
        /// Gets the template storage used to load/save report templates.
        /// </summary>
        IRichReportTemplateStorage IRichReportModel.TemplateStorage => _context.TemplateStorage;

        /// <summary>
        /// Gets the calculated field storage used to persist calculated field definitions.
        /// </summary>
        IRichReportCalculatedFieldStorage IRichReportModel.CalculatedFieldStorage => _context.CalculatedFieldStorage;

        System.Collections.Generic.IReadOnlyList<IRichReportCalculatedFieldInfo> IRichReportModel.GetCalculatedFields()
            => _context.CalculatedFieldStorage?.GetCalculatedFields()?.ToList()
               ?? new System.Collections.Generic.List<IRichReportCalculatedFieldInfo>();

        bool IRichReportModel.IsDuplicateCalculatedFieldDisplayName(Guid? fieldId, string displayName)
            => _context.CalculatedFieldStorage != null
               && _context.CalculatedFieldStorage.IsDuplicateDisplayName(fieldId, displayName);

        /// <summary>
        /// Gets the print permission information that controls printing rights.
        /// </summary>
        IRichReportPrintPermissionInfo IRichReportModel.PermissionInfo => _context.PermissionInfo;

        /// <summary>
        /// Gets general report properties.
        /// </summary>
        IRichReportProperties IRichReportModel.Properties => _context.Properties;

        IRichReportAppInfo IRichReportModel.AppInfo => _context.Properties.AppInfo;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RichReportBase"/> class.
        /// Creates the service manager and print manager, then triggers runtime initialization
        /// (which registers all required services).
        /// </summary>
        /// <param name="context">The report context supplying platform-specific data and services.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        protected RichReportModelBase(TContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

        }

        #endregion

        #region Public Actions

        /// <summary>
        /// Called by the report factory after the report has been constructed.
        /// </summary>
        public void Initialize()
        {
            // Initialization and disposal share one gate. This prevents Dispose from tearing
            // down the context while OnInitialized is still registering model services.
            lock (_lifetimeSync)
            {
                ThrowIfDisposedUnderLock();
                if (_initialized)
                    return;

                _options = CreateOptions() ?? throw new InvalidOperationException("The report options factory returned null.");
                OnInitialized();
                _initialized = true;
            }
        }

        // Finalizer: only unmanaged resources should be released here; managed cleanup lives in Dispose(bool).
        ~RichReportModelBase()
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
        internal protected abstract RichReportDocumentBase CreateReportDocument();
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
            lock (_lifetimeSync)
            {
                ThrowIfDisposedUnderLock();
                if (!_initialized)
                    throw new InvalidOperationException("The report has not been initialized.");
            }
        }

        private void ThrowIfDisposedUnderLock()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);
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
            // Documents are independently created and owned by their callers.
            // The model must not dispose documents it did not create or retain.
        }

        /// <summary>
        /// Disposes managed and (optionally) unmanaged resources.
        /// </summary>
        /// <param name="disposing">
        /// <c>true</c> when called from <see cref="Dispose()"/>; <c>false</c> when called from the finalizer.
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            lock (_lifetimeSync)
            {
                if (_disposed)
                    return;

                // A model is shared infrastructure. It cannot be torn down while any document
                // still holds a lease against its data source, template storage, or context.
                if (disposing && _activeDocumentCount > 0)
                {
                    throw new InvalidOperationException(
                        "The report model cannot be disposed while active documents still depend on it. " +
                        "Dispose all documents before disposing the model.");
                }

                _disposed = true;
            }

            if (disposing)
            {
                // Cleanup outside the lock: user/service disposal code must not run under the
                // lifetime gate. The disposed flag prevents any new document leases.
                DisposeCore();
            }
        }

        void IRichReportModelDocumentLifetime.AcquireDocumentLease()
        {
            lock (_lifetimeSync)
            {
                if (_disposed)
                    throw new ObjectDisposedException(GetType().Name);

                checked { _activeDocumentCount++; }
            }
        }

        void IRichReportModelDocumentLifetime.ReleaseDocumentLease()
        {
            lock (_lifetimeSync)
            {
                if (_activeDocumentCount <= 0)
                    throw new InvalidOperationException("The report model document lease count is unbalanced.");

                _activeDocumentCount--;
            }
        }

        /// <summary>Number of currently active documents retaining this model.</summary>
        protected int ActiveDocumentCount
        {
            get { lock (_lifetimeSync) return _activeDocumentCount; }
        }

        #endregion

        #region IRichReportTemplateExportInfoProvider
        string IRichReportModel.GetUniqueId()
        {
            var id = $"{_context.ReportInfo.Id}{_context.Properties.AppInfo.AppId}";

            return TemplateHashing.ComputeReportUniqueId(id);
        }
        #endregion

        #region Lazy initialisers
        private void LoadDataFields()
        {
            if (_dataFields == null)
                _dataFields = new RichDataFieldGroupCollection();

            _dataFields.LoadFromSource(_context.DataSource.GetDataFields());
        }
        #endregion



        public IRichReportDocument CreateDocument(RichReportRunTemplate runTemplate)
        {
            if (runTemplate == null)
                throw new ArgumentNullException(nameof(runTemplate));

            EnsureInitialized();

            var document = CreateReportDocument();
            if (document == null)
                throw new InvalidOperationException("The document factory returned null.");

            try
            {
                document.LoadDocumentTemplate(runTemplate);
                document.Initialize();
                return document;
            }
            catch
            {
                document.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Loads a stored template and creates an independent document from its package.
        /// The returned document is owned by the caller and must be disposed by the caller.
        /// </summary>
        public async Task<IRichReportDocument> CreateDocumentAsync(
            Guid? templateId,
            CancellationToken cancellationToken = default)
        {
            // Loading a template touches the shared context before a document exists.
            // Hold a temporary model lease for the complete asynchronous operation so a
            // concurrent Dispose cannot invalidate TemplateStorage midway through the load.
            var lifetime = (IRichReportModelDocumentLifetime)this;
            lifetime.AcquireDocumentLease();
            try
            {
                EnsureInitialized();
                cancellationToken.ThrowIfCancellationRequested();

                var template = await _context.TemplateStorage
                    .LoadAsync(templateId, cancellationToken)
                    .ConfigureAwait(false);

                if (template == null)
                    throw new InvalidOperationException("The requested report template was not found.");

                cancellationToken.ThrowIfCancellationRequested();
                return await CreateDocumentAsync(template, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                lifetime.ReleaseDocumentLease();
            }
        }

        /// <summary>
        /// Creates an independent document from a loaded template package.
        /// This overload deliberately does not upgrade or persist the template; callers that
        /// require version migration must run the template-upgrade workflow first.
        /// </summary>
        public Task<IRichReportDocument> CreateDocumentAsync(
            IRichReportTemplate template,
            CancellationToken cancellationToken = default)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            EnsureInitialized();
            cancellationToken.ThrowIfCancellationRequested();

            var runTemplate = RichTemplatePackage.Read(template.Id, template.Content);
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(CreateDocument(runTemplate));
        }
    }

    /// <summary>
    /// Owns all DevExpress/RichEdit services required by one report instance.
    /// This class is the only owner of the ServiceManager.
    /// </summary>
    public abstract class RichReportDocumentManagerBase : IRichReportManager
    {
        #region Fields
        private readonly IRichReportDocument _document;
        private ServiceManager _serviceManager;
        private bool _initialized;
        private bool _disposed;
        #endregion

        protected RichReportDocumentManagerBase(IRichReportDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            _document = document;
        }

        #region Properties
        public bool IsInitialized => _initialized;

        protected IRichReportDocument Document => _document;
        #endregion

        #region Protected Actions
        /// <summary>
        /// Initializes the manager after the complete report object has been constructed.
        /// </summary>
        public void Initialize()
        {
            ThrowIfDisposed();

            if (_initialized)
                return;

            _serviceManager = CreateServiceManager() ?? throw new InvalidOperationException("The service manager factory returned null.");
            try
            {
                OnInitializeInRuntime();
                _initialized = true;
            }
            catch
            {
                DisposeServiceManager();
                _disposed = true;
                throw;
            }
        }

        /// <summary>
        /// Override only when a platform needs a different DevExpress service manager.
        /// </summary>
        protected virtual ServiceManager CreateServiceManager()
        {
            return new ServiceManager();
        }

        /// <summary>
        /// Runtime hook. It is deliberately called by Initialize(), never by the constructor.
        /// </summary>
        protected virtual void OnInitializeInRuntime()
        {
            RegisterServices();
        }

        private void RegisterServices()
        {
            RegisterDataServices();
            RegisterEditorServices();
            RegisterDxEditorServices();
            RegisterPreviewServices();
            RegisterReportServices();
            RegisterPlatformSpecificServices();
        }

        protected virtual void RegisterDataServices()
        {
            AddService(typeof(IRichDataFieldsProvider),
                (provider, _) => new RichDataFieldsProvider(_document.Model.DataFields));

            AddService(typeof(IRichEditDataFieldsManagerService),
                (provider, _) => new RichEditDataFieldsManagerService(
                    provider.GetService<IRichDataFieldsProvider>()));
        }

        protected virtual void RegisterEditorServices()
        {
            AddService(typeof(IRichEditFieldsManagerService), new RichEditFieldsManagerService());
            AddService(typeof(IRichEditDocumentFieldManagerService), new RichEditDocumentFieldManagerService());

            // These services are document-scoped: each one must resolve properties from
            // the document that owns this manager, never from a shared report instance.
            AddService(typeof(IRichEditDocumentPropertiesManagerService),
                new RichEditDocumentPropertiesManagerService(Document));

            AddService(typeof(IRichEditDocumentCustomPropertiesManagerService),
                new RichEditDocumentCustomPropertiesManagerService(Document));

            AddService(typeof(IRichEditDocumentVariablePropertiesManagerService),
                new RichEditDocumentVariableManagerService(Document));

            AddService(typeof(IRichEditCalculatedFieldPropertiesManagerService),
                new RichEditCalculatedFieldManagerService(Document));
        }

        protected virtual void RegisterDxEditorServices()
        {
            // One shared instance implements both DevExpress mail-merge contracts.
            var mailMergeDataService = new RichEditMailMergeDataService(
                GetService<IRichEditDataFieldsManagerService>(),
                GetService<IRichEditCalculatedFieldPropertiesManagerService>());

            AddService(typeof(IFieldDataService), mailMergeDataService);
            AddService(typeof(IMailMergeDataService), mailMergeDataService);
            AddService(typeof(IFieldCalculatorService), new RichEditFieldCalculatorService());
        }

        protected virtual void RegisterPreviewServices()
        {
            AddService(typeof(IRichEditDocumentRenderingService),
                (provider, _) => new RichEditDocumentRenderingService(
                    provider.GetService<IRichEditDocumentFieldManagerService>()));

            AddService(typeof(IRichEditMailMergeExecutionService),
                new RichEditMailMergeExecutionService());

            AddService(typeof(IRichEditUriStreamRegistrationService),
                new RichEditUriStreamProviderManagerService());
        }

        protected virtual void RegisterReportServices()
        {
            AddService(typeof(IRichReportPrintingService), new RichReportDocumentPrintingService(Document));
            //AddService(typeof(IRichReportPrintingService), new RichReportPrintingService(_report));
            //AddService(typeof(IRichReportTemplateExportingService), new RichReportTemplateExportingService(_report));
            //AddService(typeof(IRichReportTemplateImportingService), new RichReportTemplateImportingService(_report));
            //AddService(typeof(IRichReportTemplatesUpgradeService), new RichReportTemplatesUpgradeService(_report));
            //AddService(typeof(IRichReportTemplateLoadService), new RichReportTemplateLoadService(_report));
        }

        /// <summary>
        /// Platform-specific managers override this to register WPF/other platform services.
        /// </summary>
        protected virtual void RegisterPlatformSpecificServices()
        {

        }

        #endregion

        #region Public Actions
        public void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(serviceType, callback, promote);
        }

        public void AddService(Type serviceType, ServiceCreatorCallback callback)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(serviceType, callback);
        }

        public void AddService<T>(ServiceCreatorCallback callback)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(typeof(T), callback);
        }

        public void AddService(Type serviceType, object serviceInstance, bool promote)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(serviceType, serviceInstance, promote);
        }

        public void AddService<T>(object serviceInstance)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(typeof(T), serviceInstance);
        }

        public void AddService(Type serviceType, object serviceInstance)
        {
            EnsureInitializedOrInitializing();
            _serviceManager.AddService(serviceType, serviceInstance);
        }

        public void RemoveService(Type serviceType, bool promote)
        {
            EnsureInitialized();
            _serviceManager.RemoveService(serviceType, promote);
        }

        public void RemoveService(Type serviceType)
        {
            EnsureInitialized();
            _serviceManager.RemoveService(serviceType);
        }

        public virtual object GetService(Type serviceType)
        {
            if (_disposed || _serviceManager == null)
                return null;

            return _serviceManager.GetService(serviceType);
        }

        public virtual T GetService<T>() where T : class
        {
            return ServiceExtensions.GetService<T>(this);
        }

        public virtual bool HasService<T>() where T : class
        {
            return GetService<T>() != null;
        }

        public virtual T ReplaceService<T>(T newService) where T : class
        {
            EnsureInitialized();
            return ServiceExtensions.ReplaceService(this, newService);
        }

        public bool TryGetService<T>(out T service) where T : class
        {
            service = GetService<T>();
            return service != null;
        }

        public void PerformWithServiceIfNotNull<T>(Action<T> callback) where T : class
        {
            ServiceProviderExtensions.PerformIfNotNull(this, callback);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            // Mark the manager terminal before disposing services. Service cleanup can call
            // back into the manager; those calls must not observe a live manager.
            _disposed = true;
            _initialized = false;
            DisposeServiceManager();
        }

        #endregion

        #region Copy Services
        /// <summary>
        /// Copies the services required for the preview workflow into the specified target container.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public virtual void CopyRequiredEditorPreviewServices(IServiceContainer targetContainer)
        {
            CopyRequiredEditorServices(targetContainer);
        }

        /// <summary>
        /// Copies the services required for the designer workflow into the specified target container.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public virtual void CopyRequiredEditorDesignServices(IServiceContainer targetContainer)
        {
            CopyRequiredEditorServices(targetContainer);
        }

        /// <summary>
        /// Copies all services required by the report (manager services, data providers, and DevExpress built-in
        /// services) into the specified target container so that the target can operate independently.
        /// </summary>
        /// <param name="targetContainer">The container that will inherit the required services.</param>
        public virtual void CopyRequiredEditorServices(IServiceContainer targetContainer)
        {
            if (targetContainer == null)
                throw new ArgumentNullException(nameof(targetContainer));

            EnsureInitialized();

            targetContainer.InheritService<IRichEditDocumentVariablePropertiesManagerService>(this);
            targetContainer.InheritService<IRichEditDocumentPropertiesManagerService>(this);
            targetContainer.InheritService<IRichEditDocumentCustomPropertiesManagerService>(this);
            targetContainer.InheritService<IRichEditCalculatedFieldPropertiesManagerService>(this);
            targetContainer.InheritService<IRichEditDocumentFieldManagerService>(this);
            targetContainer.InheritService<IRichEditFieldsManagerService>(this);

            targetContainer.InheritService<IRichDataFieldsProvider>(this);
            targetContainer.InheritService<IRichEditDataFieldsManagerService>(this);

            // built in devexpress services
            targetContainer.InheritService<IFieldDataService>(this);
            targetContainer.InheritService<IMailMergeDataService>(this);
            targetContainer.InheritService<IFieldCalculatorService>(this);
        }
        #endregion

        #region Privet Actions
        private void EnsureInitializedOrInitializing()
        {
            ThrowIfDisposed();
            if (_serviceManager == null)
                throw new InvalidOperationException("The report manager has not been initialized.");
        }

        private void EnsureInitialized()
        {
            ThrowIfDisposed();
            if (!_initialized)
                throw new InvalidOperationException("The report manager has not been initialized.");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);
        }

        private void DisposeServiceManager()
        {
            var manager = _serviceManager;
            _serviceManager = null;
            if (manager != null)
                manager.Dispose();
        }
        #endregion
    }
}

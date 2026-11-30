using DevExpress.XtraRichEdit.Model;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichEdit.Services.Implementations;
using ISoft.RichReports.Data.Fields;
using ISoft.RichReports.Services.Editor.Implementations;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Services.Reports.Implementations;
using ISoft.Utils.Services;
using System;
using System.ComponentModel.Design;

namespace ISoft.RichReports.Models.Reports
{
    /// <summary>
    /// Owns all DevExpress/RichEdit services required by one report instance.
    /// This class is the only owner of the ServiceManager.
    /// </summary>
    public abstract class RichReportManagerBase : IRichReportManager
    {
        #region Fields
        private readonly IRichReport _report;
        private ServiceManager _serviceManager;
        private bool _initialized;
        private bool _disposed;
        #endregion

        protected RichReportManagerBase(IRichReport report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            _report = report;
        }

        #region Properties
        public bool IsInitialized => _initialized;

        protected IRichReport Report => _report;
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
                (provider, _) => new RichDataFieldsProvider(_report.DataFields));

            AddService(typeof(IRichEditDataFieldsManagerService),
                (provider, _) => new RichEditDataFieldsManagerService(
                    provider.GetService<IRichDataFieldsProvider>()));
        }

        protected virtual void RegisterEditorServices()
        {
            AddService(typeof(IRichEditFieldsManagerService), new RichEditFieldsManagerService());
            AddService(typeof(IRichEditDocumentFieldManagerService), new RichEditDocumentFieldManagerService());

            AddService(typeof(IRichEditDocumentPropertiesManagerService),
                new RichEditDocumentPropertiesManagerService(_report));

            AddService(typeof(IRichEditDocumentCustomPropertiesManagerService),
                new RichEditDocumentCustomPropertiesManagerService(_report));

            AddService(typeof(IRichEditDocumentVariablePropertiesManagerService),
                new RichEditDocumentVariableManagerService(_report));

            AddService(typeof(IRichEditCalculatedFieldPropertiesManagerService),
                new RichEditCalculatedFieldManagerService(_report));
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
            AddService(typeof(IRichReportPrintingService), new RichReportPrintingService(_report));
            AddService(typeof(IRichReportTemplateExportingService), new RichReportTemplateExportingService(_report));
            AddService(typeof(IRichReportTemplateImportingService), new RichReportTemplateImportingService(_report));
            AddService(typeof(IRichReportTemplatesUpgradeService), new RichReportTemplatesUpgradeService(_report));
            AddService(typeof(IRichReportTemplateLoadService), new RichReportTemplateLoadService(_report));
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

            DisposeServiceManager();
            _initialized = false;
            _disposed = true;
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
            if (_serviceManager != null)
            {
                _serviceManager.Dispose();
                _serviceManager = null;
            }
        }
        #endregion

    }
}

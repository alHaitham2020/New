using DevExpress.Office.Services;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit;
using ISoft.RichEdit.Abstractions;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Documents.Servers;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.Utils.Helpers;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Preview
{
    /// <summary>
    /// Main template processor that coordinates template loading, mail merge, rendering,
    /// and output operations (preview, print, export, save).
    /// </summary>
    /// <remarks>
    /// Two <see cref="RichDocumentServer"/> instances are maintained:
    /// <list type="bullet">
    ///   <item><description><c>_sourceServer</c> holds the template exactly as loaded from the source.</description></item>
    ///   <item><description><c>_targetServer</c> receives the mail-merge output; print/export operations act on it.</description></item>
    /// </list>
    /// Instances are created through the <see cref="Create"/> factory method.
    /// </remarks>
    public class RichDocumentPreviewServer : IRichDocumentPreviewServer, IDisposable
    {
        #region Fields

        private readonly IRichServiceContainer _serviceContainer;
        private readonly RichDocumentServer _sourceServer;
        private readonly RichDocumentServer _targetServer;

        private bool _isTemplateLoaded;
        private bool _isMailMergeExecuted;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of <see cref="RichDocumentPreviewServer"/>.
        /// Prefer the <see cref="Create"/> factory method to construct instances.
        /// </summary>
        protected RichDocumentPreviewServer(IRichServiceContainer serviceContainer)
        {
            ArgumentGuardHelper.ArgumentNotNull(serviceContainer, nameof(serviceContainer));

            _serviceContainer = serviceContainer;
            _sourceServer = new RichDocumentServer();
            _targetServer = new RichDocumentServer();

            RegisterServices();
            SubscribeEvents();
        }

        /// <summary>
        /// Creates a new <see cref="RichDocumentPreviewServer"/> bound to the supplied service container.
        /// </summary>
        public static IRichDocumentPreviewServer Create(IRichServiceContainer serviceContainer)
            => new RichDocumentPreviewServer(serviceContainer);

        #endregion

        #region Public Methods

        /// <summary>
        /// Loads a document template into the source server and renders it. The template's
        /// document and custom properties are updated before rendering.
        /// </summary>
        /// <param name="templateSource">The template source; must contain content.</param>
        /// <param name="format">The template format; defaults to RTF.</param>
        public async Task LoadTemplateAsync(IRichDocumentTemplateSource templateSource, DocumentFormat? format = null)
        {
            ArgumentGuardHelper.ArgumentNotNull(templateSource, nameof(templateSource));

            if (templateSource.Content == null)
                throw new ArgumentException("Template source must contain content.", nameof(templateSource));

            _isTemplateLoaded = false;

            var loaded = await _sourceServer.LoadTemplateAsync(
                templateSource.Content,
                format);

            if (!loaded)
                throw new InvalidOperationException("Failed to load template content.");

            UpdateDocumentProperties(templateSource);
            UpdateCustomProprties();

            await _serviceContainer
                .GetRequiredService<IRichEditDocumentRenderingService>()
                .RenderAsync(_sourceServer.Document);

            // Only flag as loaded once the full load + render pipeline has succeeded.
            _isTemplateLoaded = true;
        }

        /// <summary>
        /// Executes a mail merge against the loaded template using the supplied data source.
        /// The result is written to the target server.
        /// </summary>
        /// <param name="dataSource">The mail-merge data source.</param>
        /// <param name="options">Optional mail-merge options; created from the source server when null.</param>
        public async Task FillDataAsync(object dataSource, DevExpress.XtraRichEdit.API.Native.MailMergeOptions options = null)
        {
            EnsureTemplateLoaded();
            ArgumentGuardHelper.ArgumentNotNull(dataSource, nameof(dataSource));

            _isMailMergeExecuted = false;

            options ??= _sourceServer.CreateMailMergeOptions();
            options.DataSource = dataSource;

            await _serviceContainer
                .GetRequiredService<IRichEditMailMergeExecutionService>()
                .ExecuteMailMergeAsync(_sourceServer, options, _targetServer);

            _isMailMergeExecuted = true;
        }

        /// <summary>Saves the loaded template content to a byte array.</summary>
        /// <param name="format">The target format; defaults to RTF.</param>
        public byte[] SaveTemplate(DocumentFormat? format = null)
        {
            EnsureTemplateLoaded();
            return _sourceServer.SaveTemplate(format);
        }

        /// <summary>Asynchronously saves the loaded template content to a byte array.</summary>
        /// <param name="format">The target format; defaults to RTF.</param>
        public async Task<byte[]> SaveTemplateAsync(DocumentFormat? format = null)
        {
            EnsureTemplateLoaded();
            return await _sourceServer.SaveTemplateAsync(format);
        }

        /// <summary>Asynchronously saves the loaded template content to a file.</summary>
        /// <param name="fileName">The destination file path.</param>
        /// <param name="format">The target format; defaults to RTF.</param>
        public async Task SaveTemplateAsync(string fileName, DocumentFormat? format = null)
        {
            EnsureTemplateLoaded();
            await _sourceServer.SaveTemplateAsync(fileName, format);
        }

        /// <summary>Asynchronously saves the loaded template content to a stream.</summary>
        /// <param name="stream">The destination stream.</param>
        /// <param name="format">The target format; defaults to RTF.</param>
        public async Task SaveTemplateAsync(Stream stream, DocumentFormat? format = null)
        {
            EnsureTemplateLoaded();
            await _sourceServer.SaveTemplateAsync(stream, format);
        }

        /// <summary>Shows a print preview of the mail-merged document.</summary>
        public void ShowPrintPreview(string title = null)
            => ExecutePrintOperation((service, server) => service.ShowPrintPreview(server, title));

        /// <summary>Shows the system print dialog for the mail-merged document.</summary>
        public void ShowPrintDialog()
            => ExecutePrintOperation((service, server) => service.ShowPrintDialog(server));

        /// <summary>Prints the mail-merged document directly (no dialog).</summary>
        public void Print()
            => ExecutePrintOperation((service, server) => service.Print(server));

        /// <summary>Exports the mail-merged document to the requested format.</summary>
        public void Export(ExportFormat format, string defaultFileName = null)
            => ExecutePrintOperation((service, server) => service.Export(server, format, defaultFileName));

        #endregion

        #region Private Methods

        private void RegisterServices()
        {
            // Only the source server inherits the caller's services. The target server is used
            // purely as a mail-merge sink and relies on events (see SubscribeEvents). If any
            // operation executed on the target server later needs container services, add:
            //   _serviceContainer.CopyRequiredPreviewServices(_targetServer);
            _serviceContainer.CopyRequiredEditorPreviewServices(_sourceServer);
            RegisterUriStreamProviders();
        }

        private void SubscribeEvents()
        {
            var mailMergeClient = _serviceContainer.GetService<IRichMailMergeClientService>();
            if (mailMergeClient != null)
            {
                _sourceServer.MailMergeStarted += (s, e) => mailMergeClient.Started(e);
                _sourceServer.MailMergeFinished += (s, e) => mailMergeClient.Finished(e);
                _sourceServer.MailMergeRecordStarted += (s, e) => mailMergeClient.RecordStarted(e);
                _sourceServer.MailMergeRecordFinished += (s, e) => mailMergeClient.RecordFinished(e);
            }

            var variableManager = _serviceContainer.GetService<IRichEditDocumentVariablePropertiesManagerService>();
            if (variableManager != null)
            {
                _targetServer.CalculateDocumentVariable += (s, e) => variableManager.Calculate(e);
            }
        }

        protected virtual void RegisterUriStreamProviders()
        {
            var streamService = _sourceServer.GetService<IUriStreamService>();
            if (streamService == null) return;

            _serviceContainer.GetService<IRichEditUriStreamRegistrationService>()
                ?.RegisterUriStreamProviders(streamService);
        }

        protected virtual void UpdateCustomProprties()
        {
            var service = _serviceContainer.GetService<IRichEditDocumentCustomPropertiesManagerService>();
            if (service == null) return;

            _sourceServer.Document.ExecuteOperation(d => service.UpdateProperties(d.CustomProperties));
        }

        protected virtual void UpdateDocumentProperties(IRichDocumentTemplateSource template)
        {
            var service = _serviceContainer.GetService<IRichEditDocumentPropertiesManagerService>();
            if (service == null) return;

            _sourceServer.Document.ExecuteOperation(d => service.UpdatePreviewProperties(d.DocumentProperties, template.Template));
        }

        protected void ExecutePrintOperation(Action<IRichEditDocumentPrintingService, RichDocumentServer> action)
        {
            EnsureTemplateLoaded();
            EnsureMailMergeExecuted();

            var service = _serviceContainer.GetRequiredService<IRichEditDocumentPrintingService>();
            action(service, _targetServer);
        }

        private void EnsureTemplateLoaded()
        {
            if (!_isTemplateLoaded)
                throw new InvalidOperationException("Template is not loaded. Call LoadTemplateAsync first.");
        }

        private void EnsureMailMergeExecuted()
        {
            if (!_isMailMergeExecuted)
                throw new InvalidOperationException("Mail merge has not been executed. Call FillDataAsync first.");
        }

        #endregion

        #region Helpers

        #endregion

        #region IDisposable

        public void Dispose()
        {
            _sourceServer?.Dispose();
            _targetServer?.Dispose();
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}

using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Models
{
    /// <summary>
    /// Owns the active document for one designer window. The model is shared and is never
    /// disposed by this session; documents created by the session are owned by the session.
    /// All document transitions are serialized.
    /// </summary>
    public sealed class XpfRichReportDesignerDocumentSession : IDisposable
    {
        // Keep the semaphore alive for the session lifetime. Disposing it while callers are
        // queued can cause otherwise valid waiters to fail with ObjectDisposedException.
        private readonly SemaphoreSlim _transitionLock = new SemaphoreSlim(1, 1);
        private int _disposeRequested;
        private bool _disposed;
        private IRichReportDocument _document;
        private IRichReportTemplate _template;

        public XpfRichReportDesignerDocumentSession(IXpfRichReportModel model)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public IXpfRichReportModel Model { get; }
        public IRichReportDocument Document => _document;
        public IRichReportTemplate Template => _template;
        public bool HasDocument => _document != null;
        public bool IsDisposed => Volatile.Read(ref _disposeRequested) != 0;

        public event EventHandler DocumentChanged;

        /// <summary>
        /// Creates the replacement before releasing the current document. If creation fails
        /// or is cancelled, the current document remains active and usable.
        /// </summary>
        public async Task OpenAsync(IRichReportTemplate template, CancellationToken cancellationToken = default)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            ThrowIfDisposalRequested();
            IRichReportDocument nextDocument = null;
            IRichReportDocument previousDocument = null;
            Exception disposalError = null;
            bool changed = false;

            await _transitionLock.WaitAsync(cancellationToken).ConfigureAwait(true);
            try
            {
                ThrowIfDisposed();
                cancellationToken.ThrowIfCancellationRequested();

                nextDocument = await Model.CreateDocumentAsync(template, cancellationToken).ConfigureAwait(true);
                if (nextDocument == null)
                    throw new InvalidOperationException("The report model returned a null document.");

                // Do not publish a document if cancellation arrived after creation completed.
                cancellationToken.ThrowIfCancellationRequested();
                ThrowIfDisposed();

                previousDocument = _document;
                _document = nextDocument;
                _template = template;
                nextDocument = null; // ownership transferred to this session
                changed = true;

                // A failure disposing the previous document must not hide the new state from
                // observers. Publish the change first, then rethrow the cleanup failure.
                disposalError = TryDispose(previousDocument);
            }
            finally
            {
                _transitionLock.Release();
                if (nextDocument != null)
                    nextDocument.Dispose();
            }

            if (changed)
                OnDocumentChanged();

            Rethrow(disposalError);
        }

        /// <summary>Loads and opens a stored template as one serialized transition.</summary>
        public async Task OpenAsync(Guid? templateId, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposalRequested();
            IRichReportDocument nextDocument = null;
            IRichReportDocument previousDocument = null;
            Exception disposalError = null;
            bool changed = false;

            await _transitionLock.WaitAsync(cancellationToken).ConfigureAwait(true);
            try
            {
                ThrowIfDisposed();
                cancellationToken.ThrowIfCancellationRequested();

                var template = await Model.TemplateStorage.LoadAsync(templateId, cancellationToken).ConfigureAwait(true);
                if (template == null)
                    throw new InvalidOperationException("The requested report template was not found.");

                nextDocument = await Model.CreateDocumentAsync(template, cancellationToken).ConfigureAwait(true);
                if (nextDocument == null)
                    throw new InvalidOperationException("The report model returned a null document.");

                cancellationToken.ThrowIfCancellationRequested();
                ThrowIfDisposed();

                previousDocument = _document;
                _document = nextDocument;
                _template = template;
                nextDocument = null;
                changed = true;
                disposalError = TryDispose(previousDocument);
            }
            finally
            {
                _transitionLock.Release();
                if (nextDocument != null)
                    nextDocument.Dispose();
            }

            if (changed)
                OnDocumentChanged();

            Rethrow(disposalError);
        }

        /// <summary>Closes the active document but leaves the shared model alive.</summary>
        public async Task CloseAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDisposalRequested();
            IRichReportDocument previousDocument = null;
            bool changed = false;

            await _transitionLock.WaitAsync(cancellationToken).ConfigureAwait(true);
            try
            {
                ThrowIfDisposed();
                previousDocument = _document;
                _document = null;
                _template = null;
                changed = previousDocument != null;
            }
            finally
            {
                _transitionLock.Release();
            }

            // Notify even if document cleanup fails; observers must see the already-committed
            // empty session state and must not continue using the disposed document.
            Exception disposalError = TryDispose(previousDocument);
            if (changed)
                OnDocumentChanged();
            Rethrow(disposalError);
        }

        private void OnDocumentChanged()
        {
            var handler = DocumentChanged;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private static Exception TryDispose(IDisposable disposable)
        {
            if (disposable == null)
                return null;

            try
            {
                disposable.Dispose();
                return null;
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        private static void Rethrow(Exception exception)
        {
            if (exception != null)
                ExceptionDispatchInfo.Capture(exception).Throw();
        }

        private void ThrowIfDisposalRequested()
        {
            if (Volatile.Read(ref _disposeRequested) != 0)
                throw new ObjectDisposedException(nameof(XpfRichReportDesignerDocumentSession));
        }

        private void ThrowIfDisposed()
        {
            if (_disposed || Volatile.Read(ref _disposeRequested) != 0)
                throw new ObjectDisposedException(nameof(XpfRichReportDesignerDocumentSession));
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposeRequested, 1) != 0)
                return;

            IRichReportDocument previousDocument = null;
            bool changed = false;

            _transitionLock.Wait();
            try
            {
                if (!_disposed)
                {
                    _disposed = true;
                    previousDocument = _document;
                    _document = null;
                    _template = null;
                    changed = previousDocument != null;
                }
            }
            finally
            {
                _transitionLock.Release();
            }

            // State is already terminal. Notify observers regardless of cleanup success.
            Exception disposalError = TryDispose(previousDocument);
            if (changed)
                OnDocumentChanged();
            Rethrow(disposalError);
        }
    }
}

using DevExpress.XtraRichEdit.API.Native;
using ISoft.RichEdit.Documents.Native;
using ISoft.RichEdit.Documents.Servers;
using ISoft.RichEdit.Fields.Core;
using ISoft.RichEdit.RichProperties;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Upgrade
{
    public class RichReportTemplateUpgradeManager : IRichReportTemplateUpgradeManager, IDisposable
    {
        private readonly IRichReport _report;
        private readonly RichDocumentServer _sourceServer;

        private bool _disposed;

        protected IRichReport Report => _report;

        protected RichReportTemplateUpgradeManager(IRichReport report)
        {
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));

            _report = report;
            _sourceServer = new RichDocumentServer();

            // Wire shared editor/preview services into the internal document server.
            _report.CopyRequiredEditorPreviewServices(_sourceServer);
        }

        public static RichReportTemplateUpgradeManager Create(IRichReport report)
            => new RichReportTemplateUpgradeManager(report);

        // ── Public API ─────────────────────────────────────────────────────────

        public async Task<RichReportTemplateUpgradeResult> UpgradeAsync(
           RichReportTemplateUpgradeRequest request,
           CancellationToken ct = default)
        {
            ThrowIfDisposed();
            ArgumentGuardHelper.ArgumentNotNull(request, nameof(request));

            var templateSource = request.Template;

            return request.Strategy switch
            {
                RichTemplateUpgradeStrategy.NoUpgradeNeeded
                => CreateResult(templateSource, templateSource, RichTemplateUpgradeStatus.NoChanges),

                RichTemplateUpgradeStrategy.Rejected
                => throw RichReportTemplateUpgradeHelper.CreateRejectionException(templateSource),

                RichTemplateUpgradeStrategy.UpgradeRequired or RichTemplateUpgradeStrategy.UpgradeLegacy
                => await PerformUpgradeAsync(templateSource, request.CurrentVersion, ct).ConfigureAwait(false),

                _ => throw new InvalidOperationException("Unhandled upgrade strategy."),
            };
        }

        // ── Upgrade pipeline ──────────────────────────────────────────────────

        private async Task<RichReportTemplateUpgradeResult> PerformUpgradeAsync(
            IRichReportTemplate templateSource,
            RichReportTemplateVersion currentVersion,
            CancellationToken ct)
        {
            if (templateSource.Content == null)
                throw new ArgumentException("Template source must contain content.", nameof(templateSource));

            var loaded = await _sourceServer.LoadTemplateAsync(templateSource.Content, ct).ConfigureAwait(false);
            if (!loaded)
                throw new InvalidOperationException("Failed to load template content.");

            var contentChanged = await UpgradeTemplateDocument(_sourceServer.Document).ConfigureAwait(false);

            var upgraded = templateSource.CreateCloneCopy();

            if (contentChanged)
            {
                upgraded.Content = await _sourceServer.SaveTemplateAsync().ConfigureAwait(false);
            }

            // Always stamp the current version — even when content was unchanged —
            // so subsequent opens short-circuit via NoUpgradeNeeded.
            UpdateTemplateMetadata(upgraded, currentVersion);

            return CreateResult(
                templateSource,
                upgraded,
                RichTemplateUpgradeStatus.Upgraded);
        }

        private static RichReportTemplateUpgradeResult CreateResult(
            IRichReportTemplate orginal,
            IRichReportTemplate upgraded,
            RichTemplateUpgradeStatus status)
            => new(orginal, upgraded, status);

        // ── Upgrade core ──────────────────────────────────────────────────────

        protected virtual Task<bool> UpgradeTemplateDocument(Document document)
        {
            var service = _report.GetRequiredService<IRichEditDocumentFieldManagerService>();

            var anyReplaced = false;

            document.ExecuteOperation(doc =>
            {
                service.ExecuteWithDocumentFields(
                    doc,
                    c => c.FieldType == RichEditFieldType.DocPropertyField,
                    (sd, fieldInfo) =>
                    {
                        var replacement = MapLegacyFieldProperty(fieldInfo.FieldCode.FieldProperty);
                        if (replacement == null) return;

                        fieldInfo.FieldCode.Arguments.UpdateValue(0, replacement);
                        sd.ReplaceFieldCode(fieldInfo.Field, fieldInfo.FieldCode.Build());
                        anyReplaced = true;
                    });
            });

            return Task.FromResult(anyReplaced);
        }

        private static string MapLegacyFieldProperty(string legacyProperty) =>
            legacyProperty switch
            {
                "Modified" => RichDocumentPropertyNames.LastSavedTime,
                "Created" => RichDocumentPropertyNames.CreateTime,
                "Description" => RichDocumentPropertyNames.Comments,
                "LastModifiedBy" => RichDocumentPropertyNames.LastSavedBy,
                "Application" => RichDocumentPropertyNames.NameOfApplication,
                "Creator" => RichDocumentPropertyNames.Author,
                _ => null,
            };

        protected virtual void UpdateTemplateMetadata(RichReportTemplate template, RichReportTemplateVersion currentVersion)
        {
            template.Version = currentVersion;
        }

        // ── Dispose ───────────────────────────────────────────────────────────

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(RichReportTemplateUpgradeManager));
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _sourceServer.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}

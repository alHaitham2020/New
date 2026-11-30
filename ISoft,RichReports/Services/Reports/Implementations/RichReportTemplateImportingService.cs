using ISoft.RichReports.Core.Templates.Export;
using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Services.Reports.Abstractions;
using ISoft.RichReports.Validation;
using ISoft.Utils.Data;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Services.Reports.Implementations
{
    /// <summary>
    /// Facade over the template-import pipeline: load → validate → analyze → import.
    /// Every heavy operation is delegated to a dedicated collaborator so this class
    /// stays a thin, side-effect-free orchestrator.
    /// </summary>
    public class RichReportTemplateImportingService : IRichReportTemplateImportingService
    {
        private readonly IRichReport _report;
        private readonly IRichReportTemplatePackageLoader _packageLoader;
        private readonly IRichReportTemplatePackageValidator _packageValidator;
        private readonly IRichReportTemplatePackageAnalyzer _packageAnalyzer;
        private readonly IRichReportTemplatePackageImporter _importProcessor;

        /// <summary>
        /// Convenience ctor that wires the default concrete implementations.
        /// Prefer the 5-arg ctor in DI-based setups so every collaborator is
        /// injectable (tests, alternative implementations).
        /// </summary>
        public RichReportTemplateImportingService(IRichReport report)
            : this(
                report,
                new RichReportTemplatePackageLoader(),
                new RichReportTemplatePackageValidator(),
                new RichReportTemplatePackageAnalyzer(),
                new RichReportTemplatePackageImporter())
        {
        }

        public RichReportTemplateImportingService(
            IRichReport report,
            IRichReportTemplatePackageLoader packageLoader,
            IRichReportTemplatePackageValidator packageValidator,
            IRichReportTemplatePackageAnalyzer packageAnalyzer,
            IRichReportTemplatePackageImporter importProcessor)
        {
            // Every dependency is required — a null collaborator would only fail
            // much later with a confusing NRE.
            _report = report ?? throw new ArgumentNullException(nameof(report));
            _packageLoader = packageLoader ?? throw new ArgumentNullException(nameof(packageLoader));
            _packageValidator = packageValidator ?? throw new ArgumentNullException(nameof(packageValidator));
            _packageAnalyzer = packageAnalyzer ?? throw new ArgumentNullException(nameof(packageAnalyzer));
            _importProcessor = importProcessor ?? throw new ArgumentNullException(nameof(importProcessor));
        }

        public async Task<RichReportTemplatePackageValidationResult> ValidatePackageAsync(
            string filePath, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("file path is required", nameof(filePath));

            var package = await _packageLoader
                .LoadFromFileAsync(filePath, ct)
                .ConfigureAwait(false);

            return ValidatePackageCore(package);
        }

        public async Task<RichReportTemplatePackageValidationResult> ValidatePackageAsync(
            Stream stream, CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(stream, nameof(stream));

            var package = await _packageLoader
                .LoadFromStreamAsync(stream, ct)
                .ConfigureAwait(false);

            return ValidatePackageCore(package);
        }

        public Task<RichReportTemplatePackageAnalysisResult> AnalyzePackageAsync(
            RichReportTemplatePackage package, CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(package, nameof(package));

            return _packageAnalyzer.AnalyzeAsync(package, _report, ct);
        }

        public Task<RichReportTemplateImportResult> ImportAsync(
            RichReportTemplateImportRequest request,
            RichReportTemplatePackageImportOptions options,
            IProgress<ProgressData> progress = null,
            CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(request, nameof(request));
            ArgumentGuardHelper.ArgumentNotNull(options, nameof(options));

            // Pass-through — the processor owns the pipeline; we only guard args.
            return _importProcessor.ImportAsync(_report, request, options, progress, ct);
        }

        public async Task<RichReportTemplateImportResult> ImportFromFileAsync(
            string filePath,
            IReadOnlyList<RichReportCalculatedFieldImportItem> calculatedFieldImportItems,
            RichReportTemplatePackageImportOptions options,
            IProgress<ProgressData> progress = null,
            CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(options, nameof(options));

            // Load + validate in one round-trip.
            var validation = await ValidatePackageAsync(filePath, ct).ConfigureAwait(false);

            // Never start the pipeline on a package that failed validation.
            if (validation is { IsValid: false })
            {
                throw new RichTemplateImportException(
                    "Cannot process an invalid package.",
                    TemplateImportFailureReason.InvalidTemplate);
            }

            var request = new RichReportTemplateImportRequest
            {
                Package = validation.Package,
                CalculatedFields = calculatedFieldImportItems,
            };

            return await ImportAsync(request, options, progress, ct).ConfigureAwait(false);
        }

        private RichReportTemplatePackageValidationResult ValidatePackageCore(
            RichReportTemplatePackage package)
        {
            ArgumentGuardHelper.ArgumentNotNull(package, nameof(package));

            // Validation is CPU-bound — no need for an async variant.
            var importOptions = _report.Options.ImportOptions;

            var validationOptions = new RichReportTemplatePackageValidationOptions
            {
                AppMismatchPolicy = importOptions.AppMismatchPolicy,
                ReportMismatchPolicy = importOptions.ReportMismatchPolicy,
            };

            return _packageValidator.Validate(package, _report, validationOptions);
        }
    }
}

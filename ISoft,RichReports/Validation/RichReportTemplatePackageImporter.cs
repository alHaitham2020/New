using ISoft.RichReports.Core.Templates.Import;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Upgrade;
using ISoft.Utils.Data;
using ISoft.Utils.Extentions;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportTemplatePackageImporter
    {
        Task<RichReportTemplateImportResult> ImportAsync(
            IRichReport report,
            RichReportTemplateImportRequest request,
            RichReportTemplatePackageImportOptions options,
            IProgress<ProgressData> progress = null,
            CancellationToken ct = default);
    }

    /// <summary>
    /// Orchestrates the rich-report template import pipeline:
    ///   validate → upgrade → identity policy → calculated fields → result.
    /// The processor is stateless; every step is expressed as a small helper.
    /// </summary>
    public sealed class RichReportTemplatePackageImporter : IRichReportTemplatePackageImporter
    {
        private const string MsgPreparing = "جارٍ تجهيز القالب...";
        private const string MsgUpgrading = "جارٍ التحقق من الإصدار وترقيته...";
        private const string MsgCfPreparing = "جارٍ تجهيز الحقول المحسوبة...";
        private const string MsgCfApplying = "جارٍ حفظ الحقول المحسوبة...";
        private const string MsgFinalizing = "جارٍ إنهاء عملية الاستيراد...";
        private const string MsgCompleted = "تم استيراد القالب بنجاح";

        public async Task<RichReportTemplateImportResult> ImportAsync(
            IRichReport report,
            RichReportTemplateImportRequest request,
            RichReportTemplatePackageImportOptions options,
            IProgress<ProgressData> progress = null,
            CancellationToken ct = default)
        {
            ArgumentGuardHelper.ArgumentNotNull(report, nameof(report));
            ArgumentGuardHelper.ArgumentNotNull(request, nameof(request));

            // ── 1) Upgrade (the only stage that may mutate the template schema) ──
           await progress.ReportProgressAsync(5, MsgUpgrading);

            var (template, wasUpgraded) = await UpgradeIfNeededAsync(report, request, options, ct).ConfigureAwait(false);

            await progress.ReportProgressAsync(10, MsgPreparing);

            // ── 2) Identity policy ────────────────────────────────────────────────
            // OPTIMIZATION: only reserve a fresh name when the policy actually renames.
            var needsRename = options.TemplateIdentityPolicy == RichTemplateIdentityPolicy.RegenerateIdAndRename;
            var newName = needsRename
                ? await report.TemplateStorage.GetNewNameAsync().ConfigureAwait(false)
                : null;

            var (finalTemplate, identityChanged) = ApplyIdentityPolicy(template, options.TemplateIdentityPolicy, newName);

            // ── 3) Prepare calculated-field resolutions (no I/O yet) ─────────────
            await progress.ReportProgressAsync(40, MsgCfPreparing);
            var cfResults = PrepareCalculatedFields(request);

            // ── 4) Persist only the fields that were actually accepted ──────────
            await progress.ReportProgressAsync(60, MsgCfApplying);

            var fieldsToSave = cfResults
                .Where(x => x.ApplyResultType != RichCalculatedFieldApplyResultType.Skipped)
                .Select(x => x.FieldInfo.WithReportId(report.ReportInfo.Id))
                .ToList();

            // OPTIMIZATION: skip the round-trip when there is nothing to save.
            if (fieldsToSave.Count > 0)
            {
                await report.CalculatedFieldStorage
                    .SaveFieldsAsync(fieldsToSave, ct)
                    .ConfigureAwait(false);
            }

            // ── 5) Result assembly ──────────────────────────────────────────────
            await progress.ReportProgressAsync(80, MsgFinalizing);

            var result = new RichReportTemplateImportResult
            {
                Template = finalTemplate,
                WasUpgraded = wasUpgraded,
                IdentityChanged = identityChanged,
                CalculatedFieldApplyResults = cfResults,
            };

            progress.ReportProgress(100, MsgCompleted);
            return result;
        }

        /// <summary>
        /// Runs the upgrade service only when the package is older than the app
        /// (or has no version). Returns the original template untouched otherwise.
        /// </summary>
        private static async Task<(IRichReportTemplate Template, bool WasUpgraded)> UpgradeIfNeededAsync(
            IRichReport report,
            RichReportTemplateImportRequest request,
            RichReportTemplatePackageImportOptions options,
            CancellationToken ct)
        {
            if (!options.UpgradeTemplateIfNeeded)
                return (request.Package.Template, false);

            return await RichReportTemplateUpgradeHelper.UpgradeTemplateIfNeededAsync(report, request.Package.Template, ct);
        }

        /// <summary>
        /// Applies the identity policy (Id / name) to the template.
        /// A clone is created so the original package template is never mutated.
        /// </summary>
        private static (IRichReportTemplate Template, bool Changed) ApplyIdentityPolicy(
            IRichReportTemplate template,
            RichTemplateIdentityPolicy policy,
            string rename)
        {
            Guid newId;
            string newName = string.Empty;
            bool changed;

            switch (policy)
            {
                case RichTemplateIdentityPolicy.PreserveIdentity:
                    // Keep the existing Id if present; only assign when missing.
                    newId = template.Id ?? Guid.NewGuid();
                    newName = string.IsNullOrWhiteSpace(template.Name) ? rename : template.Name;
                    changed = template.Id is null;
                    break;

                case RichTemplateIdentityPolicy.RegenerateId:
                    newId = Guid.NewGuid();
                    changed = true;
                    break;

                case RichTemplateIdentityPolicy.RegenerateIdAndRename:
                    newId = Guid.NewGuid();
                    newName = rename;
                    changed = true;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown TemplateIdentityPolicy: {policy}.");
            }

            if (!changed)
                return (template, false);

            var clone = template.CreateCloneCopy();
            clone.Id = newId;
            clone.Name = newName;
            return (clone, true);
        }

        /// <summary>
        /// Resolves every package calculated field against the caller's
        /// per-field decisions. No storage I/O happens here — pure mapping.
        /// </summary>
        private static List<RichCalculatedFieldApplyResultItem> PrepareCalculatedFields(RichReportTemplateImportRequest request)
        {
            var results = new List<RichCalculatedFieldApplyResultItem>();

            var packageFields = request.Package.CalculatedFields;
            if (packageFields is null || packageFields.Count == 0)
                return results;

            // Case-insensitive lookup by field name. Duplicates are collapsed
            // by keeping the last resolution (caller's most recent decision wins).
            //var importFields = (request.CalculatedFields ?? Enumerable.Empty<RichReportCalculatedFieldImportItem>())
            //    .Where(r => !string.IsNullOrWhiteSpace(r.FieldName))
            //    .GroupBy(r => r.FieldName, RichReportCalculatedFieldHelper.FieldNameComparer)
            //    .ToDictionary(g => g.Key, g => g.Last(), RichReportCalculatedFieldHelper.FieldNameComparer);

            var importFields = (request.CalculatedFields ?? Enumerable.Empty<RichReportCalculatedFieldImportItem>())
                .Where(e => e is not null && e.Id != Guid.Empty)
                .GroupBy(e => e.Id)
                .Select(g => g.Last())
                .ToDictionary(g => g.Id);

            foreach (var pkgField in packageFields)
            {
                if (!pkgField.IsValid())
                    continue;

                if (!importFields.TryGetValue(pkgField.Id, out var decision))
                {
                    // No explicit resolution → skip (safer than silent import).
                    results.Add(new RichCalculatedFieldApplyResultItem(pkgField, RichCalculatedFieldApplyResultType.Skipped));
                    continue;
                }

                results.Add(ApplyDecision(pkgField, decision));
            }

            return results;
        }

        /// <summary>
        /// Translates a caller decision into a concrete apply-result item.
        /// </summary>
        private static RichCalculatedFieldApplyResultItem ApplyDecision(
            RichReportCalculatedFieldInfo pkgField,
            RichReportCalculatedFieldImportItem decision)
        {
            return decision.Action switch
            {
                RichReportCalculatedFieldImportAction.KeepExisting => new RichCalculatedFieldApplyResultItem(
                                        pkgField, RichCalculatedFieldApplyResultType.Skipped),

                RichReportCalculatedFieldImportAction.Import => new RichCalculatedFieldApplyResultItem(
                                        pkgField, RichCalculatedFieldApplyResultType.Imported),

                RichReportCalculatedFieldImportAction.Replace => new RichCalculatedFieldApplyResultItem(
                                        pkgField, RichCalculatedFieldApplyResultType.Replaced),

                RichReportCalculatedFieldImportAction.Rename => new RichCalculatedFieldApplyResultItem(
                                        pkgField.WithRename(decision.RenamedFieldDisplayName),
                                        RichCalculatedFieldApplyResultType.Renamed),

                _ => new RichCalculatedFieldApplyResultItem(
                                        pkgField, RichCalculatedFieldApplyResultType.Skipped),
            };
        }
    }
}

using ISoft.RichReports.Fields;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichReports.Validation
{
    public interface IRichReportCalculatedFieldsConflictDetector
    {
        IReadOnlyList<RichReportCalculatedFieldConflict> DetectConflicts(
            IReadOnlyList<IRichReportCalculatedFieldInfo> packageFields,
            IReadOnlyList<IRichReportCalculatedFieldInfo> reportFields);
    }

    public sealed class RichReportCalculatedFieldsConflictDetector : IRichReportCalculatedFieldsConflictDetector
    {
        public IReadOnlyList<RichReportCalculatedFieldConflict> DetectConflicts(
            IReadOnlyList<IRichReportCalculatedFieldInfo> packageFields,
            IReadOnlyList<IRichReportCalculatedFieldInfo> reportFields)
        {
            if (packageFields is null || packageFields.Count == 0)
                return [];

            var reportByName = reportFields
                .Where(f => f.IsValid())
                .ToDictionary(f => f.Id);

            var result = new List<RichReportCalculatedFieldConflict>(packageFields.Count);

            foreach (var pkgField in packageFields)
            {
                if (!pkgField.IsValid()) continue;

                if (!reportByName.TryGetValue(pkgField.Id, out var existing))
                {
                    result.Add(new RichReportCalculatedFieldConflict(
                        pkgField, null, RichReportCalculatedFieldConflictKind.NewInPackage, []));
                    continue;
                }

                var diffs = GetDifferences(pkgField, existing);
                var kind = diffs.Count == 0
                    ? RichReportCalculatedFieldConflictKind.Identical
                    : RichReportCalculatedFieldConflictKind.Different;

                result.Add(new RichReportCalculatedFieldConflict(pkgField, existing, kind, diffs));
            }

            return result;
        }

        private static IReadOnlyList<string> GetDifferences(
            IRichReportCalculatedFieldInfo pkg,
            IRichReportCalculatedFieldInfo existing)
        {
            var diffs = new List<string>();

            if (!string.Equals(pkg.DisplayName, existing.DisplayName, StringComparison.OrdinalIgnoreCase))
                diffs.Add(nameof(IRichReportCalculatedFieldInfo.DisplayName));

            if (pkg.FieldType != existing.FieldType)
                diffs.Add(nameof(IRichReportCalculatedFieldInfo.FieldType));

            if (!string.Equals(pkg.DataMember, existing.DataMember, StringComparison.OrdinalIgnoreCase))
                diffs.Add(nameof(IRichReportCalculatedFieldInfo.DataMember));

            if (!string.Equals(pkg.Expression, existing.Expression, StringComparison.OrdinalIgnoreCase))
                diffs.Add(nameof(IRichReportCalculatedFieldInfo.Expression));

            return diffs;
        }
    }
}

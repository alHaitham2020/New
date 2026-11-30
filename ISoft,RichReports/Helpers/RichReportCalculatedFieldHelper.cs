using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Core.Utilities;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichReports.Helpers
{
    internal static class RichReportCalculatedFieldHelper
    {
        public static IEqualityComparer<string> FieldNameComparer => StringComparer.OrdinalIgnoreCase;

        public static string GenerateNewFieldName()
        {
            return $"{RichReportCalculatedFieldModel.FieldNamePrefix}_{Guid.NewGuid()}";
        }

        public static RichCalculatedFieldProperty ToProperty(this IRichReportCalculatedFieldInfo fieldInfo)
        {
            return new RichCalculatedFieldProperty(
                         fieldInfo.FieldName,
                         fieldInfo.DisplayName,
                         fieldInfo.FieldType.ToClrType(),
                         fieldInfo.DataMember,
                         fieldInfo.Expression);
        }

        public static RichReportCalculatedFieldInfo FromProperty(this IRichCalculatedFieldProperty property, int? reportId)
        {
            return new RichReportCalculatedFieldInfo
            {
                Id = property.Name.ConvertToGuidSafe(),
                DisplayName = property.DisplayName,
                DataMember = property.DataMember,
                Expression = property.Expression,
                ReportId = reportId,
                FieldType = RichCalculatedFieldTypeMapper.FromClrType(property.PropertyType),
            };
        }

        public static string SuggestDisplayRename(string displayName, IReadOnlyCollection<string> existingNames)
        {
            if (string.IsNullOrWhiteSpace(displayName)) displayName = RichReportCalculatedFieldModel.DisplayNamePrefix;
            var used = new HashSet<string>(existingNames ?? [], StringComparer.OrdinalIgnoreCase);
            var candidate = $"{displayName}";
            var counter = 1;
            while (used.Contains(candidate))
                candidate = $"{displayName}_{counter++}";
            return candidate;
        }

        internal static string GenerateFieldDisplayName(IEnumerable<IRichReportCalculatedFieldInfo> fields)
        {
            int index = 1;
            while (fields.Any((IRichReportCalculatedFieldInfo w) => w.DisplayName == $"{RichReportCalculatedFieldModel.DisplayNamePrefix}_{index}"))
            {
                index++;
            }

            return $"{RichReportCalculatedFieldModel.DisplayNamePrefix}_{index}";
        }
    }
}

using ISoft.Utils.Extentions;
using System;
using System.Security.Cryptography;

namespace ISoft.RichReports.Core.Templates.Helpers
{
    internal static class TemplateHashing
    {
        public static string ComputeTemplateContentChecksum(byte[] data)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(data);
            return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
        }

        public static string ComputeReportUniqueId(string id)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(id.ToBytes());
            return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}

using System;

namespace ISoft.RichReports.Core.Templates.Export
{
    public sealed class RichReportTemplateExportResult
    {
        public RichReportTemplateExportResult(string payload, RichReportTemplatePackage data, long payloadByteLength)
        {
            Payload = payload ?? throw new ArgumentNullException(nameof(payload));
            Data = data ?? throw new ArgumentNullException(nameof(data));
            PayloadByteLength = payloadByteLength;
        }

        /// <summary>JSON payload ready to be written to disk / sent over the wire.</summary>
        public string Payload { get; }

        /// <summary>The in-memory package that was serialized (useful for logging / audit).</summary>
        public RichReportTemplatePackage Data { get; }

        /// <summary>Byte length of <see cref="Payload"/> in UTF-8.</summary>
        public long PayloadByteLength { get; }
    }
}

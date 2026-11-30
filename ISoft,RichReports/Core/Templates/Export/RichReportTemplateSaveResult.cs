using System;

namespace ISoft.RichReports.Core.Templates.Export
{
    public sealed class RichReportTemplateSaveResult
    {
        public RichReportTemplateSaveResult(string payload, long payloadByteLength)
        {
            Payload = payload ?? throw new ArgumentNullException(nameof(payload));
            PayloadByteLength = payloadByteLength;
        }

        /// <summary>JSON payload ready to be written to disk / sent over the wire.</summary>
        public string Payload { get; }

        /// <summary>Byte length of <see cref="Payload"/> in UTF-8.</summary>
        public long PayloadByteLength { get; }
    }
}

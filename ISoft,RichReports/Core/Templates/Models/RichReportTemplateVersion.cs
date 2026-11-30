using ISoft.RichReports.Core.Constants;

namespace ISoft.RichReports.Core.Templates.Models
{
    public readonly struct RichReportTemplateVersion
    {
        public static readonly RichReportTemplateVersion Current = new(RichReportsLibraryInfo.CurrentVersion);

        private readonly string _value;

        public RichReportTemplateVersion(string value)
        {
            _value = value;
        }

        /// <summary>
        /// Returns the full string representation.
        /// </summary>
        public override string ToString() => _value;

        /// <summary>
        /// Implicit conversion to string returns the full.
        /// </summary>
        public static implicit operator string(RichReportTemplateVersion version) => version._value;
    }
}

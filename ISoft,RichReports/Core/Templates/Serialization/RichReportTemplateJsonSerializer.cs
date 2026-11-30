using ISoft.RichReports.Core.Templates.Models;

namespace ISoft.RichReports.Core.Templates.Serialization
{
    public class RichReportTemplateJsonSerializer : IRichReportTemplateSerializer
    {
        public IRichReportTemplate Deserialize(string layout) => RichReportTemplateSerializationHelper.Deserialize(layout);

        public RichReportTemplate DeserializeFromFile(string path) => RichReportTemplateSerializationHelper.DeserializeFromFile(path);

        public string Serialize(RichReportTemplate template) => RichReportTemplateSerializationHelper.Serialize(template);

        public void SerializeToFile(RichReportTemplate template, string path) => RichReportTemplateSerializationHelper.SerializeToFile(template, path);
    }
}

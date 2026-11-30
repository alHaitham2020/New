namespace ISoft.RichReports.Core.Templates.Models
{
    public interface IRichReportTemplateSerializer
    {
        string Serialize(RichReportTemplate template);

        IRichReportTemplate Deserialize(string layout);

        void SerializeToFile(RichReportTemplate template, string path);

        RichReportTemplate DeserializeFromFile(string path);
    }
}

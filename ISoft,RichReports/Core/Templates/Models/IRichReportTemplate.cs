using System;

namespace ISoft.RichReports.Core.Templates.Models
{
    public interface IRichReportTemplate : IRichReportTemplateData
    {
        internal void UpdateContent(byte[] data);

        internal void UpdateThumbnail(byte[] data);

        string GetDesignerTitle();

        string GetDisplayName();

        string GetPreviewTitle();

        IRichReportTemplate WithNewId(Guid id);

        IRichReportTemplate WithNewIdAndName(Guid id,string name);

        RichReportTemplateData CreateTemplateData();

        RichReportTemplate CreateCloneCopy();
    }
}

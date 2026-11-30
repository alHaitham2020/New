using System.Windows.Media;

namespace ISoft.Wpf.RichReports.ViewModels
{
    public class RichReportTemplatePackagePreviewInfo
    {
        public virtual string TemplateName { get;  set; }

        public virtual string TemplateVersion { get;  set; }

        public virtual ImageSource TemplateThumbnail { get;  set; }

        public virtual string ExportedByApp { get;  set; }

        public virtual string ExportedAtUtc { get;  set; }

        public virtual int TotalFieldCount { get;  set; }

        public virtual int UnknownFieldCount { get;  set; }

        public virtual int CalculatedFieldCount { get;  set; }

        public string CurrentVersion { get; set; }

        public virtual bool UpgradeRequired { get;  set; }
    }
}

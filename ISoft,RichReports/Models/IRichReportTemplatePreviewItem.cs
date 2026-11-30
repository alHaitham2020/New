using System;

namespace ISoft.RichReports.Models
{
    public interface IRichReportTemplatePreviewItem
    {
        Guid? Id { get; }

        string Name { get; }

        bool? IsShared { get; }

        DateTime? ModifiedDate { get; }

        byte[] Content { get;}

        string Version { get; }

        Guid? OwnerId { get; }

        string OwnerName { get;}

        void ClearPreview();

        void RefreshPreview();
    }
}

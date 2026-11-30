using System;
using System.Threading.Tasks;

namespace ISoft.RichReports.Models
{
    public interface IRichReportCalculatedFieldModelOwner
    {
        bool IsDuplicateFieldDisplayName(Guid? id, string name);

        Task SaveAsync(RichReportCalculatedFieldModel model);
    }
}

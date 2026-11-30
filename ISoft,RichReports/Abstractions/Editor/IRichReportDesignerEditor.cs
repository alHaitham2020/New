using DevExpress.XtraRichEdit;
using ISoft.RichReports.Designer;
using ISoft.RichReports.Models;

namespace ISoft.RichReports.Abstractions.Editor
{
    public interface IRichReportDesignerEditor : IRichEditControl
    {
        bool FieldHighlightingEnabled { get; }

        IRichReportDesigner Designer { get; }

        void ShowCalculatedFieldsForm();

        void ShowCalculatedFieldModelForm(RichReportCalculatedFieldModel model, IRichReportCalculatedFieldModelOwner owner);

        void OnFieldHighlightingEnabledChanged();
    }
}

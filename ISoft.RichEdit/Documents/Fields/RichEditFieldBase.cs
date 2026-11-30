using DevExpress.XtraRichEdit.Fields;

namespace ISoft.RichEdit.Documents.Fields
{
    public abstract class RichEditFieldBase : CalculatedFieldBase, IRichEditField
    {
        public abstract string DisplayName { get; }

        public abstract string DefaultDisplayName { get; }
    }
}

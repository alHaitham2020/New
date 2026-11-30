using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Core;
using ISoft.Utils.DataModel;

namespace ISoft.RichEdit.Fields.Options
{
    public abstract class RichFieldOptionsBase : ObjectBase, IRichFieldOptions
    {
        public abstract RichEditFieldType FieldType { get; }

        public virtual bool CanApplyArgumentValue(string propertyName)
        {
            return true;
        }

        public virtual bool CanApplySwitchValue(string propertyName)
        {
            return true;
        }

        public virtual void Write(IRichFieldCode fieldCode)
        {

        }

        public virtual void Read(IRichFieldCode fieldCode)
        {

        }

        public virtual void Reset()
        {

        }
    }
}

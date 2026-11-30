using ISoft.RichEdit.Fields.Codes;
using ISoft.RichEdit.Fields.Options;

namespace ISoft.RichEdit.Fields.Instructions
{
    public interface IRichFieldInstructionsReader
    {
        object Read(IRichFieldCode fieldCode);

        T ReadeAs<T>(IRichFieldCode fieldCode) where T : class, IRichFieldOptions;

        bool TryReadeAs<T>(IRichFieldCode fieldCode, out T result) where T : class, IRichFieldOptions;

        void Populate(IRichFieldCode fieldCode, object options);

        void Populate(IRichFieldCode fieldCode, object options, InstructionsBuilderTargets targets);
    }
}

using ISoft.RichEdit.Fields.Formatting;
using System;

namespace ISoft.RichEdit.RichProperties
{
    public interface IRichProperty : ICloneable
    {
        string Name { get; }

        string DisplayName { get; }

        Type PropertyType { get; }

        RichEditFieldFormat? Format { get; }

        object DefaultValue { get; }

        bool AllowUseDefaultEmptyValue {  get; }

        bool IsVisible { get; }

        bool HasFormat { get; }
    }
}

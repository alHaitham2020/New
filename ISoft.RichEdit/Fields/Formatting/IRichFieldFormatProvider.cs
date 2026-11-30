using System;
using System.Collections.Generic;

namespace ISoft.RichEdit.Fields.Formatting
{
    // Non-generic interface for manager
    public interface IRichFieldFormatProvider
    {
        RichEditFieldFormatType FormatType { get; }

        RichEditFieldFormat[] GetAllFormats();

        RichEditFieldFormat? GetFormatByName(string name);

        bool TryGetFormatByName(string name, out RichEditFieldFormat result);

        string GetDefaultFormatValue(Type dataType);

        bool TryGetDefaultFormat(Type dataType, out RichEditFieldFormat? result);

        bool TryGetDefaultFormatValue(Type dataType, out string result);

        bool HasDefaultFormatValue(Type dataType);

        RichEditFieldFormat? GetDefaultFormat(Type dataType);

        List<string> GetAvailableFormatValues(Type dataType);

        List<RichEditFieldFormat> GetAvailableFormats(Type dataType);

        RichEditFieldFormatType? GetFormatTypeForValue(string formatValue);

        RichEditFieldFormat? GetFormatForValue(string formatValue);

        bool TryGetFormatForValue(string formatValue, out RichEditFieldFormat resultFormat);

    }

    public interface IRichFieldFormatProvider<TFormatId> : IRichFieldFormatProvider where TFormatId : struct
    {
        void Register(TFormatId formatType, string displayName, string value);

        void Unregister(TFormatId formatType);

        RichEditFieldFormat? GetFormat(TFormatId type);

        bool TryGetFormat(TFormatId formatType, out RichEditFieldFormat result);

        bool HasFormat(TFormatId formatType);
    }
}

using ISoft.RichEdit.Fields.Switches;
using System;
using System.Collections.Generic;

namespace ISoft.RichEdit.Fields.Formatting
{
    public interface IRichFieldFormatManager
    {
        List<string> GetAvailableFormatValues(Type dataType);

        List<RichEditFieldFormat> GetAvailableFormats(Type dataType);

        RichEditFieldFormat? GetDefaultFormat(Type dataType);

        string GetDefaultFormatValue(Type dataType);

        RichEditFieldFormat? GetFormat(string name);

        RichEditFieldFormatType? GetFormatTypeForValue(string formatValue);

        RichSwitchType GetSwitchType(string switchCode);

        IRichFieldFormatProvider GetProvider(RichEditFieldFormatType formatType);

        void RegisterProvider(IRichFieldFormatProvider provider);

        bool HasProvider(RichEditFieldFormatType formatType);

        bool HasDefaultFormatValue(Type dataType);

        RichEditFieldFormat? GetFormatForValue(RichEditFieldFormatType formatType,string formatValue);

        bool TryGetFormatForValue(RichEditFieldFormatType formatType, string formatValue, out RichEditFieldFormat resultFormat);
    }
}

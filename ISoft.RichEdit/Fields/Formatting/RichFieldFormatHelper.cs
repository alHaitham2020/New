using ISoft.RichEdit.Fields.Switches;
using System;

namespace ISoft.RichEdit.Fields.Formatting
{
    /// <summary>
    /// Format definitions for common data types (please move it to the new above startegy)
    /// </summary>
    public static class RichFieldFormatHelper
    {
        public static string GetDefaultFormatValue(Type type)
        {
            return RichFieldFormatManager.Current.GetDefaultFormatValue(type);
        }

        public static RichEditFieldFormat? GetDefaultFormat(Type type)
        {
            return RichFieldFormatManager.Current.GetDefaultFormat(type);
        }

        public static RichEditFieldFormat? GetFormatOrDefault(this RichEditFieldFormat? format, Type type)
        {
            if (!RichEditFieldFormat.IsNullOrEmpty(format)) 
                return format;

            return GetDefaultFormat(type);
        }

        public static RichEditFieldFormat? GetDateTimeFormat(RichFieldDateTimeFormatType type)
        {
            return RichFieldFormatManager.Current.GetDateTimeFormatProvider().GetFormat(type);
        }

        public static RichEditFieldFormat? GetNumericFormat(RichFieldNumericFormatType type)
        {
            return RichFieldFormatManager.Current.GetNumericFormatProvider().GetFormat(type);
        }

        public static RichEditFieldFormat? GetGeneralFormat(RichFieldGeneralFormatType type)
        {
            return RichFieldFormatManager.Current.GetGeneralFormatProvider().GetFormat(type);
        }

        public static RichSwitchType ToSwitchType(this RichEditFieldFormatType formatType)
        {
            return formatType switch
            {
                RichEditFieldFormatType.None => RichSwitchType.None,
                RichEditFieldFormatType.Numeric => RichSwitchType.Numeric,
                RichEditFieldFormatType.DateTime => RichSwitchType.DateTime,
                RichEditFieldFormatType.General => RichSwitchType.General,
                _ => throw new NotImplementedException(nameof(formatType)),
            };
        }

        public static RichEditFieldFormatType ToFormatType(this RichSwitchType switchType)
        {
            return switchType switch
            {
                RichSwitchType.None => RichEditFieldFormatType.None,
                RichSwitchType.Numeric => RichEditFieldFormatType.Numeric,
                RichSwitchType.DateTime => RichEditFieldFormatType.DateTime,
                RichSwitchType.General => RichEditFieldFormatType.General,
                _ => throw new NotImplementedException(nameof(switchType)),
            };
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichEdit.Fields.Formatting
{
    public enum RichFieldGeneralFormatType
    {
        Upper,
        Lower,
        FirstCap,
        Caps
    }

    public interface IRichFieldGeneralFormatProvider : IRichFieldFormatProvider<RichFieldGeneralFormatType>
    {

    }

    public class RichFieldGeneralFormatProvider : RichFieldFormatProviderBase<RichFieldGeneralFormatType>, IRichFieldGeneralFormatProvider
    {
        public override RichEditFieldFormatType FormatType => RichEditFieldFormatType.General;

        public RichFieldGeneralFormatProvider()
        {

        }

        protected override void PopulateFormats()
        {
            // Register general formats
            Register(RichFieldGeneralFormatType.Upper, RichEditFieldFormat.General("Upper", "Upper", "UPPERCASE"));
            Register(RichFieldGeneralFormatType.Lower, RichEditFieldFormat.General("Lower", "Lower", "lowercase"));
            Register(RichFieldGeneralFormatType.FirstCap, RichEditFieldFormat.General("FirstCap", "FirstCap", "First Cap"));
            Register(RichFieldGeneralFormatType.Caps, RichEditFieldFormat.General("Caps", "Caps", "CAPS"));
        }

        protected override void PopulateDefaultFormats()
        {
            // Register default formats for types
            //RegisterDefaultFormat(typeof(string), RichFieldGeneralFormatType.FirstCap);
        }

        protected override List<RichEditFieldFormat> GetAvailableFormatsInternal(Type dataType)
        {
            var formats = new List<RichEditFieldFormat>();

            if (dataType == null)
                return formats;

            if (dataType == typeof(string))
                return Formats.Values.ToList();

            return formats;
        }
    }
}

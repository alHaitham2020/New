using DevExpress.Mvvm.Native;

namespace ISoft.RichEdit.Fields.Formatting
{
    public static class RichFieldFormatManagerExtensions
    {
        public static TProvider GetFormatProvider<TProvider>(this IRichFieldFormatManager manager, RichEditFieldFormatType formatType) 
            where TProvider : class, IRichFieldFormatProvider
        {
            return manager.GetProvider(formatType).With(x => x as TProvider);
        }

        public static RichEditFieldFormat? GetFormatById<TId>(this IRichFieldFormatManager manager, TId id) where TId : struct
           => manager.GetFormat(id.ToString());

        public static IRichFieldGeneralFormatProvider GetGeneralFormatProvider(this IRichFieldFormatManager manager)
            => GetFormatProvider<IRichFieldGeneralFormatProvider>(manager, RichEditFieldFormatType.General);

        public static IRichFieldNumericFormatProvider GetNumericFormatProvider(this IRichFieldFormatManager manager) 
            => GetFormatProvider<IRichFieldNumericFormatProvider>(manager, RichEditFieldFormatType.Numeric);

        public static IRichFieldDateTimeFormatProvider GetDateTimeFormatProvider(this IRichFieldFormatManager manager) 
            => GetFormatProvider<IRichFieldDateTimeFormatProvider>(manager, RichEditFieldFormatType.DateTime);
    }
}

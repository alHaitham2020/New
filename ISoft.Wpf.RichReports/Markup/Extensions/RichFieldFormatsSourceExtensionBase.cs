using ISoft.RichEdit.Fields.Formatting;
using System;
using System.Windows.Markup;

namespace ISoft.Wpf.RichReports.Markup.Extensions
{
    public abstract class RichFieldFormatsSourceExtensionBase : MarkupExtension
    {
        protected abstract RichEditFieldFormatType FormatType { get; }

        public sealed override object ProvideValue(IServiceProvider serviceProvider) => GetFormats();

        private RichEditFieldFormat[] GetFormats() =>
            [RichEditFieldFormat.Empty, .. RichFieldFormatManager.Current.GetProvider(FormatType).GetAllFormats()];
    }
}

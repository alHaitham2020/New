using DevExpress.Mvvm.POCO;
using DevExpress.Mvvm.UI;
using ISoft.Mvvm.Extentions;
using ISoft.Mvvm.Services;
using ISoft.RichReports.Validation;
using ISoft.Utils.Helpers;
using ISoft.Windows.Helpers;
using ISoft.Wpf.RichReports.Models;
using ISoft.Wpf.RichReports.ViewModels;
using ISoft.Wpf.RichReports.Views;
using System;

namespace ISoft.Wpf.RichReports.Helpers
{
    /// <summary>
    /// Static helper for WPF report document operations
    /// </summary>
    public static class XpfRichReportHelper
    {
        private const string TemplatesEditorDialogTitle = " إختيار نمط الطباعة - {0}";

        private const string TemplateImportDialogTitle = "معالج إستيراد التصاميم";

        private static readonly Func<IXpfRichReport, RichReportDesignerDocumentViewModel>
            DesignerViewModelFactory = ViewModelSource.Factory<IXpfRichReport, RichReportDesignerDocumentViewModel>(
                p => new RichReportDesignerDocumentViewModel(p));

        private static readonly Func<IXpfRichReport, RichReportTemplatesEditorDialogViewModel>
            TemplatesEditorViewModelFactory = ViewModelSource.Factory<IXpfRichReport, RichReportTemplatesEditorDialogViewModel>(
                r => new RichReportTemplatesEditorDialogViewModel(r));

        public static void ShowTemplatesEditorDialog(IXpfRichReport report, string title)
        {
            var viewModel = TemplatesEditorViewModelFactory(report);
            var docTitle = string.Format(TemplatesEditorDialogTitle, title);
            ShowDocument<RichReportTemplatesEditorDialogView>(viewModel, docTitle);
        }

        public static void ShowReportImportTemplateWizardDocument(IRichReportTemplateImportOwner importOwner)
        {
            var windowOwner = WindowsUIHelper.GetLastWindow(true);
            DomainServiceContainerHelper
               .GetService<IDomainDocumentsManagerService>()
               .ShowWindowedDocument(
                   documentType: typeof(RichReportTemplateImportWizard).FullName,
                   documentTitle: TemplateImportDialogTitle,
                   documentShowMode: WindowShowMode.Dialog,
                   parameter: importOwner,
                   parentViewModel: windowOwner);
        }

        public static void ShowReportDesignerDocument(IXpfRichReport report)
        {
            var owner = WindowsUIHelper.GetLastWindow(true);
            var viewModel = DesignerViewModelFactory(report);
            ShowDocument<RichReportDesignerDocumentView>(viewModel, report.DesignerTemplate.GetDesignerTitle(), owner);
        }

        private static void ShowDocument<TView>(
            object viewModel,
            string title,
            object parentViewModel = null)
        {
            DomainServiceContainerHelper
                .GetService<IDomainDocumentsManagerService>()
                .ShowWindowedDocument(
                    documentType: typeof(TView).FullName,
                    documentTitle: title,
                    documentShowMode: WindowShowMode.Dialog,
                    viewModel: viewModel,
                    parameter: null,
                    parentViewModel: parentViewModel);
        }
    }
}

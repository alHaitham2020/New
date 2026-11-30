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

        private static readonly Func<XpfRichReportDesignerDocumentSession, RichReportDesignerDocumentViewModel>
            DocumentDesignerViewModelFactory = ViewModelSource.Factory<XpfRichReportDesignerDocumentSession, RichReportDesignerDocumentViewModel>(
                session => new RichReportDesignerDocumentViewModel(session));

        private static readonly Func<IXpfRichReport, RichReportTemplatesEditorDialogViewModel>
            TemplatesEditorViewModelFactory = ViewModelSource.Factory<IXpfRichReport, RichReportTemplatesEditorDialogViewModel>(
                r => new RichReportTemplatesEditorDialogViewModel(r));

        private static readonly Func<IXpfRichReportModel, RichReportTemplatesEditorDialogViewModel>
            DocumentTemplatesEditorViewModelFactory = ViewModelSource.Factory<IXpfRichReportModel, RichReportTemplatesEditorDialogViewModel>(
                model => new RichReportTemplatesEditorDialogViewModel(model));

        public static void ShowTemplatesEditorDialog(IXpfRichReport report, string title)
        {
            if (report == null) throw new ArgumentNullException(nameof(report));
            var viewModel = TemplatesEditorViewModelFactory(report);
            var docTitle = string.Format(TemplatesEditorDialogTitle, title);
            ShowDocument<RichReportTemplatesEditorDialogView>(viewModel, docTitle);
        }

        /// <summary>Shows the template list using the shared model, without a legacy report facade.</summary>
        public static void ShowTemplatesEditorDialog(IXpfRichReportModel model, string title)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            var viewModel = DocumentTemplatesEditorViewModelFactory(model);
            var docTitle = string.Format(TemplatesEditorDialogTitle, title);
            ShowDocument<RichReportTemplatesEditorDialogView>(viewModel, docTitle);
        }

        public static void ShowReportImportTemplateWizardDocument(IRichReportDocumentTemplateImportOwner importOwner)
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
            if (report == null) throw new ArgumentNullException(nameof(report));
            var owner = WindowsUIHelper.GetLastWindow(true);
            var viewModel = DesignerViewModelFactory(report);
            ShowDocument<RichReportDesignerDocumentView>(viewModel, report.DesignerTemplate.GetDesignerTitle(), owner);
        }

        /// <summary>Shows the designer using a document session rather than a legacy report facade.</summary>
        public static void ShowReportDesignerDocument(XpfRichReportDesignerDocumentSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (session.Document == null || session.Template == null)
                throw new InvalidOperationException("The document session must have an active template before showing the designer.");

            var owner = WindowsUIHelper.GetLastWindow(true);
            var viewModel = DocumentDesignerViewModelFactory(session);
            ShowDocument<RichReportDesignerDocumentView>(viewModel, session.Template.GetDesignerTitle(), owner);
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

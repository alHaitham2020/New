using DevExpress.Mvvm.POCO;
using ISoft.RichEdit.Services.Abstractions;
using ISoft.RichReports.Context;
using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Models.Reports;
using ISoft.RichReports.Packaging;
using ISoft.Utils.Helpers;
using ISoft.Wpf.RichReports.Services.Editor;

namespace ISoft.Wpf.RichReports.Models
{
    /// <summary>
    /// WPF service registrations shared by WPF reports.
    /// </summary>
    public sealed class XpfRichReportDocumentManager : RichReportDocumentManagerBase
    {
        public XpfRichReportDocumentManager(IRichReportDocument document)
            : base(document)
        {

        }


        protected override void RegisterPlatformSpecificServices()
        {
            base.RegisterPlatformSpecificServices();

            // editor services
            AddService(typeof(IRichEditWaitIndicationService), new XpfRichWaitIndicationService());
            AddService(typeof(IRichEditDocumentPrintingService), new XpfRichEditDocumentPrintingService());

            // report services
            //AddService(typeof(IRichReportDesignerService), new XpfRichReportDesignerService(Report));
        }
    }

    public class XpfRichReportDocument : RichReportDocumentBase
    {
        public XpfRichReportDocument(IXpfRichReportModel model) : base(model)
        {

        }

        protected internal override RichReportDocumentManagerBase CreateDocumentManager()
        {
           return new XpfRichReportDocumentManager(this);
        }
    }

    public interface IXpfRichReportModel : IRichReportModel
    {
        IXpfRichReportTemplateItemsSource DefaultTemplatesSource { get; }

        IXpfRichReportTemplateItemsSource StoreTemplatesSource { get; }
    }

    /// <summary>
    /// A rich report implementation for the desktop WPF platform.
    /// </summary>
    /// <remarks>
    /// This class extends <see cref="RichReportBase"/> with WPF-specific behavior:
    /// it manages a designer template, exposes default and stored template sources used by
    /// the WPF template editor, and registers WPF-only services such as wait indication
    /// and document printing.
    /// </remarks>
    public class XpfRichReportModel : RichReportModelBase<IRichReportContext>, IXpfRichReportModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="XpfRichReport"/> class.
        /// </summary>
        /// <param name="context">The report context supplying platform-specific data and services.</param>
        internal XpfRichReportModel(IRichReportContext context) : base(context)
        {

        }

        #endregion

        #region Fields



        #endregion

        #region Properties

        /// <summary>
        /// Gets the source of default (built-in) report templates available to the WPF UI.
        /// Created during runtime initialization when a default template info provider exists.
        /// </summary>
        public IXpfRichReportTemplateItemsSource DefaultTemplatesSource { get; private set; }

        /// <summary>
        /// Gets the source of user-stored (print) report templates available to the WPF UI.
        /// Created during runtime initialization when a template info provider service exists.
        /// </summary>
        public IXpfRichReportTemplateItemsSource StoreTemplatesSource { get; private set; }



        #endregion

        #region Actions
        /// <summary>
        /// Creates the template item sources used by the WPF template UI. The default source is
        /// built from the report context's default template info provider (if present); the store
        /// source is built from the template info provider service (if present) using the
        /// "print templates" source type.
        /// </summary>
        private void CreateTemplateSources()
        {
            var defaultTemplateInfoProvider = ReportContext.DefaultTemplateInfoProvider;

            if (defaultTemplateInfoProvider != null)
            {
                DefaultTemplatesSource = RichDefaultReportTemplateItemsSource.Create(
                defaultTemplateInfoProvider,
                ReportContext.ReportInfo);
            }

            var templateInfoProviderService = ReportContext.TemplateInfoProvider;
            if (templateInfoProviderService != null)
            {
                StoreTemplatesSource = RichReportTemplateItemsSource.Create(
                    templateInfoProviderService,
                    ReportContext.ReportInfo,
                    RichReportTemplateSourceType.PrintTemplates);
            }
        }

        #endregion

        #region Overrides

        /// <summary>
        /// Initializes runtime behavior for the WPF platform. In addition to the base service
        /// registration, this creates the default and stored template sources when the component
        /// is not running inside a designer.
        /// </summary>
        protected override void OnInitialized()
        {
            base.OnInitialized();

            // Template sources are only meaningful at runtime, not inside the IDE designer.
            if (!this.IsInDesignMode())
            {
                CreateTemplateSources();
            }
        }

        protected internal override RichReportDocumentBase CreateReportDocument()
        {
            return new XpfRichReportDocument(this);
        }

        #endregion
    }

    public class Tester
    {
        public static void Test()
        {
            FileTemplateStorageOptions options = new FileTemplateStorageOptions();
            options.Directory = @"D:\Temp";
            FileTemplateStorage storage = new FileTemplateStorage(options, RunTimeLogger.CurrentLogger);

        }
    }
}

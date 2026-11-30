using DevExpress.Mvvm.POCO;
using ISoft.RichReports.Context;
using ISoft.RichReports.Core.Enums;
using ISoft.RichReports.Core.Templates.Models;

namespace ISoft.Wpf.RichReports.Models
{
    /// <summary>
    /// A rich report implementation for the desktop WPF platform.
    /// </summary>
    /// <remarks>
    /// This class extends <see cref="RichReportBase"/> with WPF-specific behavior:
    /// it manages a designer template, exposes default and stored template sources used by
    /// the WPF template editor, and registers WPF-only services such as wait indication
    /// and document printing.
    /// </remarks>
    public class XpfRichReport : XpfRichReportBase<IRichReportContext>, IXpfRichReport
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="XpfRichReport"/> class.
        /// </summary>
        /// <param name="context">The report context supplying platform-specific data and services.</param>
        internal XpfRichReport(IRichReportContext context) : base(context)
        {

        }

        #endregion

        #region Fields

        /// <summary>
        /// The template currently loaded into the report designer. Set by <see cref="ShowDesignerCore"/>
        /// before the designer is opened.
        /// </summary>
        private IRichReportTemplate _designerTemplate;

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

        /// <summary>
        /// Gets the template that is currently being edited in the report designer.
        /// </summary>
        public IRichReportTemplate DesignerTemplate
        {
            get
            {
                return _designerTemplate;
            }
            private set
            {
                _designerTemplate = value;
            }
        }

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

        void IXpfRichReport.SetDesignerTemplate(IRichReportTemplate template)
        {
            DesignerTemplate = template;
        }

        #endregion
    }
}

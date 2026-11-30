using ISoft.RichReports.Core.Exceptions;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.Wpf.RichReports.Helpers;
using ISoft.Wpf.RichReports.Models;
using ISoft.Wpf.RichReports.Services.Reports.Abstractions;
using System;
using System.Threading.Tasks;

namespace ISoft.Wpf.RichReports.Services.Reports
{
    /// <summary>
    /// Document-first WPF designer workflow. Each opened designer gets its own session and
    /// document; the shared model remains owned by the caller.
    /// </summary>
    public sealed class XpfRichReportDocumentDesignerService : IRichReportDocumentDesignerService
    {
        private readonly IXpfRichReportModel _model;

        public XpfRichReportDocumentDesignerService(IXpfRichReportModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public Task NewTemplateAsync() => CreateAndOpenAsync(
            () => _model.TemplateStorage.CreateNewAsync(), "Failed to create a new template");

        public Task CloneTemplateAsync(Guid? templateKey) => CreateAndOpenAsync(
            () => _model.TemplateStorage.CreateFromAsync(templateKey), "Failed to create a clone template");

        public Task EditTemplateAsync(Guid? templateKey) => OpenStoredTemplateAsync(templateKey);

        public Task EditTemplateAsync(IRichReportTemplate template)
        {
            if (template == null) throw new ArgumentNullException(nameof(template));
            return OpenTemplateAsync(template, "Failed to load a template");
        }

        private async Task OpenStoredTemplateAsync(Guid? templateKey)
        {
            var session = CreateSession();
            try
            {
                await session.OpenAsync(templateKey).ConfigureAwait(true);
                XpfRichReportHelper.ShowReportDesignerDocument(session);
            }
            catch (RichOperationException)
            {
                session.Dispose();
                throw;
            }
            catch (Exception ex)
            {
                session.Dispose();
                throw new RichOperationException("Failed to load a template", ex);
            }
        }

        private Task CreateAndOpenAsync(Func<Task<IRichReportTemplate>> createTemplate, string errorMessage)
        {
            return CreateAndOpenCoreAsync(createTemplate, errorMessage);
        }

        private async Task CreateAndOpenCoreAsync(Func<Task<IRichReportTemplate>> createTemplate, string errorMessage)
        {
            XpfRichReportDesignerDocumentSession session = null;
            try
            {
                _model.Initialize();
                var template = await createTemplate().ConfigureAwait(true);
                if (template == null) throw new InvalidOperationException("The template operation returned no template.");
                session = CreateSession();
                await session.OpenAsync(template).ConfigureAwait(true);
                XpfRichReportHelper.ShowReportDesignerDocument(session);
                session = null; // ownership transferred to the designer ViewModel
            }
            catch (RichOperationException)
            {
                session?.Dispose();
                throw;
            }
            catch (Exception ex)
            {
                session?.Dispose();
                throw new RichOperationException(errorMessage, ex);
            }
        }

        private async Task OpenTemplateAsync(IRichReportTemplate template, string errorMessage)
        {
            XpfRichReportDesignerDocumentSession session = null;
            try
            {
                _model.Initialize();
                session = CreateSession();
                await session.OpenAsync(template).ConfigureAwait(true);
                XpfRichReportHelper.ShowReportDesignerDocument(session);
                session = null;
            }
            catch (RichOperationException)
            {
                session?.Dispose();
                throw;
            }
            catch (Exception ex)
            {
                session?.Dispose();
                throw new RichOperationException(errorMessage, ex);
            }
        }

        private XpfRichReportDesignerDocumentSession CreateSession()
        {
            _model.Initialize();
            return new XpfRichReportDesignerDocumentSession(_model);
        }
    }
}

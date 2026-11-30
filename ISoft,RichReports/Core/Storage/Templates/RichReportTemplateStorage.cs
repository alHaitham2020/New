using ISoft.Printing.Shared.Data;
using ISoft.RichReports.Core.Abstractions.Storage;
using ISoft.RichReports.Core.Templates.Helpers;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.Utils.Data;
using ISoft.Utils.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Core.Storage.Templates
{
    /// <summary>
    /// Default implementation of <see cref="IRichReportTemplateStorage"/> that delegates all
    /// persistence operations to an underlying <see cref="IRichReportTemplateDataService"/>.
    /// </summary>
    /// <remarks>
    /// Templates are scoped to the report identified by <see cref="_reportInfo"/>. Most operations
    /// are offered in both sync and async flavours; async variants are preferable whenever the
    /// caller is already asynchronous, since the underlying data service typically performs I/O.
    /// </remarks>
    public class RichReportTemplateStorage : IRichReportTemplateStorage
    {
        private readonly IReportInfo _reportInfo;
        private readonly IRichReportTemplateDataService _service;

        /// <summary>
        /// Initializes a new instance of <see cref="RichReportTemplateStorage"/>.
        /// </summary>
        /// <param name="reportInfo">Metadata of the report that owns the templates.</param>
        /// <param name="service">The data service used to persist and retrieve templates.</param>
        public RichReportTemplateStorage(
            IReportInfo reportInfo,
            IRichReportTemplateDataService service)
        {
            _reportInfo = reportInfo ?? throw new ArgumentNullException(nameof(reportInfo));
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        #region IRichReportTemplateStorage

        /// <inheritdoc />
        public string GetNewName()
            => _service.GetNewName(_reportInfo.Id, _reportInfo.Title);

        /// <inheritdoc />
        public Task<string> GetNewNameAsync()
            => _service.GetNewNameAsync(_reportInfo.Id, _reportInfo.Title);

        /// <inheritdoc />
        public IRichReportTemplate CreateNew()
            => CreateTemplate(GetNewName());

        /// <inheritdoc />
        public async Task<IRichReportTemplate> CreateNewAsync()
            => CreateTemplate(await GetNewNameAsync());

        /// <inheritdoc />
        public async Task<IRichReportTemplate> CreateNewAsync(byte[] content)
            => CreateTemplate(await GetNewNameAsync(), content);

        /// <inheritdoc />
        public async Task<IRichReportTemplate> CreateFromAsync(Guid? key)
        {
            // Clone an existing template, giving the copy a new id and a fresh unique name.
            var source = await LoadAsync(key);
            if (source == null) return null;

            var name = await GetNewNameAsync();
            return source.WithNewIdAndName(Guid.NewGuid(), name);
        }

        /// <inheritdoc />
        public async Task<IRichReportTemplate> LoadAsync(Guid? key, CancellationToken ct = default)
        {
            if (key.IsNullOrEmpty()) return null;

            var data = await _service.GetTemplateByKeyAsync(key);
            return data == null ? null : RichReportTemplate.CreateFromData(data);
        }

        /// <inheritdoc />
        public IRichReportTemplate Load(Guid? key)
        {
            if (key.IsNullOrEmpty()) return null;

            var data = _service.GetTemplateByKey(key);
            return data == null ? null : RichReportTemplate.CreateFromData(data);
        }

        /// <inheritdoc />
        public bool Exists(Guid? key)
            => !key.IsNullOrEmpty() && _service.GetTemplateByKey(key) != null;

        /// <inheritdoc />
        public Task<bool> ExistsAsync(Guid? key)
            => key.IsNullOrEmpty()
                ? Task.FromResult(false)
                : _service.ExistsAsync(key);

        /// <inheritdoc />
        public bool IsDuplicate(string name)
            => !string.IsNullOrWhiteSpace(name) && _service.IsDuplicate(_reportInfo.Id, name);

        /// <inheritdoc />
        public Task<bool> IsDuplicateAsync(string name)
            => string.IsNullOrWhiteSpace(name)
                ? Task.FromResult(false)
                : _service.IsDuplicateAsync(_reportInfo.Id, name);

        /// <inheritdoc />
        public async Task<DataValidationResult<RichReportTemplateStorageSaveResult>> SaveAsync(IRichReportTemplate template, CancellationToken ct = default)
        {
            if (template == null)
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("templateData can't be null or empty");

            if (template.Id.IsNullOrEmpty())
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("Template key can't be null or empty");

            if (template.Content == null)
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("PrintTemplateData can't be null or empty");

            // A template whose id is not yet persisted is treated as a new template and saved under its
            // current name. This keeps SaveAsync idempotent for both new and existing templates.
            if (!await ExistsAsync(template.Id))
                return await SaveAsAsync(template, template.Name, ct);

            var result = await _service.SaveTemplateAsync(template, ct);

            return result
                 ? DataValidationResult<RichReportTemplateStorageSaveResult>.AsSuccess(new RichReportTemplateStorageSaveResult(false, template))
                 : DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification($"Template {template.Id} not found");
        }

        /// <inheritdoc />
        public async Task<DataValidationResult<RichReportTemplateStorageSaveResult>> SaveAsAsync(IRichReportTemplate template, string newName, CancellationToken ct = default)
        {
             if (template == null)
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("templateData can't be null or empty");

            if (template.Id.IsNullOrEmpty())
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("Template key can't be null or empty");

            if (template.Content == null)
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("PrintTemplateData can't be null or empty");

            // Check for duplicate name
            if (await IsDuplicateAsync(template.Name))
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("A template with this name already exists");

            // Persist a copy of the template under the requested name.
            var data = template.CreateTemplateData();
            data.Name = newName;

            var result = await _service.SaveAsTemplateAsync(_reportInfo.Id, data, ct);
            if (result.IsNullOrEmpty())
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("A template saved with null id");

            // Reload the saved template so callers get the persisted instance (with its new id/name).
            var added = await LoadAsync(result.Value, ct);
            if (added == null)
            {
                return DataValidationResult<RichReportTemplateStorageSaveResult>.DisplayNotification("The saved template could not be reloaded.");
            }

            return DataValidationResult<RichReportTemplateStorageSaveResult>.AsSuccess(new RichReportTemplateStorageSaveResult(true, added));
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(Guid? templateKey)
            => await _service.DeleteTemplateAsync(templateKey);

        /// <inheritdoc />
        public async Task<IDataValidationResult> RenameAsync(Guid? templateKey, string templateName)
        {
            if (templateKey.IsNullOrEmpty())
                return DataValidationResult.DisplayNotification("template key can't be null or empty");

            if (string.IsNullOrWhiteSpace(templateName))
                return DataValidationResult.DisplayNotification("template name can't be null or empty");

            var isRenamed = await _service.RenameTemplateAsync(templateKey, templateName);

            return isRenamed
                 ? DataValidationResult.Empty
                 : DataValidationResult.DisplayNotification($"Template {templateKey} not found");
        }

        #endregion

        #region Helpers
        /// <summary>
        /// Creates a new <see cref="RichReportTemplate"/> with a freshly generated id.
        /// Content is only assigned when a value is supplied, preserving the default
        /// value of the underlying property otherwise.
        /// </summary>
        /// <param name="name">The template name.</param>
        /// <param name="content">Optional template content.</param>
        private static RichReportTemplate CreateTemplate(string name, byte[] content = null)
        {
            var template = new RichReportTemplate
            {
                Id = Guid.NewGuid(),
                Name = name,
                Version = RichReportTemplateVersion.Current,
            };

            if (content != null)
                template.Content = content;

            return template;
        }

        #endregion
    }
}

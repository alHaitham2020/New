using DevExpress.DataAccess.Native.Sql.MasterDetail;
using ISoft.RichEdit.Packaging;
using ISoft.RichEdit.RichProperties;
using ISoft.RichReports.Core.Templates.Models;
using ISoft.RichReports.Fields;
using ISoft.RichReports.Models;
using ISoft.RichReports.Models.Reports;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichReports.Packaging
{
    public class RunReport<T> where T : IRichReport
    {
        private readonly T _report;

        private RichReportCalculatedFieldCollection _calculatedFields;

        public RichReportCalculatedFieldCollection CalculatedFields => _calculatedFields;

        public RunReport(T report)
        {
            _report = report;
            _calculatedFields = new RichReportCalculatedFieldCollection();
        }

        public void LoadFromTemplate(RichReportRunTemplate template)
        {
            _calculatedFields.LoadFrom(template.CalculatedFields);
        }
    }

    /// <summary>Constants that define how template metadata is versioned and stored inside the document.</summary>
    public static class TemplateSchema
    {
        /// <summary>The schema version written by this version of the library.</summary>
        public const string CurrentVersion = "1";

        /// <summary>Name of the custom document property that holds the template metadata as one JSON blob.</summary>
        public const string MetadataKey = "rr:meta";

        /// <summary>Extension used for stored documents, including the leading dot.</summary>
        public const string DocumentExtension = ".rtf";
    }

    public class RichReportRunTemplate
    {
        public Guid? Id { get; set; }

        public string Name { get; set; }

        public string SchemaVersion { get; set; }

        public byte[] DocumentBytes { get; set; }

        public List<RichReportCalculatedFieldInfo> CalculatedFields { get; set; }

        public RichDocumentCustomProperties CustomProperties {  get; set; }

        public RichDocumentVariablesProperties VariableProperties { get; set; }
    }

    public class RichReportTemplateMetadata
    {
        public string Name { get; set; }

        public string SchemaVersion { get; set; }

        public List<RichReportCalculatedFieldInfo> CalculatedFields { get; set; }

        public RichDocumentCustomProperties CustomProperties { get; set; }

        public RichDocumentVariablesProperties VariableProperties { get; set; }
    }

    public static class RichTemplatePackage
    {
        // One shared instance per package format; register it as a singleton in DI.
        public static readonly ZipPackageSerializer Serializer = new(new ZipPackageOptions
        {
            MetadataEntryName = "template.json",
            DocumentEntryName = "document.docx",
            MetadataCompression = CompressionLevel.Optimal,
            DocumentCompression = CompressionLevel.NoCompression,
            CurrentSchemaVersion = RichReportTemplateVersion.Current.TryConvertToInt()
        });

        public static byte[] Write(RichReportRunTemplate template)
        {
            RichReportTemplateMetadata dto = new()
            {
                Name = template.Name,
                SchemaVersion = template.SchemaVersion,
                CalculatedFields = template.CalculatedFields.ToList(),
                CustomProperties = new RichDocumentCustomProperties(template.CustomProperties),
                VariableProperties = new RichDocumentVariablesProperties(template.VariableProperties)
                
            };

            return Serializer.Serialize(dto, template.DocumentBytes);
        }

        public static RichReportRunTemplate Read(Guid? id, byte[] packageBytes)
        {
            ZipPackage<RichReportTemplateMetadata> package = Serializer.Deserialize<RichReportTemplateMetadata>(packageBytes);

            return new RichReportRunTemplate()
            {
                Id = id,
                DocumentBytes = package.Document,
                Name = package.Metadata.Name,
                SchemaVersion = package.Metadata.SchemaVersion,
                CalculatedFields = package.Metadata.CalculatedFields.ToList(),
                CustomProperties= package.Metadata.CustomProperties,
                VariableProperties = package.Metadata.VariableProperties
            };
        }

        public static RichReportTemplateMetadata ReadMetadata(byte[] packageBytes)
        {
            return  Serializer.ReadMetadata<RichReportTemplateMetadata>(packageBytes);
        }
    }


    /// <summary>Lightweight description of a stored template, used for lists. Does not carry the document.</summary>
    /// <param name="Id">Template identity.</param>
    /// <param name="Name">Name shown to users.</param>
    /// <param name="ModifiedUtc">Time of the last save, in UTC.</param>
    /// <param name="SizeBytes">Size of the stored document in bytes.</param>
    /// <param name="SchemaVersion">Schema version the template was saved with.</param>
    public sealed record TemplateInfo(
        Guid? Id,
        string Name,
        DateTimeOffset ModifiedUtc,
        long SizeBytes,
        string SchemaVersion);

    /// <summary>
    /// Extension point: persists report templates (disk, database, cloud). Storage only reads and writes bytes;
    /// it never shows dialogs and never interprets the document.
    /// </summary>
    public interface ITemplateStorage
    {
        /// <summary>Lists all stored templates without loading their documents.</summary>
        /// <param name="cancellationToken">Token that cancels the operation.</param>
        /// <returns>The template descriptions, ordered by name.</returns>
        Task<IReadOnlyList<TemplateInfo>> ListAsync(CancellationToken cancellationToken = default);

        /// <summary>Loads a template.</summary>
        /// <param name="id">The template id.</param>
        /// <param name="cancellationToken">Token that cancels the operation.</param>
        /// <returns>The template, or a <see cref="ErrorCode.NotFound"/> failure.</returns>
        Task<RichReportRunTemplate> LoadAsync(Guid? id, CancellationToken cancellationToken = default);

        /// <summary>Creates or replaces a template.</summary>
        /// <param name="template">The template to store.</param>
        /// <param name="cancellationToken">Token that cancels the operation.</param>
        /// <returns>The description of the stored template, or a failure such as <see cref="ErrorCode.Conflict"/>.</returns>
        Task<TemplateInfo> SaveAsync(RichReportRunTemplate template, CancellationToken cancellationToken = default);

        /// <summary>Deletes a template.</summary>
        /// <param name="id">The template id.</param>
        /// <param name="cancellationToken">Token that cancels the operation.</param>
        /// <returns>Success, or a <see cref="ErrorCode.NotFound"/> failure.</returns>
        Task<bool> DeleteAsync(Guid? id, CancellationToken cancellationToken = default);

        /// <summary>Checks whether a template exists.</summary>
        /// <param name="id">The template id.</param>
        /// <param name="cancellationToken">Token that cancels the operation.</param>
        /// <returns><see langword="true"/> when the template exists.</returns>
        Task<bool> ExistsAsync(Guid? id, CancellationToken cancellationToken = default);
    }

    /// <summary>Options for <see cref="FileTemplateStorage"/>.</summary>
    public sealed class FileTemplateStorageOptions
    {
        /// <summary>Gets or sets the folder that holds the template files. It is created when missing.</summary>
        public string Directory { get; set; } = string.Empty;

        /// <summary>Gets or sets the file extension of a template package, with the dot. Default <c>.rrt</c>.</summary>
        public string Extension { get; set; } = ".rrt";

        /// <summary>Validates the options.</summary>
        /// <exception cref="InvalidOperationException">The options are not usable.</exception>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Directory))
            {
                throw new InvalidOperationException("FileTemplateStorageOptions.Directory is required.");
            }

            if (string.IsNullOrWhiteSpace(Extension) || !Extension.StartsWith(".", StringComparison.Ordinal))
            {
                throw new InvalidOperationException("FileTemplateStorageOptions.Extension must start with a dot.");
            }
        }
    }

    /// <summary>
    /// Stores each template as one package file named <c>{id}.rrt</c> in a folder. Saves are atomic: the package is written
    /// to a temporary file and then moved over the target, so a crash never leaves a half-written template.
    /// </summary>
    public sealed class FileTemplateStorage : ITemplateStorage
    {
        private static readonly Regex ValidId = new("^[A-Za-z0-9_-]{1,64}$", RegexOptions.Compiled);

        private readonly FileTemplateStorageOptions _options;
        private readonly IRunTimeLogger _logger;
        private readonly SemaphoreSlim _writeLock = new(1, 1);

        /// <summary>Initializes a new instance of the <see cref="FileTemplateStorage"/> class.</summary>
        /// <param name="options">Where to store templates.</param>
        /// <param name="logger">Logger.</param>
        public FileTemplateStorage(FileTemplateStorageOptions options, IRunTimeLogger logger)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _options.Validate();
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<TemplateInfo>> ListAsync(CancellationToken cancellationToken = default)
        {
            var result = new List<TemplateInfo>();

            if (!Directory.Exists(_options.Directory))
            {
                return result;
            }

            foreach (string path in Directory.EnumerateFiles(_options.Directory, "*" + _options.Extension))
            {
                cancellationToken.ThrowIfCancellationRequested();

                string id = Path.GetFileNameWithoutExtension(path);

                if (!ValidId.IsMatch(id))
                {
                    continue;
                }

                try
                {
                    byte[] bytes = await Task.Run(()=> File.ReadAllBytes(path));
                    var metadata = RichTemplatePackage.ReadMetadata(bytes);

                    if (metadata is null)
                    {
                        _logger.LogError("Skipping the unreadable template file {Path}.");
                        continue;
                    }

                    result.Add(new TemplateInfo(
                        Guid.Parse(id),
                        metadata.Name,
                        new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero),
                        bytes.LongLength,
                        metadata.SchemaVersion));
                }
                catch (IOException ex)
                {
                    _logger.LogException(ex,"Skipping the template file {Path} because it could not be read.");
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogException(ex, "Skipping the template file {Path} because access was denied.");
                }
            }

            return result.OrderBy(info => info.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        /// <inheritdoc />
        public async Task<RichReportRunTemplate> LoadAsync(Guid? id, CancellationToken cancellationToken = default)
        {
            string? path = PathFor(id);

            if (path is null || !File.Exists(path))
            {
                return null;
            }

            try
            {
                byte[] bytes = await Task.Run(()=> File.ReadAllBytes(path)).ConfigureAwait(false);
                return RichTemplatePackage.Read(id, bytes);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogException(ex, "Loading the template file {Path} failed.");
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateInfo> SaveAsync(RichReportRunTemplate template, CancellationToken cancellationToken = default)
        {
            if (template is null)
            {
                throw new ArgumentNullException(nameof(template));
            }

            string? path = PathFor(template.Id);

            if (path is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(template.Name))
            {
                return null;
            }

            byte[] bytes = RichTemplatePackage.Write(template);

            await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                IReadOnlyList<TemplateInfo> existing = await ListAsync(cancellationToken).ConfigureAwait(false);

                bool nameTaken = existing.Any(info =>
                    info.Id != template.Id
                    && string.Equals(info.Name, template.Name, StringComparison.CurrentCultureIgnoreCase));

                if (nameTaken)
                {
                    throw new Exception("A template named '" + template.Name + "' already exists.");
                }

                Directory.CreateDirectory(_options.Directory);

                string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

                try
                {
                    await Task.Run(()=> File.WriteAllBytes(temporary, bytes)).ConfigureAwait(false);
                    File.Move(temporary, path);
                }
                finally
                {
                    if (File.Exists(temporary))
                    {
                        File.Delete(temporary);
                    }
                }

                return new TemplateInfo(
                    template.Id,
                    template.Name,
                    new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero),
                    bytes.LongLength,
                    template.SchemaVersion);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogException(ex, "Saving the template file {Path} failed.");
                return null;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(Guid? id, CancellationToken cancellationToken = default)
        {
            string? path = PathFor(id);

            if (path is null || !File.Exists(path))
            {
                return false;
            }

            await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogException(ex, "Deleting the template file {Path} failed.");
                return false;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <inheritdoc />
        public Task<bool> ExistsAsync(Guid? id, CancellationToken cancellationToken = default)
        {
            string? path = PathFor(id);
            return Task.FromResult(path is not null && File.Exists(path));
        }

        private string? PathFor(Guid? id) =>
            id.IsNullOrEmpty() || !ValidId.IsMatch(id.Value.ConvertValueToString())
                ? null
                : Path.Combine(_options.Directory, id.Value + _options.Extension);
    }


   
}
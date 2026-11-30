using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ISoft.RichEdit.Packaging
{
    /// <summary>Instance-based serializer for zip packages that contain a JSON metadata entry and a document entry.</summary>
    public interface IZipPackageSerializer
    {
        ZipPackageOptions Options { get; }

        byte[] Serialize<TMetadata>(TMetadata metadata, byte[] document) where TMetadata : class;
        byte[] Serialize<TMetadata>(TMetadata metadata, Stream document) where TMetadata : class;
        Task<byte[]> SerializeAsync<TMetadata>(TMetadata metadata, Stream document, CancellationToken cancellationToken = default) where TMetadata : class;

        ZipPackage<TMetadata> Deserialize<TMetadata>(byte[] packageBytes) where TMetadata : class;
        ZipPackage<TMetadata> Deserialize<TMetadata>(Stream packageStream) where TMetadata : class;
        Task<ZipPackage<TMetadata>> DeserializeAsync<TMetadata>(Stream packageStream, CancellationToken cancellationToken = default) where TMetadata : class;

        TMetadata ReadMetadata<TMetadata>(byte[] packageBytes) where TMetadata : class;
        TMetadata ReadMetadata<TMetadata>(Stream packageStream) where TMetadata : class;
        Task<TMetadata> ReadMetadataAsync<TMetadata>(Stream packageStream, CancellationToken cancellationToken = default) where TMetadata : class;

        bool TryDeserialize<TMetadata>(byte[] packageBytes, out ZipPackage<TMetadata> package, out ZipPackageException error) where TMetadata : class;
        bool TryReadMetadata<TMetadata>(byte[] packageBytes, out TMetadata metadata, out ZipPackageException error) where TMetadata : class;
    }
}

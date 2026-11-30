namespace ISoft.RichEdit.Packaging
{
    /// <summary>
    /// Implemented by metadata types that carry a schema version, so <see cref="ZipPackageSerializer"/>
    /// can reject packages created by a newer application version.
    /// </summary>
    public interface IVersionedPackageMetadata
    {
        int SchemaVersion { get; }
    }
}

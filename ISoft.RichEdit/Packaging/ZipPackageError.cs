namespace ISoft.RichEdit.Packaging
{
    /// <summary>Reason a zip package could not be read or written.</summary>
    public enum ZipPackageError
    {
        /// <summary>The archive is corrupt or an entry is missing.</summary>
        Damaged,

        /// <summary>An expected entry is missing from the archive.</summary>
        MissingEntry,

        /// <summary>The metadata carries a schema version this build cannot read.</summary>
        UnsupportedSchemaVersion
    }
}

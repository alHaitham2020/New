using System;

namespace ISoft.RichEdit.Packaging
{
    /// <summary>Thrown by <see cref="ZipPackageSerializer"/> when a package cannot be processed.</summary>
    public sealed class ZipPackageException : Exception
    {
        public ZipPackageError Error { get; }

        public ZipPackageException(ZipPackageError error, string message, Exception? inner = null)
            : base(message, inner) => Error = error;
    }
}

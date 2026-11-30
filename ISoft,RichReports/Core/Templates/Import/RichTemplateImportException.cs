using ISoft.RichReports.Core.Exceptions;
using System;

namespace ISoft.RichReports.Core.Templates.Import
{
    public sealed class RichTemplateImportException : RichOperationException
    {
        public RichTemplateImportException(string message, TemplateImportFailureReason reason)
            : base(message)
            => Reason = reason;

        public RichTemplateImportException(string message, TemplateImportFailureReason reason, Exception inner)
            : base(message, inner)
            => Reason = reason;

        public TemplateImportFailureReason Reason { get; }
    }
}

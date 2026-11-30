using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISoft.RichEdit.RichProperties
{
    /// <summary>
    /// Defines the string keys (property names) used when registering
    /// rich document properties. Centralised here to avoid magic strings
    /// and to make renaming/refactoring safe and easy.
    /// </summary>
    public static class RichDocumentPropertyNames
    {
        // Core / general
        public const string Revision = "Revision";
        public const string Category = "Category";
        public const string ContentStatus = "ContentStatus";
        public const string ContentType = "ContentType";

        // Descriptive
        public const string Author = "Author";
        public const string Comments = "Comments";         // maps to Description
        public const string Identifier = "Identifier";
        public const string Keywords = "Keywords";
        public const string Language = "Language";
        public const string LastSavedBy = "LastSavedBy";      // maps to LastModifiedBy
        public const string Subject = "Subject";
        public const string Title = "Title";
        public const string Version = "Version";

        // Application
        public const string NameOfApplication = "NameofApplication"; // maps to Application
        public const string AppVersion = "AppVersion";
        public const string Company = "Company";
        public const string Manager = "Manager";
        public const string Template = "Template";

        // Dates
        public const string LastPrinted = "LastPrinted";
        public const string LastSavedTime = "LastSavedTime";     // maps to Modified
        public const string CreateTime = "CreateTime";        // maps to Created
    }
}

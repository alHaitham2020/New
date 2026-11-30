using ISoft.RichEdit.Fields.Formatting;
using System;

namespace ISoft.RichEdit.RichProperties
{
    public interface IRichDocumentProperty : IRichProperty
    {
        RichDocumentPropertyId Id { get; }
    }

    // hold the definition for the property
    public class RichDocumentProperty : RichPropertyBase, IRichDocumentProperty
    {
        private readonly RichDocumentPropertyId _id;

        public RichDocumentPropertyId Id => _id;

        public RichDocumentProperty(
            RichDocumentPropertyId id,
            string name,
            string displayName,
            object defaultValue,
            Type propertyType,
            RichEditFieldFormat? format = null,
            bool? visible = null) 
            : base(name, displayName, defaultValue, propertyType, format, visible)
        {
            _id = id;
        }
    }
}

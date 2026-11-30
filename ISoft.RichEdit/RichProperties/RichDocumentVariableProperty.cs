using ISoft.RichEdit.Fields.Formatting;
using System;

namespace ISoft.RichEdit.RichProperties
{
    public interface IRichDocumentVariableProperty : IRichPropertyWithValue
    {

    }

    public class RichDocumentVariableProperty : RichPropertyWithValueBase, IRichDocumentVariableProperty
    {
        public RichDocumentVariableProperty() { }

        public RichDocumentVariableProperty(
             string name,
             string displayName,
             object value,
             Type propertyType,
             object defaultValue = null,
             RichEditFieldFormat? format = null,
             bool? visible = null)
             : base(name, displayName, propertyType, value, defaultValue, format, visible)
        {

        }
    }
}

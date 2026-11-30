using System.Collections.Generic;

namespace ISoft.RichEdit.RichProperties
{
    public class RichDocumentVariablesProperties : RichValuePropertiesBase<IRichDocumentVariableProperty>, IRichDocumentVariablesProperties
    {
        public RichDocumentVariablesProperties()
        {

        }

        public RichDocumentVariablesProperties(IEnumerable<IRichDocumentVariableProperty> collection) : base(collection)
        {

        }
    }
}
using ISoft.Utils.Data.Collection;
using ISoft.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ISoft.RichReports.Designer.Fields
{
    public class RichDisplayFieldCollection : ObservableUniqueDataCollectionBase<string, IRichDisplayField>, IRichDisplayFieldsCollection
    {
        private static readonly Func<IRichDisplayField, string> _selector = (x) => x.Path;

        public RichDisplayFieldCollection() : base(_selector)
        {
            
        }

        public RichDisplayFieldCollection(IEnumerable<IRichDisplayField> collection) : base(collection, _selector)
        {
            
        }

        protected override bool IsValidKey(string path) => !string.IsNullOrWhiteSpace(path);

        protected override IRichDisplayField CloneItem(IRichDisplayField item) => item.CreateClone();

        IEnumerable<string> IRichDisplayFieldsReadOnlyCollection.FieldPaths => Keys;

        IRichDisplayField IRichDisplayFieldsReadOnlyCollection.FindByFieldProperty(string fieldProperty)
        {
            return Values.SingleOrDefault(x => fieldProperty.EqualsTo(x.FieldProperty));
        }

        bool IRichDisplayFieldsReadOnlyCollection.ContainsField(string path) => ContainsKey(path);

        IRichDisplayField IRichDisplayFieldsReadOnlyCollection.GetFieldByPath(string path) => GetItem(path);

        bool IRichDisplayFieldsReadOnlyCollection.TryGetField(string key, out IRichDisplayField item) => TryGetItem(key, out item);

        void IRichDisplayFieldsCollection.LoadFrom(IEnumerable<IRichDisplayField> source) => LoadFrom(source);
    }
}

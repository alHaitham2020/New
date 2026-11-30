using System.Collections.Generic;

namespace ISoft.RichReports.Designer.Fields
{
    public interface IRichDisplayFieldsReadOnlyCollection : IReadOnlyCollection<IRichDisplayField>
    {
        IRichDisplayField this[string path] { get; }

        IEnumerable<string> FieldPaths { get; }

        bool ContainsField(string path);

        IRichDisplayField FindByFieldProperty(string fieldProperty);

        IRichDisplayField GetFieldByPath(string path);

        bool TryGetField(string path, out IRichDisplayField item);
    }

}

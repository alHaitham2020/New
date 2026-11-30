using System.Collections.Generic;

namespace ISoft.RichReports.Data.Fields
{
    public interface IRichDataFieldGroupCollection : IReadOnlyCollection<IRichDataFieldGroup>
    {
        IEnumerable<string> GroupPaths { get; }

        bool HasDataGroups { get; }

        bool ContainsGroup(string path);

        bool ContainsField(string fieldPath);

        bool TryGetGroup(string path, out IRichDataFieldGroup item);

        IRichDataField FindFieldByPath(string path);

        IRichDataFieldGroup FindGroup(string path);

        IRichDataFieldGroup FindGroupContainingField(string fieldPath);
    }
}

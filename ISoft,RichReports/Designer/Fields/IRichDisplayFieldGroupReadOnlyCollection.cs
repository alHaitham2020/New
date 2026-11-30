using ISoft.RichEdit.Fields.Codes;
using ISoft.RichReports.Fields;
using System.Collections.Generic;

namespace ISoft.RichReports.Designer.Fields
{
    public interface IRichDisplayFieldGroupReadOnlyCollection : IReadOnlyCollection<IRichDisplayFieldGroup>
    {
        IEnumerable<string> GroupPaths { get; }

        bool ContainsGroup(string path);

        bool TryGetGroup(string path, out IRichDisplayFieldGroup item);

        IRichDisplayField FindFieldByPath(string path);

        IRichDisplayField FindNoneDataFieldByKey(string fieldKey);

        IRichDisplayFieldGroup FindGroup(string path);

        IRichDisplayField FindDataFieldByPath(string fieldPath);

        IRichDisplayField FindField(IRichFieldCode code);

        IRichDisplayFieldGroup FindGroupContainingField(string fieldKey);

        IRichDisplayFieldGroup FindGroupByCategory(RichFieldGroupCategory category);

        IRichDisplayFieldGroupReadOnlyCollection GetGroupsIn(params RichFieldGroupCategory[] categories);

        IRichDisplayFieldGroupReadOnlyCollection GetGroupsNotIn(params RichFieldGroupCategory[] categories);

        IReadOnlyCollection<IRichDisplayField> GetAllFields();

        IEnumerable<IRichDisplayField> GetAllDataFields();

        IRichDisplayFieldGroupReadOnlyCollection GetNoneDataFieldGroups();

        IRichDisplayFieldGroupReadOnlyCollection GetDataFieldGroups();

        IReadOnlyCollection<IRichDisplayField> GetNoneDataFields();

        IEnumerable<IRichDisplayField> GetAllCalculatedFields();
    }
}

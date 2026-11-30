using ISoft.RichEdit.Fields.Formatting;
using ISoft.Utils.Caching;
using System.Text;

namespace ISoft.RichEdit.Fields.Switches
{
    public interface IRichFieldSwitchReadOnlyCollection : IUniqueReadOnlyItemsCache<string, IRichFieldSwitch>
    {
        string GetSwitchValue(string switchKey);

        T GetSwitchValue<T>(string switchKey, T defaultValue = default);

        bool TryGetFormat(out RichEditFieldFormat? resultFormat);

        string GetBuildString();

        void BuildTo(StringBuilder sb);
    }
}

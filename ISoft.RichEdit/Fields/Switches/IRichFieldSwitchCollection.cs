using ISoft.Utils.Caching;

namespace ISoft.RichEdit.Fields.Switches
{
    public interface IRichFieldSwitchCollection : IRichFieldSwitchReadOnlyCollection, IUniqueItemsCache<string, IRichFieldSwitch>
    {
        void AddOrUpdateSwitch(string switchKey, string switchValue);

        bool TryUpdateSwitch(string switchKey, string switchValue);

        void RemoveTypeSwitches(RichSwitchType switchType);
    }
}

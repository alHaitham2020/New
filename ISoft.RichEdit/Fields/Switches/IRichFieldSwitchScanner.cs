using System.Collections.Generic;

namespace ISoft.RichEdit.Fields.Switches
{
    public interface IRichFieldSwitchScanner
    {
        List<string> ExtractSwitchKeys(string rawCodeText, bool includeBackslash = true);

        IRichFieldSwitch FindSpecificSwitch(string rawCodeText, string targetSwitchCode);

        RichFieldSwitchInfo GetSwitchInfo(string rawCodeText, string switchCode);

        bool IsValidSwitchCode(string switchCode);

        string RemoveSpecificSwitch(string rawCodeText, string switchCode);

        string RemoveSwitches(string rawCodeText);

        void ScanSwitches(IRichFieldSwitchCollection switches, string rawCodeText);

        IRichFieldSwitchReadOnlyCollection ScanSwitches(string rawCodeText);

        bool TryScanSwitches(IRichFieldSwitchCollection switches, string rawText, out int switchStartIndex);
    }
}

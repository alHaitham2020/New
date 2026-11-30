namespace ISoft.RichReports.Upgrade
{
    public enum RichTemplateUpgradeStatus
    {
        /// <summary>Template was upgraded to the current version.</summary>
        Upgraded = 0,

        /// <summary>Template was already current; content returned untouched.</summary>
        NoChanges = 1
    }
}

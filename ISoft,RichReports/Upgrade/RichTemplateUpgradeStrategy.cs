namespace ISoft.RichReports.Upgrade
{
    /// <summary>Defines what the upgrade pipeline should do with a given template.</summary>
    public enum RichTemplateUpgradeStrategy
    {
        /// <summary>Template is already at the application version; no work needed.</summary>
        NoUpgradeNeeded,

        /// <summary>Template version is older than the app; run the upgrade.</summary>
        UpgradeRequired,

        /// <summary>Template has no version (pre-versioning legacy); upgrade defensively.</summary>
        UpgradeLegacy,

        /// <summary>Template was created by a newer app; refusing to downgrade content.</summary>
        Rejected
    }
}

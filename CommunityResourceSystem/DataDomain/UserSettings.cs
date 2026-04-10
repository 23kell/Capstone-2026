// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Domain object representing a UserSettings row (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

namespace DataDomain
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Represents one row in the UserSettings table. Stores per-user
    ///          application preferences. MVP fields: MessagesOptIn, Theme, FontSize.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserSettings
    {
        public int SettingsID { get; set; }
        public string UserID { get; set; }
        public bool MessagesOptIn { get; set; } = true;
        public string Theme { get; set; } = "light";   // "light" | "dark"
        public string FontSize { get; set; } = "medium";  // "small" | "medium" | "large"
        public DateTime LastUpdated { get; set; }
    }
}
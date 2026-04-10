// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Business logic interface for UserSettings (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Defines business logic operations for user application settings.
    ///          Implements upsert semantics: GetOrCreate returns defaults on first
    ///          access; SaveSettings inserts or updates as appropriate.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IUserSettingsManager
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Retrieves settings for the given user, or returns a default
        ///          UserSettings object populated with defaults if none exist yet.
        ///          Never returns null.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        UserSettings GetOrCreateUserSettings(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Persists user settings — inserts if new, updates if existing.
        ///          Returns true on success. Validates Theme and FontSize values
        ///          before saving.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool SaveUserSettings(UserSettings settings);
    }
}
// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        In-memory fake for IUserSettingsAccessor used by unit tests.
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: In-memory test double for IUserSettingsAccessor. Uses a
    ///          Dictionary keyed by UserID to simulate the UserSettings table.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserSettingsAccessorFake : IUserSettingsAccessor
    {
        private readonly Dictionary<string, UserSettings> _store = new()
        {
            ["test-user-001"] = new UserSettings
            {
                SettingsID = 1,
                UserID = "test-user-001",
                MessagesOptIn = true,
                Theme = "light",
                FontSize = "medium",
                LastUpdated = new DateTime(2026, 1, 1)
            }
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the UserSettings for the given UserID, or null.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettings SelectUserSettingsByUserID(string userID)
        {
            _store.TryGetValue(userID, out var settings);
            return settings;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Inserts a new settings row. Returns 1 on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertUserSettings(UserSettings settings)
        {
            if (_store.ContainsKey(settings.UserID))
                return 0;

            settings.SettingsID = _store.Count + 1;
            settings.LastUpdated = DateTime.Now;
            _store[settings.UserID] = settings;
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Updates an existing settings row. Returns 1 on success, 0 if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int UpdateUserSettings(UserSettings settings)
        {
            if (!_store.ContainsKey(settings.UserID))
                return 0;

            settings.LastUpdated = DateTime.Now;
            _store[settings.UserID] = settings;
            return 1;
        }
    }
}
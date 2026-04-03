// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Business logic implementation for UserSettings (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataAccessFakes;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Implements IUserSettingsManager. Uses upsert semantics so callers
    ///          never need to distinguish between first-time saves and updates.
    ///          Valid Theme values: "light", "dark".
    ///          Valid FontSize values: "small", "medium", "large".
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserSettingsManager : IUserSettingsManager
    {
        private static readonly HashSet<string> _validThemes = new() { "light", "dark" };
        private static readonly HashSet<string> _validFontSizes = new() { "small", "medium", "large" };

        private readonly IUserSettingsAccessor _userSettingsAccessor;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Default constructor — uses real ADO.NET accessor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettingsManager()
        {
            _userSettingsAccessor = new UserSettingsAccessor();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Test constructor — accepts a fake or mock accessor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettingsManager(IUserSettingsAccessor userSettingsAccessor)
        {
            _userSettingsAccessor = userSettingsAccessor;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the user's settings, or a default UserSettings object
        ///          if no record exists yet. Never returns null.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettings GetOrCreateUserSettings(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException("UserID is required.", nameof(userID));

            try
            {
                var existing = _userSettingsAccessor.SelectUserSettingsByUserID(userID);
                return existing ?? new UserSettings
                {
                    UserID = userID,
                    MessagesOptIn = true,
                    Theme = "light",
                    FontSize = "medium"
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Validates and persists user settings. Inserts if no existing
        ///          record, updates otherwise. Returns true on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool SaveUserSettings(UserSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            if (string.IsNullOrWhiteSpace(settings.UserID))
            {
                throw new ArgumentException("UserID is required.", nameof(settings));
            }
            if (!_validThemes.Contains(settings.Theme))
            {
                throw new ArgumentException($"Theme must be one of: {string.Join(", ", _validThemes)}.");
            }
            if (!_validFontSizes.Contains(settings.FontSize))
            {
                throw new ArgumentException($"FontSize must be one of: {string.Join(", ", _validFontSizes)}.");
            }

            try
            {
                var existing = _userSettingsAccessor.SelectUserSettingsByUserID(settings.UserID);
                int rows;

                if (existing == null)
                    rows = _userSettingsAccessor.InsertUserSettings(settings);
                else
                    rows = _userSettingsAccessor.UpdateUserSettings(settings);

                return rows == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
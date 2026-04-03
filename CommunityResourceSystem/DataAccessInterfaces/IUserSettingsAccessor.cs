// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Data access interface for UserSettings (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Defines data access operations for UserSettings records.
    ///          Accessor implementations use ADO.NET against SQL Server.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IUserSettingsAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Retrieves the UserSettings row for the given UserID, or
        ///          null if the user has not yet saved settings.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        UserSettings SelectUserSettingsByUserID(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Inserts a new UserSettings row. Returns 1 on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int InsertUserSettings(UserSettings settings);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Updates an existing UserSettings row by UserID.
        ///          Returns the number of rows affected (1 on success).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int UpdateUserSettings(UserSettings settings);
    }
}
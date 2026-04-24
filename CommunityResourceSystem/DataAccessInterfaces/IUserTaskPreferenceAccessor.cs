using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Interface for user task preference data access operations.
    ///          Supports the Set Preferred Types of Tasks feature (CRS-VT-86).
    ///          A preference links a UserID to a TaskType they want to follow;
    ///          the replace pattern (delete all then re-insert) is used on Save.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IUserTaskPreferenceAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Inserts a single user-task-type preference row.
        ///          Returns true when exactly one row was inserted.
        /// </summary>
        bool InsertUserTaskPreference(string userID, string taskType);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Deletes a single user-task-type preference row.
        ///          Returns true when exactly one row was removed.
        /// </summary>
        bool DeleteUserTaskPreference(string userID, string taskType);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Deletes every preference row belonging to the given user.
        ///          Returns the number of rows removed (0 is valid when no prefs existed).
        /// </summary>
        int DeleteAllUserTaskPreferences(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all preference rows for the given user, ordered by TaskType.
        ///          Columns: 0=UserID (string), 1=TaskType (string), 2=CreatedAt (datetime).
        /// </summary>
        List<UserTaskPreference> SelectUserTaskPreferences(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks whose TaskType matches one of the user's preferences.
        ///          Uses the same 15-column contract as all other task queries (ordinals 0-14).
        /// </summary>
        List<VolunteerOpportunity> SelectTasksByUserPreferences(string userID);
    }
}

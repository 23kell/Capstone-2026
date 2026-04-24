using System.Collections.Generic;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Interface for user task preference business logic operations.
    ///          Supports the Set Preferred Types of Tasks feature (CRS-VT-86).
    ///          SavePreferences uses a replace strategy: wipes the user's existing
    ///          preferences then inserts the new selection in one call.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IUserTaskPreferenceManager
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Get the volunteer preferred tasks.
        /// </summary>
        List<UserTaskPreference> GetPreferences(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Save the volunteer preferred tasks.
        /// </summary>
        bool SavePreferences(string userID, List<string> taskTypes);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Get the volunteer preferred tasks.
        /// </summary>
        List<VolunteerOpportunity> GetTasksByPreferences(string userID);
    }
}

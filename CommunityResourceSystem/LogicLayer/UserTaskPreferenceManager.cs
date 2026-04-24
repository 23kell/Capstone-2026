using System;
using System.Collections.Generic;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Business logic manager for user task preference operations.
    ///          Supports the Set Preferred Types of Tasks feature (CRS-VT-86).
    ///          SavePreferences uses a replace strategy: all existing preferences
    ///          are deleted first, then the new selection is inserted one row at a time.
    ///          Follows the two-constructor pattern used across this project.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserTaskPreferenceManager : IUserTaskPreferenceManager
    {
        private readonly IUserTaskPreferenceAccessor _preferenceAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Default constructor — creates a concrete UserTaskPreferenceAccessor.
        /// </summary>
        public UserTaskPreferenceManager()
        {
            _preferenceAccessor = new UserTaskPreferenceAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injected constructor used in unit testing with a fake accessor.
        /// </summary>
        public UserTaskPreferenceManager(IUserTaskPreferenceAccessor preferenceAccessor)
        {
            _preferenceAccessor = preferenceAccessor
                ?? throw new ArgumentNullException(nameof(preferenceAccessor));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all task type preferences saved by the given user.
        /// </summary>
        public List<UserTaskPreference> GetPreferences(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException("User ID is required.", nameof(userID));

            try
            {
                return _preferenceAccessor.SelectUserTaskPreferences(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving task preferences.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Replaces the user's entire preference list with the supplied task types.
        ///          Deletes all existing rows first, then inserts one row per selected type.
        ///          Returns true when at least one preference was saved, or when the user
        ///          intentionally cleared all preferences (empty list is valid).
        /// </summary>
        public bool SavePreferences(string userID, List<string> taskTypes)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException("User ID is required.", nameof(userID));

            if (taskTypes == null)
                throw new ArgumentNullException(nameof(taskTypes));

            try
            {
                // Replace strategy: wipe existing preferences before re-inserting.
                _preferenceAccessor.DeleteAllUserTaskPreferences(userID);

                foreach (string taskType in taskTypes)
                {
                    if (!string.IsNullOrWhiteSpace(taskType))
                        _preferenceAccessor.InsertUserTaskPreference(userID, taskType);
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem saving task preferences.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks whose type matches at least one of the user's preferences.
        ///          Returns an empty list when the user has no saved preferences.
        /// </summary>
        public List<VolunteerOpportunity> GetTasksByPreferences(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException("User ID is required.", nameof(userID));

            try
            {
                return _preferenceAccessor.SelectTasksByUserPreferences(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by preferences.", ex);
            }
        }
    }
}

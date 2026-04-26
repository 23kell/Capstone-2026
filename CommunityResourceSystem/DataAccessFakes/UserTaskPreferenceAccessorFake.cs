using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: In-memory fake for IUserTaskPreferenceAccessor used in unit testing.
    ///          Supports the Set Preferred Types of Tasks feature (CRS-VT-86).
    ///          Seeds one preference for user "volunteer1" so retrieval tests have data.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserTaskPreferenceAccessorFake : IUserTaskPreferenceAccessor
    {
        private readonly List<UserTaskPreference> _preferences;
        private readonly List<VolunteerOpportunity> _tasks;

        public UserTaskPreferenceAccessorFake()
        {
            _preferences = new List<UserTaskPreference>
            {
                new UserTaskPreference
                {
                    UserID    = "volunteer1",
                    TaskType  = "Food Distribution",
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            };

            // Mirror of TaskAccessorFake seed data for preference-based task lookup.
            _tasks = new List<VolunteerOpportunity>
            {
                new VolunteerOpportunity
                {
                    TaskID               = 100000,
                    GroupID              = 100000,
                    TaskDescription      = "Help organize and distribute food boxes.",
                    Address              = "123 Main St, Cedar Rapids, IA",
                    Phone                = "3195550101",
                    Email                = "food@test.org",
                    PostedDate           = DateTime.Now.AddDays(-2),
                    TaskDate             = DateTime.Now.AddDays(5),
                    TaskStatus           = "Active",
                    TaskType             = "Food Distribution",
                    Difficulty           = "Light",
                    PhysicalRequirements = "Ability to lift up to 20 lbs."
                },
                new VolunteerOpportunity
                {
                    TaskID               = 100001,
                    GroupID              = 100001,
                    TaskDescription      = "Support front desk and greeting.",
                    Address              = "789 Court Ave, Cedar Rapids, IA",
                    Phone                = "3195550202",
                    Email                = "legal@test.org",
                    PostedDate           = DateTime.Now.AddDays(-1),
                    TaskDate             = DateTime.Now.AddDays(10),
                    TaskStatus           = "Active",
                    TaskType             = "Administrative",
                    Difficulty           = "Moderate",
                    PhysicalRequirements = null
                }
            };
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Adds a preference if it does not already exist for the user+type pair.
        /// </summary>
        public bool InsertUserTaskPreference(string userID, string taskType)
        {
            bool exists = _preferences.Any(p =>
                p.UserID == userID &&
                string.Equals(p.TaskType, taskType, StringComparison.OrdinalIgnoreCase));

            if (exists) return false;

            _preferences.Add(new UserTaskPreference
            {
                UserID    = userID,
                TaskType  = taskType,
                CreatedAt = DateTime.Now
            });
            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Removes a single preference entry matching the user+type pair.
        /// </summary>
        public bool DeleteUserTaskPreference(string userID, string taskType)
        {
            var pref = _preferences.FirstOrDefault(p =>
                p.UserID == userID &&
                string.Equals(p.TaskType, taskType, StringComparison.OrdinalIgnoreCase));

            if (pref == null) return false;

            _preferences.Remove(pref);
            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Removes all preferences for the given user. Returns the count removed.
        /// </summary>
        public int DeleteAllUserTaskPreferences(string userID)
        {
            int count = _preferences.RemoveAll(p => p.UserID == userID);
            return count;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all preferences saved by the given user.
        /// </summary>
        public List<UserTaskPreference> SelectUserTaskPreferences(string userID)
            => _preferences.Where(p => p.UserID == userID).ToList();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks whose type matches any of the user's saved preferences.
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByUserPreferences(string userID)
        {
            var preferredTypes = _preferences
                .Where(p => p.UserID == userID)
                .Select(p => p.TaskType)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return _tasks
                .Where(t => t.TaskStatus == "Active" && preferredTypes.Contains(t.TaskType))
                .ToList();
        }
    }
}

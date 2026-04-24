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
    /// Created: 04/22/2026
    /// Summary: Business logic manager for volunteer task (opportunity) operations.
    ///          Thin wrapper over ITaskAccessor so MVC controllers stay in the
    ///          logic layer and do not reference the data access layer directly.
    ///          Follows the two-constructor pattern used by all managers in this project.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added GetUpcomingActiveTasks, GetTasksByType, GetTasksByLocation,
    ///                   and GetAllTaskTypes for CRS-VT-81, CRS-VT-23, and CRS-VT-24.
    /// </summary>
    public class VolunteerTaskManager : IVolunteerTaskManager
    {
        private readonly ITaskAccessor _taskAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Default constructor — creates a concrete TaskAccessor instance.
        /// </summary>
        public VolunteerTaskManager()
        {
            _taskAccessor = new TaskAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injected constructor used in unit testing with a fake accessor.
        /// </summary>
        public VolunteerTaskManager(ITaskAccessor taskAccessor)
        {
            _taskAccessor = taskAccessor
                ?? throw new ArgumentNullException(nameof(taskAccessor));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Returns all volunteer tasks with Active status.
        /// </summary>
        public List<VolunteerOpportunity> GetAllActiveTasks()
        {
            try
            {
                return _taskAccessor.SelectAllActiveTasks();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving active volunteer tasks.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Returns all volunteer tasks scheduled for the given date.
        /// </summary>
        public List<VolunteerOpportunity> GetTasksByDate(DateTime taskDate)
        {
            try
            {
                return _taskAccessor.SelectTasksByDate(taskDate);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by date.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Returns all volunteer tasks matching the given status string.
        /// </summary>
        public List<VolunteerOpportunity> GetTasksByStatus(string taskStatus)
        {
            try
            {
                return _taskAccessor.SelectTasksByStatus(taskStatus);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by status.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Returns a single volunteer task by its ID, or null if not found.
        /// </summary>
        public VolunteerOpportunity? GetTaskByID(int taskID)
        {
            try
            {
                return _taskAccessor.SelectTaskByID(taskID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving the volunteer task.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose date is today or in the future,
        ///          ordered by date ascending. Implements CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> GetUpcomingActiveTasks()
        {
            try
            {
                return _taskAccessor.SelectUpcomingActiveTasks();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving upcoming volunteer tasks.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks matching the specified task type.
        ///          Implements CRS-VT-23 (Filter Tasks By Type).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> GetTasksByType(string taskType)
        {
            if (string.IsNullOrWhiteSpace(taskType))
                throw new ArgumentException("Task type is required.", nameof(taskType));

            try
            {
                return _taskAccessor.SelectTasksByType(taskType);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by type.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose address contains the location search term.
        ///          Implements the location filter of CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> GetTasksByLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("Location search term is required.", nameof(location));

            try
            {
                return _taskAccessor.SelectTasksByLocation(location);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by location.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns the distinct list of active task types for filter dropdowns.
        ///          Implements CRS-VT-24 (View Task Requirements).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<string> GetAllTaskTypes()
        {
            try
            {
                return _taskAccessor.SelectAllTaskTypes();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving task types.", ex);
            }
        }
    }
}

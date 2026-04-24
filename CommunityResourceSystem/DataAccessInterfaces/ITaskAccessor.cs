using System;
using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interface for task data access methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added SelectUpcomingActiveTasks, SelectTasksByType,
    ///                   SelectTasksByLocation, and SelectAllTaskTypes for
    ///                   CRS-VT-81, CRS-VT-23, and CRS-VT-24.
    /// </summary>
    public interface ITaskAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks with Active status.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> SelectAllActiveTasks();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks scheduled on the given date.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> SelectTasksByDate(DateTime taskDate);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks matching the given status string.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> SelectTasksByStatus(string taskStatus);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single task by its primary key using inline SQL for
        ///          resilience against stored procedure availability during team rebuilds.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT.
        /// </summary>
        VolunteerOpportunity? SelectTaskByID(int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Checks whether the volunteer already has a task scheduled that
        ///          conflicts with the given task's date and time.
        /// </summary>
        bool CheckVolunteerTaskConflict(int volunteerID, int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose TaskDate is today or in the future,
        ///          ordered by date ascending. Implements CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> SelectUpcomingActiveTasks();
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks matching the specified task type.
        ///          Implements CRS-VT-23 (Filter Tasks By Type).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> SelectTasksByType(string taskType);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose address contains the given search term.
        ///          Implements the location filter of CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> SelectTasksByLocation(string location);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns the distinct list of active task types for populating
        ///          filter dropdowns and preference checkboxes.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<string> SelectAllTaskTypes();
    }
}

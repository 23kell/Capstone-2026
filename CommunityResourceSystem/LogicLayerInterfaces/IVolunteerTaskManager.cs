using System;
using System.Collections.Generic;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/22/2026
    /// Summary: Interface for volunteer task (opportunity) business logic operations.
    ///          Wraps ITaskAccessor for use in the MVC presentation layer so that
    ///          controllers depend only on the logic layer, not the data access layer.
    /// </summary>
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/22/2026
    /// Summary: Interface for volunteer task (opportunity) business logic operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added GetUpcomingActiveTasks, GetTasksByType,
    ///                   GetTasksByLocation, and GetAllTaskTypes for
    ///                   CRS-VT-81, CRS-VT-23, and CRS-VT-24.
    /// </summary>
    public interface IVolunteerTaskManager
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks with Active status.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> GetAllActiveTasks();
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks scheduled on the given date.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> GetTasksByDate(DateTime taskDate);
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks matching the given status string.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        List<VolunteerOpportunity> GetTasksByStatus(string taskStatus);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single task by its primary key using inline SQL for
        ///          resilience against stored procedure availability during team rebuilds.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT.
        /// </summary>
        VolunteerOpportunity? GetTaskByID(int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose TaskDate is today or in the future,
        ///          ordered by date ascending. Implements CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> GetUpcomingActiveTasks();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks matching the specified task type.
        ///          Implements CRS-VT-23 (Filter Tasks By Type).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> GetTasksByType(string taskType);
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose address contains the given search term.
        ///          Implements the location filter of CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<VolunteerOpportunity> GetTasksByLocation(string location);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns the distinct list of active task types for populating
        ///          filter dropdowns and preference checkboxes.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<string> GetAllTaskTypes();
    }
}

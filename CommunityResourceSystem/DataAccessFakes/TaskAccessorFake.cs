using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Fake accessor for volunteer task data used in unit testing.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added TaskType, Difficulty, and PhysicalRequirements to seed data.
    ///                   Added SelectUpcomingActiveTasks, SelectTasksByType,
    ///                   SelectTasksByLocation, and SelectAllTaskTypes for
    ///                   CRS-VT-81, CRS-VT-23, and CRS-VT-24.
    /// </summary>
    public class TaskAccessorFake : ITaskAccessor
    {
        private readonly List<VolunteerOpportunity> _tasks;

        public TaskAccessorFake()
        {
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
                    ExpectationBefore    = "Arrive 15 minutes early.",
                    ExpectationDuring    = "Help sort and distribute items.",
                    ExpectationAfter     = "Clean up station.",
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
                    ExpectationBefore    = "Review visitor list.",
                    ExpectationDuring    = "Greet and guide visitors.",
                    ExpectationAfter     = "Return materials.",
                    TaskStatus           = "Active",
                    TaskType             = "Administrative",
                    Difficulty           = "Moderate",
                    PhysicalRequirements = null
                },
                new VolunteerOpportunity
                {
                    TaskID               = 100002,
                    GroupID              = 100002,
                    TaskDescription      = "Closed test task.",
                    Address              = "111 Closed Ave, Cedar Rapids, IA",
                    Phone                = "3195550303",
                    Email                = "closed@test.org",
                    PostedDate           = DateTime.Now,
                    TaskDate             = DateTime.Now.AddDays(3),
                    ExpectationBefore    = "None",
                    ExpectationDuring    = "None",
                    ExpectationAfter     = "None",
                    TaskStatus           = "Closed",
                    TaskType             = "Cleanup",
                    Difficulty           = "Heavy",
                    PhysicalRequirements = "Must be able to stand for 4+ hours."
                }
            };
        }

        public List<VolunteerOpportunity> SelectAllActiveTasks()
            => _tasks.Where(t => t.TaskStatus == "Active").ToList();

        public List<VolunteerOpportunity> SelectTasksByDate(DateTime taskDate)
            => _tasks.Where(t => t.TaskDate.HasValue && t.TaskDate.Value.Date == taskDate.Date).ToList();

        public List<VolunteerOpportunity> SelectTasksByStatus(string taskStatus)
            => _tasks.Where(t => t.TaskStatus == taskStatus).ToList();

        public VolunteerOpportunity? SelectTaskByID(int taskID)
            => _tasks.FirstOrDefault(t => t.TaskID == taskID);

        // Simulates a conflict for one specific test case (volunteerID=999999, taskID=100001)
        public bool CheckVolunteerTaskConflict(int volunteerID, int taskID)
            => volunteerID == 999999 && taskID == 100001;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks with a future or today TaskDate, ordered by date.
        ///          Implements CRS-VT-81 (View Upcoming Tasks).
        /// </summary>
        public List<VolunteerOpportunity> SelectUpcomingActiveTasks()
            => _tasks
                .Where(t => t.TaskStatus == "Active"
                         && t.TaskDate.HasValue
                         && t.TaskDate.Value.Date >= DateTime.Today)
                .OrderBy(t => t.TaskDate)
                .ToList();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks matching the specified task type (case-insensitive).
        ///          Implements CRS-VT-23 (Filter Tasks By Type).
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByType(string taskType)
            => _tasks
                .Where(t => t.TaskStatus == "Active"
                         && string.Equals(t.TaskType, taskType, StringComparison.OrdinalIgnoreCase))
                .ToList();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks whose address contains the search term (case-insensitive).
        ///          Implements the location filter of CRS-VT-81 (View Upcoming Tasks).
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByLocation(string location)
            => _tasks
                .Where(t => t.TaskStatus == "Active"
                         && t.Address.Contains(location, StringComparison.OrdinalIgnoreCase))
                .ToList();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns distinct task types from active tasks for populating filter dropdowns.
        ///          Implements CRS-VT-24 (View Task Requirements).
        /// </summary>
        public List<string> SelectAllTaskTypes()
            => _tasks
                .Where(t => t.TaskStatus == "Active")
                .Select(t => t.TaskType)
                .Distinct()
                .OrderBy(t => t)
                .ToList();
    }
}

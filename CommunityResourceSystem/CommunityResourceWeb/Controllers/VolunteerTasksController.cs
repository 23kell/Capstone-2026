// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        MVC controller for CRS-VT-81 (View Upcoming Tasks), CRS-VT-23
//                 (Filter Tasks By Type), and CRS-VT-24 (View Task Requirements).
//                 Index accepts optional query-string filters (date, location, taskType)
//                 and returns matching upcoming active tasks. Details shows the full
//                 requirement information for a single task.
//                 Requires authentication.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class VolunteerTasksController : Controller
    {
        private readonly IVolunteerTaskManager _taskManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injects the volunteer task manager for task retrieval and filtering.
        /// </summary>
        public VolunteerTasksController(IVolunteerTaskManager taskManager)
        {
            _taskManager = taskManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Lists upcoming active tasks. Accepts optional filters via query string:
        ///          date (MM/dd/yyyy), location (substring), taskType (exact match).
        ///          If no filters are provided all upcoming tasks are returned.
        ///          Implements CRS-VT-81 and CRS-VT-23.
        /// </summary>
        [HttpGet]
        public IActionResult Index(string? date, string? location, string? taskType)
        {
            try
            {
                List<VolunteerOpportunity> tasks;

                if (!string.IsNullOrWhiteSpace(taskType))
                {
                    tasks = _taskManager.GetTasksByType(taskType);
                }
                else if (!string.IsNullOrWhiteSpace(location))
                {
                    tasks = _taskManager.GetTasksByLocation(location);
                }
                else if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, out DateTime parsedDate))
                {
                    tasks = _taskManager.GetTasksByDate(parsedDate);
                }
                else
                {
                    tasks = _taskManager.GetUpcomingActiveTasks();
                }

                List<string> taskTypes = _taskManager.GetAllTaskTypes();

                ViewData["ActivePage"]     = "VolunteerTasks";
                ViewData["FilterDate"]     = date;
                ViewData["FilterLocation"] = location;
                ViewData["FilterTaskType"] = taskType;
                ViewData["TaskTypes"]      = taskTypes;

                return View("~/Views/Pages/VolunteerTasks/Index.cshtml", tasks);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load volunteer tasks: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Shows full details for a single task including difficulty and
        ///          physical requirements. Implements CRS-VT-24 (View Task Requirements).
        /// </summary>
        [HttpGet]
        public IActionResult Details(int taskID)
        {
            try
            {
                VolunteerOpportunity? task = _taskManager.GetTaskByID(taskID);

                if (task == null)
                {
                    TempData["ErrorMessage"] = "Task not found.";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["ActivePage"] = "VolunteerTasks";
                return View("~/Views/Pages/VolunteerTasks/Details.cshtml", task);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load task details: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

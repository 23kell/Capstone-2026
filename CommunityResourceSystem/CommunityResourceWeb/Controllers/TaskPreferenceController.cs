// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        MVC controller for CRS-VT-86 (Set Preferred Types of Tasks).
//                 Index (GET) loads all task types as checkboxes pre-checked with the
//                 user's existing preferences. Save (POST) replaces the user's preferences
//                 using the replace strategy (delete-all then re-insert).
//                 Requires authentication.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class TaskPreferenceController : Controller
    {
        private readonly IUserTaskPreferenceManager _preferenceManager;
        private readonly IVolunteerTaskManager      _taskManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injects the preference manager and the task manager (for all-type lookup).
        /// </summary>
        public TaskPreferenceController(
            IUserTaskPreferenceManager preferenceManager,
            IVolunteerTaskManager      taskManager)
        {
            _preferenceManager = preferenceManager;
            _taskManager       = taskManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Shows all task types as checkboxes with the user's current preferences
        ///          pre-checked. Implements CRS-VT-86 (Set Preferred Types of Tasks).
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                List<string>             allTypes   = _taskManager.GetAllTaskTypes();
                List<UserTaskPreference> savedPrefs = _preferenceManager.GetPreferences(userID);

                var savedSet = new HashSet<string>(
                    savedPrefs.Select(p => p.TaskType),
                    StringComparer.OrdinalIgnoreCase);

                ViewData["ActivePage"] = "TaskPreferences";
                ViewData["AllTypes"]   = allTypes;
                ViewData["SavedTypes"] = savedSet;

                return View("~/Views/Pages/TaskPreference/Index.cshtml");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load task preferences: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Receives the list of selected task types from the form and replaces
        ///          the user's preferences using the replace strategy. Implements CRS-VT-86.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(List<string>? selectedTypes)
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                _preferenceManager.SavePreferences(userID, selectedTypes ?? new List<string>());

                TempData["SuccessMessage"] = selectedTypes?.Count > 0
                    ? $"Your task preferences have been saved ({selectedTypes.Count} type(s) selected)."
                    : "Your task preferences have been cleared.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not save preferences: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

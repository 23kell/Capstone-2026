// Creator:        Mouftaou Orou Dramani
// Created:        04/22/2026
// Summary:        MVC controller for the Sign Up to Volunteer feature. Allows users
//                 with the Volunteer (or Admin) role to browse active volunteer tasks
//                 and sign up for one. Delegates business logic to IVolunteerTaskManager
//                 and IRequestSignUpManager.

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize(Roles = "Admin,Volunteer")]
    public class VolunteerSignUpController : Controller
    {
        private readonly IVolunteerTaskManager _volunteerTaskManager;
        private readonly IRequestSignUpManager _requestSignUpManager;
        private readonly IVolunteerManager _volunteerManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects task manager, sign-up manager, and volunteer manager via DI.
        /// </summary>
        public VolunteerSignUpController(
            IVolunteerTaskManager volunteerTaskManager,
            IRequestSignUpManager requestSignUpManager,
            IVolunteerManager volunteerManager)
        {
            _volunteerTaskManager = volunteerTaskManager;
            _requestSignUpManager = requestSignUpManager;
            _volunteerManager = volunteerManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Lists all active volunteer tasks available for sign-up.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var tasks = _volunteerTaskManager.GetAllActiveTasks();
                return View("~/Views/Pages/VolunteerSignUp/Index.cshtml", tasks);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load volunteer tasks. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows the full details of a single volunteer task, including sign-up button.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var task = _volunteerTaskManager.GetTaskByID(id);
                if (task == null)
                {
                    TempData["ErrorMessage"] = "The selected task could not be found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/VolunteerSignUp/Details.cshtml", task);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load the task details.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Signs the current volunteer up for the given task ID.
        ///          Retrieves the volunteer profile to resolve the VolunteerID,
        ///          then delegates validation and persistence to IRequestSignUpManager.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(int taskID)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            try
            {
                Volunteer? volunteer = null;
                try { volunteer = _volunteerManager.GetVolunteerByUserID(userID); }
                catch { /* GetVolunteerByUserID throws when no profile found */ }

                if (volunteer == null)
                {
                    TempData["ErrorMessage"] = "A volunteer profile is required to sign up for tasks. Please contact an administrator.";
                    return RedirectToAction(nameof(Details), new { id = taskID });
                }

                bool success = _requestSignUpManager.SignUpVolunteer(volunteer.VolunteerID, taskID);
                if (success)
                {
                    TempData["SuccessMessage"] = "You have signed up successfully. Your request is now pending approval.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id = taskID });
            }
        }
    }
}

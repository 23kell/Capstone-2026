// Creator:        Edward McKeown
// Created:        04/05/2026
// Summary:        MVC Controller for CRS-VT-74 (Create), CRS-VT-75 (Edit),
//                 and CRS-VT-76 (Deactivate) Coordinator Group.
//                 Views live in Views/Pages/CoordinatorGroup/.
// Last Updated By: Edward McKeown
// Last Updated:   04/08/2026
// What Was Changed: Added Manage (GET), Deactivate (POST), and Reactivate (POST)
//                   actions for CRS-VT-76. Manage is Admin-only; the existing
//                   Create/Edit/Index actions remain VolunteerCoordinator|Admin.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: MVC Controller for coordinator Group management.
    ///          Index / Create / Edit require VolunteerCoordinator or Admin.
    ///          Manage / Deactivate / Reactivate require Admin only.
    ///          Views live in Views/Pages/CoordinatorGroup/.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added Manage, Deactivate, Reactivate for CRS-VT-76.
    /// </summary>
    [Authorize(Roles = "VolunteerCoordinator,Admin")]
    public class CoordinatorGroupController : Controller
    {
        private readonly ICoordinatorGroupManager _groupManager;
        private readonly ILogger<CoordinatorGroupController> _logger;

        public CoordinatorGroupController(
            ICoordinatorGroupManager groupManager,
            ILogger<CoordinatorGroupController> logger)
        {
            _groupManager = groupManager;
            _logger = logger;
        }

        // =====================================================================
        // My Groups Index
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: GET — Loads all ACTIVE Groups for the logged-in coordinator.
        ///          Route: /CoordinatorGroup or /CoordinatorGroup/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var vm = new CoordinatorGroupIndexViewModel();

            try
            {
                vm.Groups = _groupManager.GetGroupsByUser(userID);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Error loading groups for user {UserID}.", userID);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error loading groups for user {UserID}.", userID);
                TempData["ErrorMessage"] = "An unexpected error occurred loading your groups.";
            }

            ViewData["ActivePage"] = "CoordinatorGroup";
            return View("~/Views/Pages/CoordinatorGroup/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-VT-74  —  Create
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Returns the blank Create Group form.
        ///          Route: /CoordinatorGroup/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "CoordinatorGroup";
            return View("~/Views/Pages/CoordinatorGroup/Create.cshtml",
                new CoordinatorGroupCreateViewModel());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Validates and creates a new Group, then redirects
        ///          to Index. Route: POST /CoordinatorGroup/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Redirect to Index on success.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CoordinatorGroupCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Create.cshtml", vm);
            }

            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            try
            {
                int newGroupID = _groupManager.CreateGroup(userID, vm.GroupName.Trim());
                TempData["SuccessMessage"] =
                    $"Group \"{vm.GroupName.Trim()}\" created successfully (ID: {newGroupID}).";
                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation creating coordinator group.");
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Create.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating coordinator group.");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred.");
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-VT-75  —  Edit
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Pre-populates the Edit form for the given GroupID.
        ///          Route: /CoordinatorGroup/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Added ViewData ActivePage.
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            CoordinatorGroup group;

            try
            {
                group = _groupManager.GetGroupByID(id);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Error retrieving group {GroupID}.", id);
                return NotFound();
            }

            if (group == null)
                return NotFound();

            var vm = new CoordinatorGroupEditViewModel
            {
                GroupID = group.GroupID,
                GroupName = group.GroupName,
                OriginalGroupName = group.GroupName
            };

            ViewData["ActivePage"] = "CoordinatorGroup";
            return View("~/Views/Pages/CoordinatorGroup/Edit.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Validates and updates the Group name, then redirects
        ///          to Index. Route: POST /CoordinatorGroup/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Redirect to Index on success.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CoordinatorGroupEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Edit.cshtml", vm);
            }

            try
            {
                bool success = _groupManager.EditGroup(
                    vm.GroupID, vm.GroupName.Trim(), vm.OriginalGroupName);

                if (success)
                {
                    TempData["SuccessMessage"] = "Group updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty,
                    "The group was modified by someone else. Current values are shown below.");

                var current = _groupManager.GetGroupByID(vm.GroupID);
                if (current == null)
                    return NotFound();

                vm.GroupName = current.GroupName;
                vm.OriginalGroupName = current.GroupName;

                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Edit.cshtml", vm);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation editing group {GroupID}.", vm.GroupID);
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Edit.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error editing group {GroupID}.", vm.GroupID);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred.");
                ViewData["ActivePage"] = "CoordinatorGroup";
                return View("~/Views/Pages/CoordinatorGroup/Edit.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-VT-76  —  Manage / Deactivate / Reactivate  (Admin only)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: GET — Loads ALL Groups across all users (active + inactive)
        ///          for Admin deactivation management. Admin-only.
        ///          Route: /CoordinatorGroup/Manage
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Manage()
        {
            var vm = new CoordinatorGroupManageViewModel();

            try
            {
                vm.Groups = _groupManager.GetAllGroups();
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Error loading all groups for admin.");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error loading all groups for admin.");
                TempData["ErrorMessage"] = "An unexpected error occurred loading groups.";
            }

            ViewData["ActivePage"] = "Admin";
            return View("~/Views/Pages/CoordinatorGroup/Manage.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: POST — Deactivates the Group with the given ID and redirects
        ///          back to Manage with a success or error message. Admin-only.
        ///          Route: POST /CoordinatorGroup/Deactivate/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Deactivate(int id)
        {
            try
            {
                bool success = _groupManager.DeactivateGroup(id);

                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                    ? $"Group {id} has been deactivated."
                    : $"Group {id} could not be found.";
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Error deactivating group {GroupID}.", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deactivating group {GroupID}.", id);
                TempData["ErrorMessage"] = "An unexpected error occurred.";
            }

            return RedirectToAction(nameof(Manage));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: POST — Reactivates the Group with the given ID and redirects
        ///          back to Manage with a success or error message. Admin-only.
        ///          Route: POST /CoordinatorGroup/Reactivate/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Reactivate(int id)
        {
            try
            {
                bool success = _groupManager.ReactivateGroup(id);

                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                    ? $"Group {id} has been reactivated."
                    : $"Group {id} could not be found.";
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Error reactivating group {GroupID}.", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error reactivating group {GroupID}.", id);
                TempData["ErrorMessage"] = "An unexpected error occurred.";
            }

            return RedirectToAction(nameof(Manage));
        }
    }
}

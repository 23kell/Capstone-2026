// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        MVC Controller for Resource Updates — all six features.
//                 Index (CRS-SP-45/46): list + filter
//                 Detail (CRS-SP-47): full detail view
//                 Create GET/POST (CRS-SP-44): new update form
//                 Edit GET/POST (CRS-SP-48): edit existing update
//                 Deactivate GET/POST (CRS-SP-49): confirmation + soft-delete
// Last Updated By: Edward McKeown
// Last Updated:   03/21/2026
// What Was Changed: Added Create, Edit, Deactivate actions for CRS-SP-44/48/49.

using CommunityResourceWeb.Models;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: MVC controller for Resource Updates. Read actions (Index, Detail)
    ///          require authentication. Write actions (Create, Edit, Deactivate)
    ///          additionally require Staff or Admin role.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added Create, Edit, Deactivate for CRS-SP-44/48/49.
    /// </summary>
    [Authorize]
    public class ResourceUpdateController : Controller
    {
        private readonly IResourceUpdateManager _manager;
        private readonly IServiceListManager _serviceListManager;
        private readonly ILogger<ResourceUpdateController> _logger;

        public ResourceUpdateController(
            IResourceUpdateManager manager,
            IServiceListManager serviceListManager,
            ILogger<ResourceUpdateController> logger)
        {
            _manager = manager;
            _serviceListManager = serviceListManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SP-45/46  —  Index: list + filter
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Resource update list with optional date/type filters.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(string? updateType, DateTime? dateFrom, DateTime? dateTo, string? activeFilter)
        {
            bool? active = activeFilter switch
            {
                "false" => false,
                "" => null,
                _ => true   // default: active only
            };

            
            ViewData["ActivePage"] = "ResourceUpdates";
            var vm = new ResourceUpdateListViewModel
            {
                SelectedType = updateType,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            try
            {
                vm.ActiveFilter = activeFilter;

                // CORRECT — pass active as the fourth argument
                var updates = _manager.GetResourceUpdatesByFilter(
                    updateType, dateFrom,
                    dateTo.HasValue ? dateTo.Value.AddDays(1).AddSeconds(-1) 
                    : (DateTime?)null,
                    active);
                vm.Updates = updates
                    .Select(u => new ResourceUpdateCardViewModel(u))
                    .ToList();
            }
            catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading resource updates");
                TempData["ErrorMessage"] = $"Unable to load resource updates: {ex.Message}";
            }

            return View("~/Views/Pages/ResourceUpdate/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-47  —  Detail
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Full detail for a single resource update.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Detail(int id)
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            try
            {
                var update = _manager.GetResourceUpdateByID(id);
                var vm = new ResourceUpdateDetailViewModel(update);

                // Pass role flag so view can show Edit/Deactivate buttons
                ViewData["CanManage"] =
                    User.IsInRole("Admin") || User.IsInRole("Manager") ||
                    User.IsInRole("Moderator");

                return View("~/Views/Pages/ResourceUpdate/Detail.cshtml", vm);
            }
            catch (ApplicationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading resource update {ID}", id);
                TempData["ErrorMessage"] = $"Unable to load resource update: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // CRS-SP-44  —  Create
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: GET — Blank create form. Loads ServiceList dropdown.
        ///          Staff/Admin only. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            var vm = new ResourceUpdateFormViewModel();
            LoadServiceListOptions(vm);
            return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: POST — Saves a new ResourceUpdate. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Create(ResourceUpdateFormViewModel vm)
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            if (!ModelState.IsValid)
            {
                LoadServiceListOptions(vm);
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }

            try
            {
                _manager.CreateResourceUpdate(
                    vm.ServiceListID, vm.UpdateTitle, vm.UpdateBody, vm.UpdateType);
                TempData["SuccessMessage"] = "Resource update created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                LoadServiceListOptions(vm);
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating resource update");
                ModelState.AddModelError("", $"Failed to create: {ex.Message}");
                LoadServiceListOptions(vm);
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SP-48  —  Edit
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: GET — Edit form pre-populated with existing values. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Edit(int id)
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            try
            {
                var update = _manager.GetResourceUpdateByID(id);
                var vm = new ResourceUpdateFormViewModel
                {
                    ResourceUpdateID = update.ResourceUpdateID,
                    ServiceListID = update.ServiceListID,
                    ServiceName = update.ServiceName,
                    UpdateTitle = update.UpdateTitle,
                    UpdateBody = update.UpdateBody,
                    UpdateType = update.UpdateType,
                    IsEdit = true
                };
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: POST — Saves changes to an existing ResourceUpdate. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Edit(ResourceUpdateFormViewModel vm)
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            if (!ModelState.IsValid)
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);

            try
            {
                _manager.ModifyResourceUpdate(
                    vm.ResourceUpdateID, vm.UpdateTitle, vm.UpdateBody, vm.UpdateType);
                TempData["SuccessMessage"] = "Resource update saved successfully.";
                return RedirectToAction(nameof(Detail), new { id = vm.ResourceUpdateID });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing resource update {ID}", vm.ResourceUpdateID);
                ModelState.AddModelError("", $"Failed to save: {ex.Message}");
                return View("~/Views/Pages/ResourceUpdate/Manage.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SP-49  —  Deactivate
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: GET — Deactivation confirmation page. CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Deactivate(int id)
        {
            ViewData["ActivePage"] = "ResourceUpdates";
            try
            {
                var update = _manager.GetResourceUpdateByID(id);
                return View("~/Views/Pages/ResourceUpdate/Deactivate.cshtml",
                    new ResourceUpdateDeactivateViewModel(update));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: POST — Confirms deactivation. Soft-deletes the update. CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult DeactivateConfirmed(int id)
        {
            try
            {
                _manager.RemoveResourceUpdate(id);
                TempData["SuccessMessage"] =
                    "Resource update successfully deactivated.";
            }
            catch (Exception ex)
            { 
                TempData["ErrorMessage"] = $"Failed to deactivate: {ex.Message}"; 
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: POST — Reactivates a deactivated ResourceUpdate.
        ///          Route: POST /ResourceUpdate/Reactivate
        ///          Staff/Admin only.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Moderator")]
        public IActionResult Reactivate(int id)
        {
            try
            {
                _manager.ReactivateResourceUpdate(id);
                TempData["SuccessMessage"] = "Resource update successfully reactivated.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to reactivate: {ex.Message}";
            }
            return RedirectToAction(nameof(Detail), new { id });
        }

        // ── Private helpers ───────────────────────────────────────────────────
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Populates the ServiceListOptions dropdown on the form ViewModel.
        ///          Silently swallows failures so a service-list load error doesn't
        ///          prevent the create/edit form from rendering.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadServiceListOptions(ResourceUpdateFormViewModel vm)
        {
            try
            {
                vm.ServiceListOptions = _serviceListManager
                    .GetActiveServiceLists()
                    ?.Select(s => new Microsoft.AspNetCore.Mvc.Rendering
                        .SelectListItem(s.ServiceName, s.ServiceListID.ToString()))
                    .ToList() ?? new();
            }
            catch 
            { 
                vm.ServiceListOptions = new(); 
            }
        }
    }
}
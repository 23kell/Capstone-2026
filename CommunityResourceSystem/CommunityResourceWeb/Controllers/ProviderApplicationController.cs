// Creator:         Edward McKeown
// Created:         03/29/2026
// Summary:         MVC Controller for Service Provider Application pages.
//                  Apply (GET/POST) is open to any authenticated non-guest user.
//                  Index, Detail, Approve, and Deny are Admin-only.
//                  Mirrors the WPF SubmitProviderApplicationPage and
//                  ProviderApplicationListPage / ProviderApplicationDetailPage.
//                  CRS-SP-81  — Submit Service Provider Application
//                  CRS-SYS-104 — View Pending Applications
//                  CRS-SYS-105 — View Application Details
//                  CRS-SYS-106 — Approve or Deny Application
// Last Updated By: Edward McKeown
// Last Updated:    03/29/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            MVC Controller for Service Provider Application pages.
    ///                     All actions require an authenticated user. Apply is open
    ///                     to any non-Guest; admin actions require Admin role.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [Authorize]
    public class ProviderApplicationController : Controller
    {
        private readonly IServiceProviderApplicationManager _appManager;
        private readonly ILogger<ProviderApplicationController> _logger;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor with constructor injection per n-tier rules.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ProviderApplicationController(
            IServiceProviderApplicationManager appManager,
            ILogger<ProviderApplicationController> logger)
        {
            _appManager = appManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SYS-104 / CRS-SYS-107 — Admin: View / Filter Applications
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads all applications filtered by the status
        ///                     query-string parameter. Defaults to Pending.
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        ///                     CRS-SYS-107 — Filter Service Provider Applications by status.
        ///                     Admin only.
        ///                     Route: /ProviderApplication/Index
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Added CRS-SYS-107 coverage note — filter was already
        ///                     implemented via status query-string parameter; formally
        ///                     documenting it as the CRS-SYS-107 implementation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Index(string status = "Pending")
        {
            var vm = new ProviderApplicationIndexViewModel
            {
                StatusFilter = status
            };

            try
            {
                string filterArg = status.Equals("All", StringComparison.OrdinalIgnoreCase)
                    ? null : status;

                var applications = _appManager.GetApplicationsByStatus(filterArg);

                vm.Applications = applications
                    .Select(ProviderApplicationRowViewModel.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading provider applications with status {Status}", status);
                TempData["ErrorMessage"] = $"Could not load applications: {ex.Message}";
            }

            return View("~/Views/Pages/ProviderApplication/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-105 — Admin: View Application Detail
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads the full details of a single application.
        ///                     Admin only.
        ///                     Route: /ProviderApplication/Detail/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Detail(int id)
        {
            ServiceProviderApplication application = null;

            try
            {
                application = _appManager.GetApplicationByID(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading application {Id}", id);
                TempData["ErrorMessage"] = $"Could not load application: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            if (application == null)
            {
                TempData["ErrorMessage"] = $"Application #{id} was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ProviderApplicationDetailViewModel
            {
                Application = application
            };

            return View("~/Views/Pages/ProviderApplication/Detail.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-106 — Admin: Approve Application
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Approves the application and creates a live
        ///                     ServiceProvider record within a single transaction.
        ///                     Admin only.
        ///                     Route: POST /ProviderApplication/Approve/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id, string reviewNotes)
        {
            string adminUserID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? "SYSTEM";

            try
            {
                _appManager.ApproveApplication(id, adminUserID, reviewNotes);
                TempData["SuccessMessage"] =
                    "Application approved. The organization is now an active Service Provider.";
            }
            catch (InvalidOperationException ioex)
            {
                TempData["ErrorMessage"] = ioex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving application {Id}", id);
                TempData["ErrorMessage"] = $"Could not approve application: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // CRS-SYS-106 — Admin: Deny Application
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Denies the application and records the reason.
        ///                     Admin only.
        ///                     Route: POST /ProviderApplication/Deny/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Deny(int id, string reviewNotes)
        {
            string adminUserID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? "SYSTEM";

            try
            {
                _appManager.DenyApplication(id, adminUserID, reviewNotes);
                TempData["SuccessMessage"] = "Application has been denied.";
            }
            catch (InvalidOperationException ioex)
            {
                TempData["ErrorMessage"] = ioex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error denying application {Id}", id);
                TempData["ErrorMessage"] = $"Could not deny application: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // CRS-SP-81 — Applicant: Submit Application
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Displays the blank application form.
        ///                     Any authenticated non-Guest user may apply.
        ///                     Route: /ProviderApplication/Apply
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Apply()
        {
            return View("~/Views/Pages/ProviderApplication/Apply.cshtml",
                        new ProviderApplicationFormViewModel());
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Validates the form, builds the domain object,
        ///                     calls SubmitApplication, and redirects to a confirmation
        ///                     page on success.
        ///                     Route: POST /ProviderApplication/Apply
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(ProviderApplicationFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/ProviderApplication/Apply.cshtml", vm);
            }

            string userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userID))
            {
                ModelState.AddModelError(string.Empty,
                    "Your session has expired. Please log in again.");
                return View("~/Views/Pages/ProviderApplication/Apply.cshtml", vm);
            }

            try
            {
                var domain = vm.ToDomain(userID);
                int newID = _appManager.SubmitApplication(domain);

                TempData["SuccessMessage"] =
                    $"Your application has been submitted (Application #{newID}). " +
                    "An administrator will review it and notify you of the decision.";

                return RedirectToAction("Index", "Home");
            }
            catch (ArgumentException aex)
            {
                ModelState.AddModelError(string.Empty, aex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting provider application for user {UserID}", userID);
                ModelState.AddModelError(string.Empty,
                    $"An unexpected error occurred: {ex.Message}");
            }

            return View("~/Views/Pages/ProviderApplication/Apply.cshtml", vm);
        }
    }
}
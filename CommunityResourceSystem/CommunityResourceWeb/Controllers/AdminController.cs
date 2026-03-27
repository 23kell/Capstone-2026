// Creator:        Edward McKeown
// Created:        03/26/2026
// Summary:        MVC Controller for Admin-only pages. Serves the Admin Panel hub
//                 (Index) and the About page (About). Both actions require the
//                 "Admin" role — mirrors the WPF AdminPanelPage role check and the
//                 AboutWindow which is opened from the Help menu.
//                 Route prefix: /Admin
// Last Updated By: Edward McKeown
// Last Updated:    03/26/2026
// What Was Changed: Initial Creation.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/26/2026
    /// Summary: Controller for the Admin section of the CRS web application.
    ///          All actions are gated to the "Admin" role. Serves the Admin Panel
    ///          navigation hub (Index) and the project About page (About).
    ///          The Admin Panel mirrors the WPF AdminPanelPage.xaml card layout,
    ///          organized by the same six categories: User Management, Service
    ///          Providers, Donations, Programs, Inventory, and Communications.
    ///          The About page mirrors the WPF AboutWindow.xaml content.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/26/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger)
        {
            _logger = logger;
        }

        // =====================================================================
        // Admin Panel — Index
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the Admin Panel hub page. Passes the current
        ///          admin's display name to the view for the header greeting.
        ///          Mirrors AdminPanelPage.xaml constructor logic that sets
        ///          txtAdminName after verifying the Admin role.
        ///          Route: /Admin  or  /Admin/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            // Pass admin display name to view (mirrors txtAdminName.Text in WPF)
            ViewData["AdminDisplayName"] = User.Identity?.Name ?? "Administrator";
            ViewData["Title"] = "Admin Panel";
            ViewData["ActivePage"] = "Admin";
            return View("~/Views/Pages/Admin/Index.cshtml");
        }

        // =====================================================================
        // About Page
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the About page for the CRS project, displaying
        ///          project mission, key features, capstone info, full development
        ///          team organized by Scrum Groups 1–5, and Project Leadership.
        ///          Mirrors the content of AboutWindow.xaml.
        ///          Also reachable as Home/About (HomeController delegates here)
        ///          so the footer "About" link works for all authenticated users.
        ///          Route: /Admin/About
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult About()
        {
            ViewData["Title"] = "About";
            ViewData["ActivePage"] = "About";
            return View("~/Views/Pages/Admin/About.cshtml");
        }

        // =====================================================================
        // Stub pass-throughs referenced from _Layout.cshtml sidebar
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Redirects to the ServiceProvider Index (Manage Users
        ///          sidebar link in _Layout). Placeholder until a dedicated
        ///          web user-management page is built.
        ///          Route: /Admin/Users
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Users()
        {
            // TODO: Replace with dedicated user management view when available
            TempData["InfoMessage"] = "User management is not yet available in the web application.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Redirects to Admin Index with info message. Placeholder
        ///          until a dedicated web bans/restrictions page is built.
        ///          Route: /Admin/Bans
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Bans()
        {
            // TODO: Replace with dedicated bans/restrictions view when available
            TempData["InfoMessage"] = "Ban management is not yet available in the web application.";
            return RedirectToAction(nameof(Index));
        }
    }
}
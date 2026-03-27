// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        MVC Controller for System Role pages.
//                 CRS-SYS-64: Filter Applications by Role and Status
//                 CRS-SYS-80: Filter List of User Roles
//                 CRS-SYS-81: Search List of User Roles
//                 All actions require Admin role — Admin-gated throughout.
// Last Updated By: Edward McKeown
// Last Updated:   03/20/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Admin-gated MVC controller for system role list, filter, and search.
    ///          All three use cases share one Index action — filters are applied
    ///          in-memory after loading the full role list from GetAllSystemRoles().
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleManager _roleManager;
        private readonly ILogger<RoleController> _logger;

        public RoleController(
            IRoleManager roleManager,
            ILogger<RoleController> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SYS-64 / 80 / 81  —  Index: Role list with search and filter
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads all system roles, applies keyword search
        ///          (CRS-SYS-81), IsAdmin filter (CRS-SYS-64), and active
        ///          filter (CRS-SYS-80). All filters are optional query params.
        ///          Route: /Role  or  /Role/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(
            string searchText,
            string adminFilter,
            string activeFilter)
        {
            ViewData["ActivePage"] = "Roles";

            var vm = new RoleListViewModel
            {
                SearchText = searchText,
                AdminFilter = adminFilter,
                ActiveFilter = activeFilter ?? "active"
            };

            try
            {
                var all = _roleManager.GetAllSystemRoles();

                IEnumerable<SystemRole> filtered = all;

                // CRS-SYS-81 — keyword search
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtered = filtered.Where(r =>
                        r.RoleID.Contains(searchText,
                            StringComparison.OrdinalIgnoreCase) ||
                        r.RoleDescription.Contains(searchText,
                            StringComparison.OrdinalIgnoreCase));
                }

                // CRS-SYS-64 — admin filter
                if (!string.IsNullOrWhiteSpace(adminFilter))
                {
                    if (adminFilter.Equals("admin",
                            StringComparison.OrdinalIgnoreCase))
                        filtered = filtered.Where(r => r.IsAdmin);
                    else if (adminFilter.Equals("standard",
                            StringComparison.OrdinalIgnoreCase))
                        filtered = filtered.Where(r => !r.IsAdmin);
                }

                // CRS-SYS-80 — active filter (default: active only)
                string active = activeFilter ?? "active";
                if (active.Equals("active", StringComparison.OrdinalIgnoreCase))
                    filtered = filtered.Where(r => r.RoleActive);
                else if (active.Equals("inactive", StringComparison.OrdinalIgnoreCase))
                    filtered = filtered.Where(r => !r.RoleActive);

                vm.RoleCards = filtered
                    .Select(r => new RoleCardViewModel(r))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading system roles");
                TempData["ErrorMessage"] =
                    $"Unable to load system roles: {ex.Message}";
            }

            return View("~/Views/Pages/Role/Index.cshtml", vm);
        }
    }
}
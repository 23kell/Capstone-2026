// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         MVC controller for the Announcement web pages (CRS-SP-63).
//                  Index and Details are open to any authenticated user;
//                  Create is role-gated to Admin, Manager, and ServiceProvider
//                  to match the WPF AnnouncementListPage gate and the sidebar
//                  visibility rule.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Web controller for announcement list / detail /
    ///                     create. Action-level [Authorize] attributes apply
    ///                     the appropriate gate per verb rather than using a
    ///                     class-level attribute — Index and Details are
    ///                     open to any signed-in user, Create requires staff
    ///                     role membership.
    ///                     CRS-SP-63 — View announcement list.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [Authorize]
    public class AnnouncementController : Controller
    {
        private readonly IAnnouncementManager _announcementManager;
        private readonly ILogger<AnnouncementController> _logger;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Constructor injection. Program.cs must register
        ///                     IAnnouncementManager with AddScoped — see
        ///                     README for the one-line registration note.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public AnnouncementController(
            IAnnouncementManager announcementManager,
            ILogger<AnnouncementController> logger)
        {
            _announcementManager = announcementManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SP-63 — Index
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the announcement list. The
        ///                     `activeOnly` query-string parameter controls
        ///                     whether the page shows currently-displayable
        ///                     announcements only (default) or the full
        ///                     archive.
        ///                     Route: GET /Announcement?activeOnly=true
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(bool activeOnly = false, string submitted = null)
        {
            ViewData["ActivePage"] = "Announcements";

            // First page load (no form submission yet) → default to active-only.
            // Form submission present → trust the checkbox's state directly.
            //   Checkbox checked:   activeOnly == true
            //   Checkbox unchecked: activeOnly == false (no value sent for the field)
            bool effectiveActiveOnly = (submitted == null) ? true : activeOnly;

            var vm = new AnnouncementIndexViewModel { ActiveOnly = effectiveActiveOnly };

            try
            {
                var rows = _announcementManager.GetAnnouncements(effectiveActiveOnly);
                vm.Announcements = rows
                    .Select(AnnouncementRowViewModel.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading announcement list");
                TempData["ErrorMessage"] =
                    "We couldn't load announcements. Please try again.";
            }

            return View("~/Views/Pages/Announcements/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-63 — Details
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders a single announcement in
        ///                     read-only mode.
        ///                     Route: GET /Announcement/Details/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Details(string id)
        {
            ViewData["ActivePage"] = "Announcements";

            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "No announcement specified.";
                return RedirectToAction(nameof(Index));
            }

            Announcement announcement = null;
            try
            {
                announcement = _announcementManager.GetAnnouncementByID(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading announcement {Id}", id);
                TempData["ErrorMessage"] =
                    "We couldn't load that announcement. Please try again.";
                return RedirectToAction(nameof(Index));
            }

            if (announcement == null)
            {
                TempData["ErrorMessage"] =
                    "The announcement you requested was not found.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new AnnouncementDetailViewModel { Announcement = announcement };
            return View("~/Views/Pages/Announcements/Details.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-63 — Create (GET)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the admin-only "Post New
        ///                     Announcement" form with sensible defaults.
        ///                     Role gate matches the WPF version and the
        ///                     sidebar button visibility rule.
        ///                     Route: GET /Announcement/Create
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "Announcements";

            var vm = new AnnouncementCreateViewModel();
            return View("~/Views/Pages/Announcements/Create.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-63 — Create (POST)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            POST — Validates and saves the new announcement,
        ///                     then redirects to Index with a success flash.
        ///                     Route: POST /Announcement/Create
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AnnouncementCreateViewModel vm)
        {
            ViewData["ActivePage"] = "Announcements";

            // Date-range sanity check — easier to surface inline than to rely
            // on the logic layer throwing.
            if (vm.BeginDisplayAt.HasValue && vm.EndDisplayAt.HasValue &&
                vm.EndDisplayAt.Value < vm.BeginDisplayAt.Value)
            {
                ModelState.AddModelError(nameof(vm.EndDisplayAt),
                    "End-display date must be on or after the begin-display date.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Announcements/Create.cshtml", vm);
            }

            try
            {
                _announcementManager.AddAnnouncement(
                    vm.AnnouncementTitle?.Trim(),
                    vm.AnnouncementDetails?.Trim(),
                    vm.AnnouncementType?.Trim(),
                    vm.Importance?.Trim(),
                    vm.Location?.Trim(),
                    vm.BeginDisplayAt,
                    vm.EndDisplayAt,
                    vm.ImportantDateTime,
                    vm.GroupsName?.Trim() ?? string.Empty);

                TempData["SuccessMessage"] =
                    $"Announcement \"{vm.AnnouncementTitle}\" posted.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating announcement");
                ModelState.AddModelError(string.Empty,
                    "We couldn't post the announcement. Please try again.");
                return View("~/Views/Pages/Announcements/Create.cshtml", vm);
            }
        }
    }
}
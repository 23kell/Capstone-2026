// <summary>
// Creator: Edward McKeown
// Created: 03/09/2026
// Summary: MVC controller for top-level site pages — Home, About, Privacy,
//          Terms, Contact, global Search, and the default Error handler.
//          Routes registered here back the links in the sidebar "Main"
//          section and the footer across all pages in the CRS web
//          application. Index populates ViewData["RecentAnnouncements"]
//          for authenticated non-banned users so the home view's
//          _RecentAnnouncements partial can render above Quick Actions.
//          Search aggregates results across service providers, walk-in
//          services, and featured services entirely in memory via the
//          injected manager interfaces; no dedicated search index or
//          stored procedure is required.
//
//          Most actions are marked [Authorize] so anonymous visitors see
//          only the public home page; Index and Privacy are deliberately
//          open to both authenticated and anonymous users so the sign-in
//          and registration flows can reach them.
//
//          Dependencies injected via constructor:
//            ILogger<HomeController>   — diagnostic logging
//            IServiceProviderManager    — search across provider records
//            IWalkInPeriodManager       — walk-in service coordination
//            IServiceListManager        — featured-services search
//            IAnnouncementManager       — home-page recent announcements
// Last Updated By: Edward McKeown
// Last Updated:    04/22/2026
// What Was Changed: Added Terms action to back the new footer link for the
//                   Terms of Use page introduced alongside the
//                   academic-scope Privacy Policy revision.
// </summary>

using CommunityResourceWeb.Models;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CommunityResourceWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IWalkInPeriodManager _walkInPeriodManager;
        private readonly IServiceListManager _serviceListManager;
        private readonly IAnnouncementManager _announcementManager;

        public HomeController(
            ILogger<HomeController> logger,
            IServiceProviderManager serviceProviderManager,
            IWalkInPeriodManager walkInPeriodManager,
            IServiceListManager serviceListManager,
            IAnnouncementManager announcementManager)
        {
            _logger = logger;
            _serviceProviderManager = serviceProviderManager;
            _walkInPeriodManager = walkInPeriodManager;
            _serviceListManager = serviceListManager;
            _announcementManager = announcementManager;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: GET — Renders the default landing page. For authenticated,
        ///          non-banned users, populates ViewData["RecentAnnouncements"]
        ///          with up to three currently-active announcements so the home
        ///          view can render the _RecentAnnouncements partial above
        ///          Quick Actions. CRS-SP-64.
        /// Last Updated By: Edward McKeown
        /// Last Updated:    04/19/2026
        /// What Was Changed: Added CRS-SP-64 recent-announcements fetch for the
        ///                   authenticated home view.
        /// </summary>
        public IActionResult Index()
        {
            // ── CRS-SP-64: Recent announcements for the authenticated view ──
            if (User.Identity?.IsAuthenticated == true &&
                !User.IsInRole("Banned"))
            {
                try
                {
                    var recent = _announcementManager.GetRecentAnnouncements(3);

                    ViewData["RecentAnnouncements"] = recent
                        .Select(RecentAnnouncementCardViewModel.FromDomain)
                        .ToList();
                }
                catch (Exception ex)
                {
                    // Log but never block the home page on an announcement failure.
                    _logger.LogError(ex,
                        "Could not load recent announcements for home page.");
                    ViewData["RecentAnnouncements"] =
                        new List<RecentAnnouncementCardViewModel>();
                }
            }

            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Title"] = "Privacy Policy";
            ViewData["ActivePage"] = "Privacy";
            return View("~/Views/Home/Privacy.cshtml");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the About page for the CRS project. Accessible to
        ///          any authenticated user so the footer "About" link in _Layout.cshtml
        ///          (asp-controller="Home" asp-action="About") works site-wide.
        ///          Shares the same Razor view as Admin/About so there is a single
        ///          source of truth for About page content.
        ///          Route: /Home/About
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [Authorize]
        public IActionResult About()
        {
            ViewData["Title"] = "About CRS System";
            ViewData["ActivePage"] = "About";
            return View("~/Views/Pages/Admin/About.cshtml");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: GET — Global site search (CRS-SYS-101). Aggregates results
        ///          across service providers, walk-in services, and featured
        ///          services entirely in memory using existing manager calls.
        ///          No new stored procedures required.
        ///          Empty-query GET renders the view with Query=null so the
        ///          view renders the "Start your search" empty state — no
        ///          exception on missing data.
        ///          Route: GET /Home/Search?q=...
        /// Last Updated By: Edward McKeown
        /// Last Updated:    03/28/2026
        /// What Was Changed: Added empty-q short-circuit to return view without
        ///                   attempting any manager calls when q is blank.
        /// </summary>
        [HttpGet]
        [Authorize]
        public IActionResult Search(string q)
        {
            ViewData["SearchQuery"] = q;
            ViewData["Title"] = string.IsNullOrWhiteSpace(q)
                ? "Search"
                : $"Search: {q}";
            ViewData["ActivePage"] = "Search";

            var vm = new SearchResultsViewModel { Query = q };

            // Empty query — render the view immediately; the view shows
            // the "Start your search" empty state. No manager calls needed.
            if (string.IsNullOrWhiteSpace(q))
                return View("~/Views/Home/Search.cshtml", vm);

            var query = q.Trim().ToLower();

            try
            {
                // ── 1. Service Providers ─────────────────────────────────────
                var providers = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Where(p => p.Active &&
                           ((p.OrganizationName?.ToLower().Contains(query) ?? false) ||
                            (p.ServiceType?.ToLower().Contains(query) ?? false) ||
                            (p.City?.ToLower().Contains(query) ?? false) ||
                            (p.ContactName?.ToLower().Contains(query) ?? false)));

                foreach (var p in providers)
                {
                    vm.Results.Add(new SearchResultItem
                    {
                        Category = "Service Provider",
                        Title = p.OrganizationName,
                        Subtitle = p.ServiceType,
                        Detail = p.City,
                        Url = Url.Action("Detail", "ServiceProvider", new { id = p.ProviderID }),
                        IconClass = "bi-building-check"
                    });
                }

                // ── 2. Featured Services (ServiceList) ───────────────────────
                var services = _serviceListManager
                    .GetActiveServiceLists()
                    .Where(s => (s.ServiceName?.ToLower().Contains(query) ?? false) ||
                                (s.ServiceDescription?.ToLower().Contains(query) ?? false) ||
                                (s.GeneralAvailability?.ToLower().Contains(query) ?? false));

                foreach (var s in services)
                {
                    vm.Results.Add(new SearchResultItem
                    {
                        Category = "Featured Service",
                        Title = s.ServiceName,
                        Subtitle = s.ServiceDescription,
                        Detail = s.GeneralAvailability,
                        Url = Url.Action("Index", "ServiceList"),
                        IconClass = "bi-star"
                    });
                }

                // ── 3. Walk-In Providers (derived from service provider list) ─
                var walkInProviders = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Where(p => p.Active &&
                                p.ServiceType != null &&
                                p.ServiceType.ToLower().Contains("walk") &&
                                ((p.OrganizationName?.ToLower().Contains(query) ?? false) ||
                                 (p.ServiceType?.ToLower().Contains(query) ?? false) ||
                                 (p.City?.ToLower().Contains(query) ?? false)));

                foreach (var p in walkInProviders)
                {
                    bool alreadyAdded = vm.Results.Any(r =>
                        r.Category == "Walk-In Service" && r.Title == p.OrganizationName);

                    if (!alreadyAdded)
                    {
                        vm.Results.Add(new SearchResultItem
                        {
                            Category = "Walk-In Service",
                            Title = p.OrganizationName,
                            Subtitle = "Walk-In Available",
                            Detail = p.City,
                            Url = Url.Action("Index", "WalkInPublic"),
                            IconClass = "bi-door-open"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing site search for query: {Query}", q);
                TempData["ErrorMessage"] = "Search encountered an error. Please try again.";
            }

            return View("~/Views/Home/Search.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: GET — Renders the static Contact page (CRS-SYS-102).
        ///          Accessible to any authenticated user. The footer link in
        ///          _Layout.cshtml (asp-controller="Home" asp-action="Contact")
        ///          routes here.
        ///          Route: GET /Home/Contact
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [Authorize]
        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact Us";
            ViewData["ActivePage"] = "Contact";
            return View("~/Views/Home/Contact.cshtml");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: GET — Renders the Terms of Use page. Open to any
        ///          authenticated user so the footer "Terms" link (added
        ///          alongside About / Privacy / Contact in _Layout.cshtml)
        ///          works site-wide for authenticated sessions.
        ///          Route: GET /Home/Terms
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [Authorize]
        public IActionResult Terms()
        {
            ViewData["Title"] = "Terms of Use";
            ViewData["ActivePage"] = "Terms";
            return View("~/Views/Home/Terms.cshtml");
        }

    }
}

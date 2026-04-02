// Creator:        Edward McKeown
// Created:        03/19/2026
// Summary:        MVC Controller for seeker-facing Walk-In Provider pages.
//                 Handles Index (search + filter, CRS-SR-05 / CRS-SR-06) and
//                 Detail (provider page, CRS-SR-07). This controller is intentionally
//                 separate from WalkInController, which is provider-facing (managing
//                 periods). This one is client-facing (browsing and finding services).
//                 No [Authorize] is applied at the controller level — these are
//                 public-browse pages accessible to any user including guests, mirroring
//                 the wireframe that shows the search page without requiring login.
//                 Write actions do not exist in this controller.
//                 Views live in Views/Pages/WalkInPublic/.
// Last Updated By: Edward McKeown
// Last Updated:    03/19/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Seeker-facing MVC Controller for Walk-In Provider browsing.
    ///          Index supports keyword search (CRS-SR-05) and filter dropdowns
    ///          (CRS-SR-06). Detail displays a full provider page (CRS-SR-07).
    ///          No authentication required — public browse.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPublicController : Controller
    {
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IWalkInPeriodManager _walkInPeriodManager;
        private readonly ILogger<WalkInPublicController> _logger;

        public WalkInPublicController(
            IServiceProviderManager serviceProviderManager,
            IWalkInPeriodManager walkInPeriodManager,
            ILogger<WalkInPublicController> logger)
        {
            _serviceProviderManager = serviceProviderManager;
            _walkInPeriodManager = walkInPeriodManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SR-05 / CRS-SR-06  —  Index: Search + Filter
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GET — Loads all active walk-in providers, applies optional keyword
        ///          search (CRS-SR-05) and service type / city filter dropdowns
        ///          (CRS-SR-06). Populates filter dropdown options from the full data
        ///          set before filtering so options remain stable.
        ///          No authentication required.
        ///          Route: /WalkInPublic  or  /WalkInPublic/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(
            string searchText,
            string serviceType,
            string city)
        {
            var vm = new WalkInPublicIndexViewModel
            {
                SearchText = searchText,
                ServiceType = serviceType,
                City = city
            };

            try
            {
                // Load active walk-in and emergency providers only
                var all = _serviceProviderManager.GetAllServiceProviders()
                    .Where(p => p.Active &&
                        (p.ServiceType.Equals("Walk-in", StringComparison.OrdinalIgnoreCase) ||
                         p.ServiceType.Equals("Emergency", StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                // Populate stable filter dropdown lists from the walk-in/emergency set
                vm.ServiceTypes = all
                    .Select(p => p.ServiceType)
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Distinct()
                    .OrderBy(t => t)
                    .ToList();

                vm.Cities = all
                    .Select(p => p.City)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                // Apply keyword search (CRS-SR-05)
                IEnumerable<DataDomain.ServiceProvider> filtered = all;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtered = filtered.Where(p =>
                        p.OrganizationName.Contains(
                            searchText, StringComparison.OrdinalIgnoreCase) ||
                        p.ServiceType.Contains(
                            searchText, StringComparison.OrdinalIgnoreCase) ||
                        p.City.Contains(
                            searchText, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrWhiteSpace(p.Description) &&
                         p.Description.Contains(
                            searchText, StringComparison.OrdinalIgnoreCase)));
                }

                // Apply service type filter (CRS-SR-06)
                if (!string.IsNullOrWhiteSpace(serviceType))
                {
                    filtered = filtered.Where(p =>
                        p.ServiceType.Equals(
                            serviceType, StringComparison.OrdinalIgnoreCase));
                }

                // Apply city filter (CRS-SR-06)
                if (!string.IsNullOrWhiteSpace(city))
                {
                    filtered = filtered.Where(p =>
                        p.City.Equals(
                            city, StringComparison.OrdinalIgnoreCase));
                }

                var filteredList = filtered.ToList();

                // Build card view models — fetch active period count per provider
                vm.ProviderCards = filteredList
                    .Select(p => BuildProviderCard(p))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading walk-in public index");
                TempData["ErrorMessage"] =
                    $"Unable to load walk-in services: {ex.Message}";
            }

            return View("~/Views/Pages/WalkInPublic/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SR-07  —  Detail: View Provider's Page
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GET — Loads a single walk-in provider by ProviderID and all their
        ///          active walk-in periods. Implements CRS-SR-07 Normal Flow steps 2–4.
        ///          Route: /WalkInPublic/Detail/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Detail(string id)
        {
            try
            {
                var provider = _serviceProviderManager.GetServiceProviderById(id);
                if (provider == null)
                {
                    TempData["ErrorMessage"] = "Provider not found.";
                    return RedirectToAction(nameof(Index));
                }

                var periods = _walkInPeriodManager
                    .GetAllWalkInPeriodsByProvider(id)
                    .Where(p => p.Active)
                    .OrderBy(p => p.ServiceDate)
                    .ThenBy(p => p.StartTime)
                    .ToList();

                var vm = new WalkInPublicDetailViewModel
                {
                    Provider = provider,
                    ActivePeriods = periods,
                    TodayPeriods = periods
                        .Where(p => p.ServiceDate.Date == DateTime.Today)
                        .ToList()
                };

                return View("~/Views/Pages/WalkInPublic/Detail.cshtml", vm);
            }
            catch (Exception ex)
            {
                // CRS-SR-07 Exception 3a: information fails to load
                _logger.LogError(ex, "Error loading provider detail {Id}", id);
                TempData["ErrorMessage"] =
                    $"Failed to load provider: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // Private Helpers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Builds a WalkInPublicProviderCardViewModel for the index list,
        ///          fetching the active period count for the provider silently
        ///          (failures default to 0 so a single provider error doesn't
        ///          break the whole list).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private WalkInPublicProviderCardViewModel BuildProviderCard(
            DataDomain.ServiceProvider provider)
        {
            int activePeriods = 0;
            try
            {
                activePeriods = _walkInPeriodManager
                    .GetAllWalkInPeriodsByProvider(provider.ProviderID)
                    .Count(p => p.Active);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Could not load periods for provider {Id}", provider.ProviderID);
            }

            return new WalkInPublicProviderCardViewModel(provider, activePeriods);
        }
    }
}
// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        MVC Controller for Featured Services pages (CRS-SYS-02).
//                 Handles Index (list + search + filter + pagination) and
//                 Detail (single service view). No authentication required.
//                 Views live in Views/Pages/ServiceList/.
// Last Updated By: Edward McKeown
// Last Updated:    03/20/2026
// What Was Changed: Added server-side pagination to Index action.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Guest-facing MVC controller for CRS-SYS-02 (View Featured Services).
    ///          Index displays active service listings with keyword search, location
    ///          filter, and server-side pagination. Detail shows a single service.
    ///          No authentication required.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added server-side pagination to Index action.
    /// </summary>
    public class ServiceListController : Controller
    {
        private readonly IServiceListManager _serviceListManager;
        private readonly ILogger<ServiceListController> _logger;

        private const int PageSize = 10;

        public ServiceListController(
            IServiceListManager serviceListManager,
            ILogger<ServiceListController> logger)
        {
            _serviceListManager = serviceListManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads all active featured services, applies optional keyword
        ///          search and local/virtual location filter, then paginates results.
        ///          Implements CRS-SYS-02 Normal Flow. No authentication required.
        ///          Route: /ServiceList  or  /ServiceList/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Added server-side pagination.
        /// </summary>
        [HttpGet]
        public IActionResult Index(
            string searchText,
            string locationFilter,
            int page = 1)
        {
            var vm = new ServiceListIndexViewModel
            {
                SearchText = searchText,
                LocationFilter = locationFilter,
                CurrentPage = page < 1 ? 1 : page
            };

            try
            {
                var all = _serviceListManager.GetActiveServiceLists(active: true);

                IEnumerable<ServiceListVM> filtered = all;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtered = filtered.Where(s =>
                        (!string.IsNullOrWhiteSpace(s.ServiceName) &&
                          s.ServiceName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrWhiteSpace(s.ServiceDescription) &&
                          s.ServiceDescription.Contains(searchText, StringComparison.OrdinalIgnoreCase)));
                }

                if (!string.IsNullOrWhiteSpace(locationFilter))
                {
                    if (locationFilter.Equals("local", StringComparison.OrdinalIgnoreCase))
                        filtered = filtered.Where(s =>
                            !string.IsNullOrWhiteSpace(s.City) || !string.IsNullOrWhiteSpace(s.Address));
                    else if (locationFilter.Equals("virtual", StringComparison.OrdinalIgnoreCase))
                        filtered = filtered.Where(s =>
                            string.IsNullOrWhiteSpace(s.City) && string.IsNullOrWhiteSpace(s.Address));
                }

                var filteredList = filtered.ToList();

                vm.TotalCount = filteredList.Count;
                vm.TotalPages = Math.Max(1, (int)Math.Ceiling(filteredList.Count / (double)PageSize));
                vm.CurrentPage = Math.Clamp(vm.CurrentPage, 1, vm.TotalPages);

                vm.ServiceCards = filteredList
                    .Skip((vm.CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .Select(s => new ServiceListCardViewModel(s))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading featured services index");
                TempData["ErrorMessage"] = $"Unable to load featured services: {ex.Message}";
            }

            return View("~/Views/Pages/ServiceList/Index.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads a single featured service by its ServiceListID and
        ///          passes a ServiceListDetailViewModel to the Detail view.
        ///          Returns to Index with an error message if the service is not found.
        ///          No authentication required.
        ///          Route: /ServiceList/Detail/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Detail(int id)
        {
            try
            {
                var service = _serviceListManager.GetDetailsForServiceList(id);

                if (service == null || service.ServiceListID == 0)
                {
                    TempData["ErrorMessage"] = "Service not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Pages/ServiceList/Detail.cshtml",
                    new ServiceListDetailViewModel(service));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service detail {Id}", id);
                TempData["ErrorMessage"] = $"Failed to load service: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
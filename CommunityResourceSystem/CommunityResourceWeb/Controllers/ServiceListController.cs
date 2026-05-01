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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
	/// Creator: Emilia Keller
    /// Created: 03/27/2026     
    /// Summary: Controller class for servicelists.
    /// Last Updated By: Cameron BRedberg
    /// Last Updated: 04/10/2026
    /// What Was Changed: Added error messages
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

        // GET: ServiceListController
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get active servicelists w/ filter handling.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Index(string serviceType, string state)
        {
            List<ServiceListVM> serviceLists = new List<ServiceListVM>();

            try
            {
                // 1. All Service Lists
                if (string.IsNullOrEmpty(serviceType))
                {
                    serviceLists = _serviceListManager.GetActiveServiceLists();
                }
                // 2. Virtual Only (@GetLocations = 0)
                else if (serviceType == "Virtual")
                {
                    // Note: You will need to add this method to your Manager and Interface
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters();
                }
                // 3. Filter By State (@GetLocations = 1)
                else if (serviceType == "State")
                {
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(location: true);

                    // Since the SP returns all locations, we filter by the specific state using LINQ
                    if (!string.IsNullOrEmpty(state))
                    {
                        // Assuming your ServiceListVM has a property named USState based on your SP
                        serviceLists = serviceLists.Where(s => s.USState == state).ToList();
                    }
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to load service list"; 
                ViewBag.FriendlyMessage = "Service list not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }

            return View(serviceLists);
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get inactive servicelists w/ filter handling.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult DeactivatedList(string serviceType, string state) // display a list of something.
        {
            
            List<ServiceListVM> serviceLists = new List<ServiceListVM>();

            try
            {
                // 1. All Service Lists
                if (string.IsNullOrEmpty(serviceType))
                {
                    serviceLists = _serviceListManager.GetActiveServiceLists(false);
                }
                // 2. Virtual Only (@GetLocations = 0)
                else if (serviceType == "Virtual")
                {
                    // Note: You will need to add this method to your Manager and Interface
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(false);
                }
                // 3. Filter By State (@GetLocations = 1)
                else if (serviceType == "State")
                {
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(false,location: true);

                    // Since the SP returns all locations, we filter by the specific state using LINQ
                    if (!string.IsNullOrEmpty(state))
                    {
                        // Assuming your ServiceListVM has a property named USState based on your SP
                        serviceLists = serviceLists.Where(s => s.USState == state).ToList();
                    }
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to load service list";
                ViewBag.FriendlyMessage = "Service list not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }

            return View(serviceLists);
        }

        // GET: ServiceListController/Details/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get details of a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Details(int id)
        {
            ServiceListVM serviceList = new ServiceListVM();
            try
            {
                serviceList = _serviceListManager.GetDetailsForServiceList(id);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to load service details";
                return RedirectToAction(nameof(Index));

            }
            return View(serviceList);
        }

        // GET: ServiceListController/Create
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to Create a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Create()
        {
            return View();
        }

        // POST: ServiceListController/Create
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost Method to create a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DataDomain.ServiceListVM serviceListVM)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    _serviceListManager.AddServiceList(serviceListVM);
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    throw new Exception("Invalid Form");
                }
            }
            catch (Exception)
            {
                return View(serviceListVM);
            }
        }

        // GET: ServiceListController/Edit/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to edit a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Edit(int id)
        {            
            try
            {
                
                var serviceList = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceList);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to update service";
                return RedirectToAction(nameof(Index));
            }

            
        }

        // POST: ServiceListController/Edit/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost Method to edit a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DataDomain.ServiceListVM serviceListVM)
        {
            try
            {
                
                serviceListVM.ServiceListID = id;
                if (ModelState.IsValid)
                {
                    _serviceListManager.EditServiceList(serviceListVM.ServiceListID, serviceListVM);
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    return View(serviceListVM);
                }
                    
            }
            catch
            {
                return View(serviceListVM);
            }
        }


        // GET: ServiceListController/Delete/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get method for Deactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Deactivate(int id)
        {
            try
            {
                var serviceListVM = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceListVM);
                
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
            
            
        }

        // POST: ServiceListController/Delete/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost method for Deactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id, IFormCollection collection)
        {
            try
            {
                bool result = _serviceListManager.SetActvationOnServiceList(id);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    ViewBag.ServiceListID = id;
                    ViewBag.Message = "Service List Deactivate Failed";
                    return View("Error");
                }
            }
            catch
            {
                return View();
            }
        }




        // GET: GolfCartController/Deactivate/5 // display the deactivate page
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get method for Reactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Reactivate(int id)
        {
            try
            {
                var serviceListVM = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceListVM);

            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: GolfCartController/Deactivate/5 // process the deactivate request
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost method for Reactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reactivate(int id, IFormCollection collection)
        {
            try
            {
                bool result = _serviceListManager.SetActvationOnServiceList(id,true);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ViewBag.ServiceListID = id;
                    ViewBag.Message = "Service List Reactivate Failed";
                    return View("Error");
                }
            }
            catch
            {
                return View();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads all active featured services, applies optional keyword
        ///          search and local/virtual location filter, then paginates results.
        ///          Implements CRS-SYS-02 Normal Flow. No authentication required.
        ///          Route: /ServiceList  or  /ServiceList/FeaturedServices
        /// Last Updated By: Edward McKeown
        /// Last Updated:    04/30/2026
        /// What Was Changed: Switched from GetActiveServiceLists() (which uses an SP
        ///                   that returns only 5 columns) to two calls of
        ///                   GetActiveServiceListsWithDetailsForFilters() (one for
        ///                   located rows, one for virtual rows) so service cards
        ///                   render with real descriptions, hours, and locations
        ///                   instead of placeholder "No description available" text.
        /// </summary>
        [HttpGet]
        public IActionResult FeaturedServices(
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
                // The lightweight GetActiveServiceLists SP only returns 5 columns and
                // omits ServiceDescription / GeneralAvailability / address fields, which
                // is why the cards previously showed "No description available". The
                // with-details SP populates all card fields, but its two branches each
                // only return a subset (located rows vs virtual rows), so we call both
                // and concatenate.
                var withLocation =
                    _serviceListManager.GetActiveServiceListsWithDetailsForFilters(
                        active: true,
                        location: true);

                var virtualOnly =
                    _serviceListManager.GetActiveServiceListsWithDetailsForFilters(
                        active: true,
                        location: false);

                var all = withLocation
                    .Concat(virtualOnly)
                    .OrderBy(s => s.ServiceName)
                    .ToList();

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
        public IActionResult FeaturedDetail(int id, string searchText, string locationFilter)
        {
            try
            {
                var service = _serviceListManager.GetDetailsForServiceList(id);

                if (service == null || service.ServiceListID == 0)
                {
                    TempData["ErrorMessage"] = "Service not found.";
                    return RedirectToAction(nameof(FeaturedServices));
                }

                return View("~/Views/Pages/ServiceList/Detail.cshtml",
                    new ServiceListDetailViewModel(service)
                    {
                        SearchText = searchText,
                        LocationFilter = locationFilter
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service detail {Id}", id);
                TempData["ErrorMessage"] = $"Failed to load service: {ex.Message}";
                return RedirectToAction(nameof(FeaturedServices));
            }
        }
    }
}

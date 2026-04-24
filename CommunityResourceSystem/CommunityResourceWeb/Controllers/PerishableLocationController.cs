using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-03-31
    /// Summary: Controller for Perishable Locations
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-31
    /// What Was Changed: Inital Creation
    /// </summary>
    public class PerishableLocationController : Controller
    {
        private readonly IPerishableLocationManager _locationManager;
        private readonly IPerishableLocationTypeManager _typeManager;
        private readonly ILogger<PerishableLocationController> _logger;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-31
        /// Summary: Initalizes the interfaces using dependancy injection
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-31
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableLocationController(IPerishableLocationManager locationManager,
                                            IPerishableLocationTypeManager typeManager,
                                            ILogger<PerishableLocationController> logger)
        {
            _locationManager = locationManager;
            _typeManager = typeManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-31
        /// Summary: GET method for the index page. This is a list view of
        ///          perishable locations with filtering options
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-31
        /// What Was Changed: Inital Creation
        /// </summary>
        public ActionResult Index(string storageType, string statusFilter,
                                  string fullFilter, string expirationDateFilter = "descending")
        {
            IEnumerable<PerishableLocationVM> locations = new List<PerishableLocationVM>();

            try
            {
                locations = _locationManager.GetPerishableLocationVMs();
                ViewBag.StorageTypes = locations.Select(l => l.PerishableLocationTypeID).Distinct();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading perishable storage locations");
                TempData["ErrorMessage"] = $"Could not load perishable storage locations: {ex.Message}";
                return RedirectToAction("Error", "Home");
            }

            // Set the filter options
            ViewBag.StorageType = storageType;
            ViewBag.FullFilter = fullFilter;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.ExpirationDateFilter = expirationDateFilter;


            // Apply the storage type filter if needed
            if (!String.IsNullOrWhiteSpace(storageType))
            {
                locations = locations.Where(l => l.PerishableLocationTypeID.Equals(storageType));
            }

            // Apply the storage available filter
            if (expirationDateFilter == "ascending")
            {
                locations = locations.OrderBy(l => l.ExpirationDate).ThenBy(l => l.PerishableLocationTypeID);
            }
            else
            {
                locations = locations.OrderByDescending(l => l.ExpirationDate).ThenBy(l => l.PerishableLocationTypeID);
            }

            // Apply the full filter
            if (fullFilter == "full")
            {
                locations = locations.Where(l => l.IsFull);
            }
            else if (fullFilter == "empty")
            {
                locations = locations.Where(l => !l.IsFull && l.CurrentWeight == 0);
            }

            // Apply the status filter
            if (statusFilter == "active")
            {
                locations = locations.Where(l => l.Active);
            }
            else if (statusFilter == "deactive")
            {
                locations = locations.Where(l => !l.Active);
            }

            return View("~/Views/Pages/PerishableLocation/Index.cshtml", locations);
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 04/24/2026
        /// Summary: GET method for the create page. This is a create view for
        ///          a perishable location
        /// Last Updated By: Camren Munn
        /// Last Updated: 04/24/2026
        /// What Was Changed: Inital Creation
        /// </summary>

        [HttpGet]
        public ActionResult Details(int id)
        {
            try
            {
                var perishableVM = _locationManager.GetPerishableLocationVMbyID(id);

                if (perishableVM == null)
                {
                    _logger.LogWarning("Perishable location with ID {Id} not found.", id);
                    TempData["ErrorMessage"] = "The requested location could not be found.";
                    return RedirectToAction("Index");
                }

                return View("~/Views/Pages/PerishableLocation/Details.cshtml", perishableVM);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading perishable storage location for ID {Id}", id);
                TempData["ErrorMessage"] = "An unexpected error occurred. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: GET method for the create page. This is a create view for
        ///          a perishable location
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Create()
        {
            try
            {
                ViewBag.StorageTypes = _typeManager.GetPerishableLocationTypes();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting perishable location types");
                TempData["ErrorMessage"] = $"Unable to load create a perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Pages/PerishableLocation/Create.cshtml");
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: POST method for the create page. Validates the users input
        ///          then tries to save it to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PerishableLocation perishableLocation)
        {
            try
            {
                ViewBag.StorageTypes = _typeManager.GetPerishableLocationTypes();

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/PerishableLocation/Create.cshtml", perishableLocation);
                }

                int newID = _locationManager.AddPerishableLocation(perishableLocation);
                Console.WriteLine(newID);
                return RedirectToAction(nameof(Details), new { id = newID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating perishable location");
                TempData["ErrorMessage"] = $"Unable to create a perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: GET method for the edit page. This is a edit view for
        ///          perishable location prefill the perishable location with the 
        ///          old perishable location's information
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Edit(int id)
        {
            try
            {
                PerishableLocationVM perishableLocation = _locationManager.GetPerishableLocationVMbyID(id);
                if (perishableLocation == null)
                {
                    return RedirectToAction(nameof(Index));
                }
                Console.WriteLine("GET" + perishableLocation.ExpirationDate);

                ViewBag.StorageTypes = _typeManager.GetPerishableLocationTypes();
                return View("~/Views/Pages/PerishableLocation/Edit.cshtml", perishableLocation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing perishable storage location");
                TempData["ErrorMessage"] = $"Unable to load editing for a perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: POST method for the edit page. Validates the user input
        ///          Then tries to update the perishable location in the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-24
        /// What Was Changed: Removed TempLogs from the modelstate so it can pass validation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PerishableLocationVM perishableLocation)
        {
            perishableLocation.PerishableLocationID = id;
            ModelState.Remove("TempLog");

            try
            {
                ViewBag.StorageTypes = _typeManager.GetPerishableLocationTypes();

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/PerishableLocation/Edit.cshtml", perishableLocation);
                }

                _locationManager.EditPerishableLocation(perishableLocation);

                return RedirectToAction(nameof(Details), new { id = perishableLocation.PerishableLocationID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing perishable storage location");
                TempData["ErrorMessage"] = $"Unable to update a perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: POST method for the edit's page deactivation button
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id)
        {
            try
            {
                //check if there is an item in the storage location
                var location = _locationManager.GetPerishableLocationVMbyID(id);
                if (!String.IsNullOrWhiteSpace(location.PerishableItemTypeID))
                {
                    _logger.LogError("Perishable location tried to deactivate with items inside.");
                    TempData["ErrorMessage"] = $"Can not deactivate storage locations with items still inside them.";
                    return RedirectToAction(nameof(Edit), new { id = id });
                }

                _locationManager.DeactivatePerishableLocation(id);

                TempData["SuccessMessage"] = "Storage location has been deactivated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating an perishable location");
                TempData["ErrorMessage"] = $"Unable to deactivate an perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: POST method for the edit's page reactivation button
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Reactivate(int id)
        {
            try
            {
                _locationManager.ReactivatePerishableLocation(id);

                TempData["SuccessMessage"] = "Storage location has been reactivated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating an perishable location");
                TempData["ErrorMessage"] = $"Unable to reactivate an perishable storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-24
        /// Summary: POST method for logging a temperature reading
        ///          to an existing PerishableLocation from the details page
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult LogTemperature(int id, double temperature)
        {
            try
            {
                string userID = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrWhiteSpace(userID))
                {
                    TempData["ErrorMessage"] = "Could not identify the logged in user.";
                    return RedirectToAction(nameof(Details), new { id = id });
                }

                _locationManager.AddTemperatureLog(id, userID, temperature);

                TempData["SuccessMessage"] = "Temperature logged successfully.";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging temperature for perishable location ID {Id}", id);
                TempData["ErrorMessage"] = $"Unable to log temperature: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id = id });
            }
        }
    }
}

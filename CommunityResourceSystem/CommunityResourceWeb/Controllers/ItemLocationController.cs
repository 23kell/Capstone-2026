using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Compilation;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-03-31
    /// Summary: Controller for Item Locations
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-31
    /// What Was Changed: Inital Creation
    /// </summary>
    [Authorize]
    public class ItemLocationController : Controller
    {
        private readonly IItemLocationManager _locationManager;
        private readonly IItemLocationTypeManager _locationTypeManager;
        private readonly ILogger<ItemLocationController> _logger;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-31
        /// Summary: Initalizes the interfaces using dependancy injection
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-31
        /// What Was Changed: Inital Creation
        /// </summary>
        public ItemLocationController(IItemLocationManager locationManager,
                                      IItemLocationTypeManager locationTypeManager,
                                      ILogger<ItemLocationController> logger)
        {
            _locationManager = locationManager;
            _locationTypeManager = locationTypeManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-31
        /// Summary: GET method for the index page. This is a list view of
        ///          item locations with filtering options
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-31
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        public ActionResult Index(string storageType, string statusFilter,
                                  string fullFilter, string storageAvailable = "descending")
        {
            IEnumerable<ItemLocationVM> locations = new List<ItemLocationVM>();

            try
            {
                locations = _locationManager.GetItemLocationVMs();
                ViewBag.StorageTypes = locations.Select(l => l.ItemLocationTypeID).Distinct();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item storage locations");
                TempData["ErrorMessage"] = $"Could not load storage locations: {ex.Message}";
                return RedirectToAction("Error", "Home");
            }

            // Set the filter options
            ViewBag.StorageType = storageType;
            ViewBag.FullFilter = fullFilter;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.StorageAvailable = storageAvailable;



            // Apply the storage type filter if needed
            if (!String.IsNullOrWhiteSpace(storageType))
            {
                locations = locations.Where(l => l.ItemLocationTypeID.Equals(storageType));
            }

            // Apply the storage available filter
            if (storageAvailable == "ascending")
            {
                locations = locations.OrderBy(l => l.StorageAvailable).ThenBy(l => l.ItemLocationTypeID);
            }
            else
            {
                locations = locations.OrderByDescending(l => l.StorageAvailable).ThenBy(l => l.ItemLocationTypeID);
            }

            // Apply the full filter
            if (fullFilter == "full")
            {
                locations = locations.Where(l => l.IsFull);
            }
            else if (fullFilter == "empty")
            {
                locations = locations.Where(l => !l.IsFull);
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

            return View("~/Views/Pages/ItemLocation/Index.cshtml", locations);
        }


        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-24
        /// Summary: GET method for the details page. Loads a single
        ///          ItemLocationVM by ID and passes it to the view
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public ActionResult Details(int id)
        {
            try
            {
                var itemLocationVM = _locationManager.GetItemLocationVMByID(id);

                if (itemLocationVM == null)
                {
                    _logger.LogWarning("Item location with ID {Id} not found.", id);
                    TempData["ErrorMessage"] = "The requested location could not be found.";
                    return RedirectToAction("Index");
                }

                return View("~/Views/Pages/ItemLocation/Details.cshtml", itemLocationVM);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item storage location for ID {Id}", id);
                TempData["ErrorMessage"] = "An unexpected error occurred. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: GET method for the create page. This is a create view for
        ///          item locations 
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
                ViewBag.StorageTypes = _locationTypeManager.GetItemLocationTypes();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item location types");
                TempData["ErrorMessage"] = $"Unable to load create an item storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Pages/ItemLocation/Create.cshtml");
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
        public ActionResult Create(ItemLocation itemLocation)
        {

            try
            {
                ViewBag.StorageTypes = _locationTypeManager.GetItemLocationTypes();

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/ItemLocation/Create.cshtml", itemLocation);
                }

                int newID = _locationManager.AddItemLocation(itemLocation);
                return RedirectToAction(nameof(Details), new { id = newID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item storage location");
                TempData["ErrorMessage"] = $"Unable to load create an item storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: GET method for the edit page. This is a edit view for
        ///          item location prefill the item location with the 
        ///          old item location's information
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
                ItemLocationVM itemLocation = _locationManager.GetItemLocationVMByID(id);
                if (itemLocation == null)
                {
                    return RedirectToAction(nameof(Index));
                }
                ViewBag.StorageTypes = _locationTypeManager.GetItemLocationTypes();
                return View("~/Views/Pages/ItemLocation/Edit.cshtml", itemLocation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing item storage location");
                TempData["ErrorMessage"] = $"Unable to load editing an item storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: POST method for the edit page. Validates the user input
        ///          Then tries to update the item location in the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ItemLocationVM itemLocation)
        {
            itemLocation.ItemLocationID = id;

            try
            {
                ViewBag.StorageTypes = _locationTypeManager.GetItemLocationTypes();

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/ItemLocation/Edit.cshtml", itemLocation);
                }

                _locationManager.EditItemLocation(itemLocation);

                return RedirectToAction(nameof(Details), new { id = itemLocation.ItemLocationID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing item storage location");
                TempData["ErrorMessage"] = $"Unable to update an item storage location: {ex.Message}";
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
                var location = _locationManager.GetItemLocationVMByID(id);
                if (!String.IsNullOrWhiteSpace(location.ItemID))
                {
                    _logger.LogError("Item location tried to deactivate with items inside.");
                    TempData["ErrorMessage"] = $"Can not deactivate storage locations with items still inside them.";
                    return RedirectToAction(nameof(Edit), new { id = id });
                }

                _locationManager.DeactivateItemLocation(id);
                TempData["SuccessMessage"] = "Storage location has been deactivated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating an item location");
                TempData["ErrorMessage"] = $"Unable to deactivate an item storage location: {ex.Message}";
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
                _locationManager.ReactivateItemLocation(id);

                TempData["SuccessMessage"] = "Storage location has been reactivated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating an item location");
                TempData["ErrorMessage"] = $"Unable to reactivate an item storage location: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

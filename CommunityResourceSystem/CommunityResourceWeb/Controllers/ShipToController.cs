using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    // Creator:        Camren Munn
    // Created:        04/16/2026
    // Summary:        MVC Controller for ShipTo pages. Handles Index (list),
    //                 Details, Create, Edit, and Delete actions.
    //                 Uses IShipToManager and IUserManager from the logic layer.
    //                 Retrieves the current user's ID from ClaimTypes.NameIdentifier
    //                 for address scoping.
    // Last Updated By: Camren Munn
    // Last Updated:    04/16/2026
    // What Was Changed: Initial creation
    public class ShipToController : Controller
    {

        private IShipToManager _shipToManager;
        private ILogger<ShipToController> _logger;

        public ShipToController(IShipToManager shipToManager, 
            ILogger<ShipToController> logger)
        {
            _shipToManager = shipToManager;
            _logger = logger;
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Retrieves all active shipping addresses for the current
        //                 user using their claim-based ID and passes them to the
        //                 Index view. Redirects to Index with an error message in
        //                 TempData if retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // GET: ShipToController
        public ActionResult Index()
        {
            try
            {
                string userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                List<ShipTo> addresses = _shipToManager.GetAllActiveShipToLogs(userID);
                return View(addresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Manage Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to Load Manage Shipping Addresses Page: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Retrieves a single shipping address by its ID and passes
        //                 it to the Details view. Redirects to Index with an error
        //                 message in TempData if the address cannot be found or
        //                 retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // GET: ShipToController/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                ShipTo selectedShipTo = _shipToManager.GetShipToByiD(id);
                return View(selectedShipTo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to Load Shipping Addresses: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Loads the Create form by retrieving the current user's
        //                 claim-based ID and populating a state dropdown in ViewBag
        //                 via FillStateDropDown. Redirects to Index with an error
        //                 message in TempData if the form cannot be loaded.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // GET: ShipToController/Create
        public ActionResult Create()
        {
            try
            {
                string userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                List<string> stateList = FillStateDropDown();
                ViewBag.stateList = new SelectList(stateList);
                ViewBag.userID = userID;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load Items.";
                _logger.LogError(ex, "Error loading Create Shipping Address ");
                TempData["ErrorMessage"] = $"Failed to load Create Shipping Address: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Accepts the submitted Create form, validates the model,
        //                 and calls the manager to persist the new shipping address
        //                 using UserID, StreetAddress, City, State, Zip, and Notes.
        //                 Returns the form view on validation failure or redirects
        //                 to Index with an error message in TempData on exception.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // POST: ShipToController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ShipTo newShipTo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _shipToManager.CreateShipToLog(newShipTo.UserID, newShipTo.StreetAddress, newShipTo.City, newShipTo.State, newShipTo.Zip, newShipTo.Notes);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(newShipTo);

                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Creating Shipping Address ");
                TempData["ErrorMessage"] = $"Failed to Create Shipping Address: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Retrieves an existing shipping address by ID and passes
        //                 it to the Edit view for modification. Redirects to Index
        //                 with an error message in TempData if retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // GET: ShipToController/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                List<string> stateList = FillStateDropDown();
                ViewBag.stateList = new SelectList(stateList);
                ShipTo selectedShipTo = _shipToManager.GetShipToByiD(id);
                return View(selectedShipTo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Edit Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to Load Edit Shipping Addresses: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026s
        // Summary:        Accepts the submitted Edit form, retrieves the current
        //                 shipping address by ID, and calls the manager to apply
        //                 the changes from the updated model. Redirects to Index
        //                 on success or with an error message in TempData on failure.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // POST: ShipToController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ShipTo newShipTo)
        {
            try
            {
                ShipTo selectedShipTo = _shipToManager.GetShipToByiD(id);
                _shipToManager.UpdateShipToLog(selectedShipTo, newShipTo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing Edit Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to execute Edit Shipping Addresses: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Retrieves a shipping address by ID and passes it to the
        //                 Delete confirmation view. Redirects to Index with an error
        //                 message in TempData if the address cannot be found or
        //                 retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // GET: ShipToController/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                ShipTo selectedShipTo = _shipToManager.GetShipToByiD(id);
                return View(selectedShipTo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Delete Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to Load Delete Shipping Addresses: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Accepts the Delete confirmation form, retrieves the target
        //                 shipping address by ID, and calls the manager to deactivate
        //                 it. Redirects to Index on success or with an error message
        //                 in TempData on failure.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        // POST: ShipToController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                ShipTo selectedShipTo = _shipToManager.GetShipToByiD(id);
                _shipToManager.DeactivateShipToLog(selectedShipTo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error proceeding Delete Shipping Addresses Page");
                TempData["ErrorMessage"] = $"Failed to Execute Delete Shipping Addresses: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/16/2026
        // Summary:        Helper method that returns a hardcoded list of all 50 U.S.
        //                 state names for use in the state dropdown on the Create
        //                 and Edit forms.
        // Last Updated By: Camren Munn
        // Last Updated:    04/16/2026
        // What Was Changed: Initial creation
        private List<string> FillStateDropDown()
        {
            List<string> states = new List<string>
                {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California",
                "Colorado", "Connecticut", "Delaware", "Florida", "Georgia",
                "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa",
                "Kansas", "Kentucky", "Louisiana", "Maine", "Maryland",
                "Massachusetts", "Michigan", "Minnesota", "Mississippi", "Missouri",
                "Montana", "Nebraska", "Nevada", "New Hampshire", "New Jersey",
                "New Mexico", "New York", "North Carolina", "North Dakota", "Ohio",
                "Oklahoma", "Oregon", "Pennsylvania", "Rhode Island", "South Carolina",
                "South Dakota", "Tennessee", "Texas", "Utah", "Vermont",
                "Virginia", "Washington", "West Virginia", "Wisconsin", "Wyoming"
                };
            return states;
        }
    }
}
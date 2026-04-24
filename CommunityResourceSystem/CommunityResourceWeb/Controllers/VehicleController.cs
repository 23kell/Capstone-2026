using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DataDomain;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/15/2026
    /// Summary: Handles the requests related to commmunity posts and comments
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class VehicleController : Controller
    {
        IVehicleManager _vehicleManager;

        public VehicleController(IVehicleManager vehicleManager)
        {
            _vehicleManager = vehicleManager;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns the view for a list of vehicles associated with a user
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public ActionResult Index(bool showInactive = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            IEnumerable<Vehicle> vehicles;

            if (showInactive)
            {
                vehicles = _vehicleManager.GetInactiveVehiclesByUserId(userId);
            }
            else
            {
                vehicles = _vehicleManager.GetActiveVehiclesByUserId(userId);
            }

            // Pass the checkbox state to the view
            ViewBag.ShowInactive = showInactive;

            return View(vehicles);
        }

        // GET: VehicleController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/24/2026
        /// Summary: Get request for the post creation form, returns the empty form to the user.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public ActionResult Create()
        {
            return View();
        }


        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Validates the input for the vehicle creation form and attempts to
        ///          add the vehicle to the database
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vehicle vehicle)
        {
            vehicle.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            ModelState.Remove("UserID");

            if (ModelState.IsValid)
            {
                try
                {
                    _vehicleManager.AddVehicle(vehicle);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View(vehicle);
                }
            }
            return View(vehicle);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Get request for the post edit form, returns the populated form to the user.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public ActionResult Edit(int id)
        {
            var vehicle = _vehicleManager.GetVehicleByID(id);
            return View(vehicle);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Handles the post request for editing a vehicle. Validates form data and 
        ///          attempts to add to the database
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Vehicle vehicle)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _vehicleManager.EditVehicle(vehicle);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View(vehicle);
                }
            }
            return View(vehicle);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Handles the post request for deactivating a vehicle
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id, Vehicle vehicle)
        {
            try
            {
                _vehicleManager.RemoveVehicle(vehicle);
                return RedirectToAction(nameof(Index)); // goes back to active list
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Handles the post request for Activating a vehicle
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Activate(int id, Vehicle vehicle)
        {
            try
            {
                _vehicleManager.ActivateVehicle(vehicle);
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }
            catch
            {
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }
        }
    }
}

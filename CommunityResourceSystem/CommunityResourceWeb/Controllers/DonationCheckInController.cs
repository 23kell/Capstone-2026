using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using LogicLayer;
using DataDomain;
using CommunityResourceWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: MVC Controller for Check in Donation feature (UC-GRP-64)
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationCheckInController : Controller
    {
        private readonly IDonationCheckInManager _checkInManager;
        private readonly IDonationManager _donationManager;
        private readonly IItemManager _itemManager;

        public DonationCheckInController()
        {
            _checkInManager = new DonationCheckInManager();
            _donationManager = new DonationManager();
            _itemManager = new ItemManager();
        }

        public DonationCheckInController(IDonationCheckInManager checkInManager, 
            IDonationManager donationManager, IItemManager itemManager)
        {
            _checkInManager = checkInManager;
            _donationManager = donationManager;
            _itemManager = itemManager;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Display list of all donation check-ins
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "DonationCheckIn";
            try
            {
                var checkIns = _checkInManager.GetAllDonationCheckIns();
                return View(checkIns);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error loading donation check-ins: " + ex.Message;
                return View(new List<DonationCheckIn>());
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Display the check-in form
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "DonationCheckIn";
            
            try
            {
                ViewBag.Donations = _donationManager.GetAllDonations();
                ViewBag.Items = _itemManager.GetAllItems();
            }
            catch
            {
                ViewBag.Donations = new List<Donation>();
                ViewBag.Items = new List<Item>();
            }

            var model = new DonationCheckIn
            {
                CheckInDate = DateTime.Now,
                StorageStatus = "Pending",
                ItemQuantity = 1
            };
            
            return View(model);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Process the check-in form submission
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult Create(DonationCheckIn model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string checkInID = "DCI-" + DateTime.Now.Ticks.ToString().Substring(8);
                    
                    string userID = User?.Identity?.Name ?? "SYSTEM";

                    bool result = _checkInManager.AddDonationCheckIn(
                        checkInID,
                        model.DonationID,
                        userID,
                        model.ItemID,
                        model.ItemQuantity,
                        model.Classification,
                        model.Temperature,
                        model.StorageStatus,
                        model.StorageLocation,
                        model.Notes
                    );

                    if (result)
                    {
                        TempData["SuccessMessage"] = "Donation checked in successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to check in donation.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error: " + ex.Message);
                }
            }

            try
            {
                ViewBag.Donations = _donationManager.GetAllDonations();
                ViewBag.Items = _itemManager.GetAllItems();
            }
            catch { }

            return View(model);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Complete the check-in process (log temp + update status + add to inventory)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult Complete(string donationCheckInID, decimal temperature, 
            decimal correctTemperature, string storageStatus, int? itemLocationID)
        {
            try
            {
                string userID = User?.Identity?.Name ?? "SYSTEM";

                bool result = _checkInManager.CompleteDonationCheckIn(
                    donationCheckInID, 
                    userID, 
                    temperature, 
                    correctTemperature, 
                    storageStatus, 
                    itemLocationID);

                if (result)
                {
                    TempData["SuccessMessage"] = "Check-in completed successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to complete check-in.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get check-in details by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Details(string id)
        {
            ViewData["ActivePage"] = "DonationCheckIn";
            try
            {
                var checkIn = _checkInManager.GetDonationCheckInByID(id);
                if (checkIn == null)
                {
                    return NotFound();
                }
                return View(checkIn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update storage status
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult UpdateStatus(string donationCheckInID, string storageStatus)
        {
            try
            {
                bool result = _checkInManager.UpdateStorageStatus(donationCheckInID, storageStatus);
                if (result)
                {
                    TempData["SuccessMessage"] = "Storage status updated!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update status.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Deactivate a check-in record (error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult Deactivate(string donationCheckInID)
        {
            try
            {
                bool result = _checkInManager.DeactivateDonationCheckIn(donationCheckInID);
                if (result)
                {
                    TempData["SuccessMessage"] = "Check-in record deactivated.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to deactivate record.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
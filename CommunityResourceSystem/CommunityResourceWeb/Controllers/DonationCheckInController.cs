using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using LogicLayer;
using DataDomain;
using CommunityResourceWeb.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: MVC Controller for Check in Donation feature (UC-GRP-64)
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Integrated inventory update on check-in completion,
    ///                   filtered donations to Approved+Active only,
    ///                   added auto-population of donation lines,
    ///                   added notification integration on check-in and completion.
    /// </summary>
    public class DonationCheckInController : Controller
    {
        private readonly IDonationCheckInManager _checkInManager;
        private readonly IDonationManager _donationManager;
        private readonly IItemManager _itemManager;
        private readonly INotificationManager _notificationManager;
        private readonly IRoleManager _roleManager;

        public DonationCheckInController()
        {
            _checkInManager = new DonationCheckInManager();
            _donationManager = new DonationManager();
            _itemManager = new ItemManager();
            _notificationManager = new NotificationManager();
            _roleManager = new RoleManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Display list of all donation check-ins
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added inventory status indicator to view data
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
        /// Last Updated: 04/15/2026
        /// What Was Changed: Filtered donations to only show Approved + Active donations,
        ///                   matching WPF behavior for donation selection.
        /// </summary>
        [HttpGet]
        public IActionResult Create(string donationID = null)
        {
            ViewData["ActivePage"] = "DonationCheckIn";
            
            try
            {
                // Filter to only Approved + Active donations (matching WPF)
                var allDonations = _donationManager.GetAllDonations();
                var approvedDonations = allDonations?
                    .Where(d => d.Status == "Approved" && d.Active)
                    .ToList() ?? new List<Donation>();
                ViewBag.Donations = approvedDonations;
                ViewBag.Items = _itemManager.GetAllItems();

                // If a specific donation was selected, auto-load its lines
                if (!string.IsNullOrEmpty(donationID))
                {
                    var donation = _donationManager.GetDonationByDonationID(donationID);
                    if (donation != null)
                    {
                        var donationLines = _donationManager.GetDonationLines(donationID);
                        ViewBag.SelectedDonation = donation;
                        ViewBag.DonationLines = donationLines;
                    }
                }
            }
            catch
            {
                ViewBag.Donations = new List<Donation>();
                ViewBag.Items = new List<Item>();
            }

            var model = new DonationCheckIn
            {
                DonationID = donationID ?? "",
                CheckInDate = DateTime.Now,
                StorageStatus = "Pending",
                ItemQuantity = 1
            };
            
            return View(model);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: AJAX endpoint to load donation lines when a donation is selected.
        ///          Returns JSON with donation info and line items for dynamic form population.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation - mirrors WPF cmbDonation_SelectionChanged
        /// </summary>
        [HttpGet]
        public IActionResult GetDonationLines(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return Json(new { success = false, message = "No donation ID provided." });
                }

                var donation = _donationManager.GetDonationByDonationID(donationID);
                if (donation == null)
                {
                    return Json(new { success = false, message = "Donation not found." });
                }

                var lines = _donationManager.GetDonationLines(donationID);
                var lineData = lines?.Select(l => new
                {
                    donationLineID = l.DonationLineID,
                    donationID = l.DonationID,
                    itemID = l.ItemID,
                    lineDescription = l.LineDescription ?? "Unknown Item",
                    itemQuantity = l.ItemQuantity,
                    perishable = l.Perishable
                }).ToList();

                return Json(new
                {
                    success = true,
                    donation = new
                    {
                        donationID = donation.DonationID,
                        email = donation.Email ?? "Unknown",
                        description = donation.DonationDescription ?? "No description",
                        status = donation.Status
                    },
                    lines = lineData
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error loading donation lines: " + ex.Message });
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Process the check-in form submission
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added notification on successful check-in,
        ///                   improved success message with inventory context.
        /// </summary>
        [HttpPost]
        public IActionResult Create(DonationCheckIn model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string checkInID = "DCI-" + DateTime.Now.Ticks.ToString().Substring(8);
                    
                    string userID = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                                    ?? User?.Identity?.Name 
                                    ?? "SYSTEM";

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
                        TempData["SuccessMessage"] = $"Donation checked in successfully! " +
                            $"Item: {model.ItemID}, Qty: {model.ItemQuantity}. " +
                            $"Use 'Complete' to finalize and add to inventory.";
                        TempData["LastCheckInID"] = checkInID;
                        TempData["LastDonationID"] = model.DonationID;
                        
                        // Notify admins/managers about the new check-in
                        NotifyAdminsAndManagers(
                            "Donation Checked In",
                            $"Donation {model.DonationID} has been checked in. " +
                            $"Item: {model.ItemID}, Qty: {model.ItemQuantity}. " +
                            $"Awaiting completion to add to inventory."
                        );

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
                var allDonations = _donationManager.GetAllDonations();
                ViewBag.Donations = allDonations?
                    .Where(d => d.Status == "Approved" && d.Active)
                    .ToList() ?? new List<Donation>();
                ViewBag.Items = _itemManager.GetAllItems();
            }
            catch { }

            return View(model);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Batch check-in of multiple donation line items at once.
        ///          Mirrors the WPF btnCheckIn_Click flow that processes all selected lines.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult BatchCheckIn(string donationID, string classification,
            decimal? temperature, string storageStatus, string storageLocation, string notes,
            string[] itemIDs, int[] quantities, string[] lineDescriptions, bool[] perishableFlags)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    TempData["ErrorMessage"] = "Please select a donation.";
                    return RedirectToAction(nameof(Create));
                }

                if (itemIDs == null || itemIDs.Length == 0)
                {
                    TempData["ErrorMessage"] = "No items selected for check-in.";
                    return RedirectToAction(nameof(Create), new { donationID });
                }

                string userID = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                                ?? User?.Identity?.Name 
                                ?? "SYSTEM";

                int checkedInCount = 0;
                var checkedInItems = new List<string>();

                for (int i = 0; i < itemIDs.Length; i++)
                {
                    int qty = (quantities != null && i < quantities.Length) ? quantities[i] : 1;
                    if (qty <= 0) continue;

                    string itemID = itemIDs[i];
                    string lineDesc = (lineDescriptions != null && i < lineDescriptions.Length) 
                        ? lineDescriptions[i] : itemID;
                    bool isPerishable = (perishableFlags != null && i < perishableFlags.Length) 
                        ? perishableFlags[i] : false;

                    string checkInID = "DCI-" + DateTime.Now.Ticks.ToString().Substring(8) + "-" + i;

                    bool result = _checkInManager.AddDonationCheckIn(
                        checkInID,
                        donationID,
                        userID,
                        itemID,
                        qty,
                        classification ?? "General",
                        isPerishable ? temperature : null,
                        storageStatus ?? "Pending",
                        storageLocation,
                        notes
                    );

                    if (result)
                    {
                        checkedInCount++;
                        checkedInItems.Add($"{lineDesc} (x{qty})");
                    }
                }

                if (checkedInCount > 0)
                {
                    TempData["SuccessMessage"] = $"Successfully checked in {checkedInCount} item(s) from donation {donationID}. " +
                        $"Items: {string.Join(", ", checkedInItems)}. " +
                        $"Click 'Complete' on each record to finalize and add to inventory.";
                    TempData["LastDonationID"] = donationID;
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers(
                        "Batch Donation Check-In",
                        $"Donation {donationID}: {checkedInCount} item(s) checked in. " +
                        $"Items: {string.Join(", ", checkedInItems)}. Awaiting completion."
                    );
                }
                else
                {
                    TempData["ErrorMessage"] = "No items were checked in. Please verify quantities.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error during batch check-in: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Complete the check-in process (log temp + update status + add to inventory)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Integrated inventory update feedback,
        ///                   added notification with inventory details,
        ///                   shows item name and quantity added to inventory in success message.
        /// </summary>
        [HttpPost]
        public IActionResult Complete(string donationCheckInID, decimal temperature, 
            decimal correctTemperature, string storageStatus, int? itemLocationID)
        {
            try
            {
                string userID = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                                ?? User?.Identity?.Name 
                                ?? "SYSTEM";

                // Get check-in details before completing (for success message)
                var checkIn = _checkInManager.GetDonationCheckInByID(donationCheckInID);
                string itemName = checkIn?.ItemID ?? "Unknown";
                int itemQty = checkIn?.ItemQuantity ?? 0;

                bool result = _checkInManager.CompleteDonationCheckIn(
                    donationCheckInID, 
                    userID, 
                    temperature, 
                    correctTemperature, 
                    storageStatus, 
                    itemLocationID);

                if (result)
                {
                    TempData["SuccessMessage"] = $"Check-in completed and added to inventory! " +
                        $"Item: {itemName}, Qty: {itemQty} added to inventory. " +
                        $"Temperature: {temperature}°F, Storage: {storageStatus}.";
                    
                    // Notify admins/managers about inventory addition
                    NotifyAdminsAndManagers(
                        "Inventory Updated from Donation",
                        $"Check-in {donationCheckInID} completed. " +
                        $"Item '{itemName}' (Qty: {itemQty}) has been added to inventory. " +
                        $"Temperature: {temperature}°F, Storage Status: {storageStatus}."
                    );
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to complete check-in. The item may not exist in inventory yet.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error completing check-in: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Complete all pending check-ins for a donation at once.
        ///          Mirrors WPF btnComplete_Click which completes all check-ins for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult CompleteAll(string donationID, decimal? temperature, string storageLocation)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    TempData["ErrorMessage"] = "Donation ID is required.";
                    return RedirectToAction(nameof(Index));
                }

                if (string.IsNullOrWhiteSpace(storageLocation))
                {
                    TempData["ErrorMessage"] = "Please specify a storage location before completing.";
                    return RedirectToAction(nameof(Index));
                }

                string userID = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                                ?? User?.Identity?.Name 
                                ?? "SYSTEM";

                decimal temp = temperature ?? 72.0m;
                decimal correctTemperature = 40.0m;
                string storageStatus = "In Storage";

                var checkIns = _checkInManager.GetDonationCheckInsByDonationID(donationID);
                if (checkIns == null || checkIns.Count == 0)
                {
                    TempData["ErrorMessage"] = "No check-in records found for this donation.";
                    return RedirectToAction(nameof(Index));
                }

                int completedCount = 0;
                var completedItems = new List<string>();

                foreach (var checkIn in checkIns.Where(c => c.Active && c.StorageStatus == "Pending"))
                {
                    bool result = _checkInManager.CompleteDonationCheckIn(
                        checkIn.DonationCheckInID,
                        userID,
                        temp,
                        correctTemperature,
                        storageStatus,
                        null
                    );

                    if (result)
                    {
                        completedCount++;
                        completedItems.Add($"{checkIn.ItemID} (x{checkIn.ItemQuantity})");
                    }
                }

                if (completedCount > 0)
                {
                    TempData["SuccessMessage"] = $"Check-in completed! " +
                        $"{completedCount} item(s) added to inventory. " +
                        $"Items: {string.Join(", ", completedItems)}. " +
                        $"Temperature: {temp}°F, Storage: {storageStatus}, Location: {storageLocation}.";
                    
                    // Notify admins/managers about inventory additions
                    NotifyAdminsAndManagers(
                        "Batch Inventory Update from Donation",
                        $"Donation {donationID}: {completedCount} item(s) completed and added to inventory. " +
                        $"Items: {string.Join(", ", completedItems)}. Location: {storageLocation}."
                    );
                }
                else
                {
                    TempData["ErrorMessage"] = "No items were completed. They may have already been processed.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error completing check-ins: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get check-in details by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added inventory item info to detail view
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

                // Try to load the inventory item info for display
                if (!string.IsNullOrEmpty(checkIn.ItemID))
                {
                    try
                    {
                        var item = _itemManager.GetItemByID(checkIn.ItemID);
                        if (item != null)
                        {
                            ViewBag.InventoryItem = item;
                            ViewBag.CurrentQtyOnHand = item.QtyOnHand;
                        }
                    }
                    catch { }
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

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Notifies all admins and managers about an action.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation - copied from DonationController pattern
        /// </summary>
        private void NotifyAdminsAndManagers(string title, string message)
        {
            try
            {
                if (_notificationManager == null || _roleManager == null) return;

                var adminUsers = _roleManager.GetUsersByRole("Administrator");
                var managerUsers = _roleManager.GetUsersByRole("Manager");
                
                var allNotifyUsers = (adminUsers ?? new List<DataDomain.User>())
                    .Concat(managerUsers ?? new List<DataDomain.User>())
                    .Select(u => u.UserID)
                    .Distinct();
                
                foreach (var userId in allNotifyUsers)
                {
                    _notificationManager.CreateCustomNotification(userId, title, message, "DonationCheckIn");
                }
            }
            catch { }
        }
    }
}
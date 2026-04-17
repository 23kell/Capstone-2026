using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using LogicLayer;
using DataDomain;
using Microsoft.AspNetCore.Authorization;
using CommunityResourceWeb.Models;
using CommunityResourceWeb.Extensions;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: Enhanced controller for managing donations in the web interface.
    ///          Handles viewing, creating, pausing, rescheduling, and managing donations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/04/2026
    /// What Was Changed: Migrated enhanced features (deactivation, pause/resume GET views,
    ///                   proper ClaimTypes auth, notification integration) to destination repo.
    ///                   Adapted to use existing DonationCreateViewModel name in destination.
    /// </summary>
    [Authorize]
    public class DonationController : Controller
    {
        private readonly IDonationManager _donationManager;
        private readonly INotificationManager _notificationManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IRoleManager _roleManager;
        private readonly IDonationDropOffTimeManager _dropOffTimeManager;

        /// <summary>
        /// Constructor for DonationController with dependency injection.
        /// </summary>
        public DonationController(IDonationManager donationManager, 
                                INotificationManager notificationManager,
                                IServiceProviderManager serviceProviderManager,
                                IRoleManager roleManager,
                                IDonationDropOffTimeManager dropOffTimeManager)
        {
            _donationManager = donationManager;
            _notificationManager = notificationManager;
            _serviceProviderManager = serviceProviderManager;
            _roleManager = roleManager;
            _dropOffTimeManager = dropOffTimeManager;
        }

        /// <summary>
        /// Displays the list of donations for the current user.
        /// </summary>
        public IActionResult Index()
        {
            try
            {
                ViewData["ActivePage"] = "Donations";
                var userId = GetCurrentUserId();
                var donations = _donationManager.GetDonationsByUser(userId);
                return View(donations);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to retrieve donations. Please try again.";
                return View(new List<Donation>());
            }
        }

        /// <summary>
        /// Creator: Yahya Halim (implemented by Antigravity)
        /// Created: 04/17/2026
        /// Summary: Displays the list of donation drop-off appointments for the current user.
        /// </summary>
        public IActionResult DropOffTimes()
        {
            try
            {
                ViewData["ActivePage"] = "DropOffTimes";
                var userId = GetCurrentUserId();
                var appointments = _dropOffTimeManager.GetDropOffTimesByUser(userId);
                return View(appointments);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to retrieve drop-off appointments. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Displays details for a specific donation.
        /// </summary>
        public IActionResult Details(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                ViewData["ActivePage"] = "Donations";
                var userId = GetCurrentUserId();
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    return NotFound();
                }

                // Security check: ensure user can only view their own donations
                if (donation.UserID != userId && !User.IsInRole("Manager") && !User.IsInRole("Admin"))
                {
                    return Forbid();
                }

                var donationLines = _donationManager.GetDonationLines(id);
                var viewModel = new DonationDetailViewModel
                {
                    Donation = donation,
                    DonationLines = donationLines,
                    CanReschedule = (donation.Status == "Pending" || donation.Status == "Approved") && donation.DonationDate >= DateTime.Today,
                    CanPause = donation.Status == "Pending" || donation.Status == "Approved",
                    CanResume = donation.Status == "Paused"
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to retrieve donation details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Displays the form to create a new donation.
        /// </summary>
        [HttpGet]
        public IActionResult Create(string? providerID = null)
        {
            try
            {
                ViewData["ActivePage"] = "Donations";
                ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                
                try
                {
                    var itemManager = new ItemManager();
                    var items = itemManager.GetAllItems();
                    ViewData["AcceptedItems"] = items;
                }
                catch
                {
                    ViewData["AcceptedItems"] = new List<DataDomain.Item>();
                }
                
                var viewModel = new DonationCreateViewModel
                {
                    HandoffType = "Drop-off"
                };
                if (!string.IsNullOrEmpty(providerID))
                {
                    viewModel.ProviderID = providerID;
                }
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load donation form. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Processes the creation of a new donation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DonationCreateViewModel viewModel)
        {
            // Handle POST
            if (Request.Method == "POST")
            {
                var userId = GetCurrentUserId();
                var userEmail = GetUserEmail();

                string itemID = null;
                string itemName = "";

                // Handle item selection (like WPF)
                if (viewModel.SelectedItemID == "OTHER")
                {
                    itemName = string.IsNullOrWhiteSpace(viewModel.OtherItemName) ? "Unknown Item" : viewModel.OtherItemName;
                    itemID = null;
                }
                else if (!string.IsNullOrEmpty(viewModel.SelectedItemID))
                {
                    itemID = viewModel.SelectedItemID;
                    itemName = viewModel.SelectedItemID;
                }
                else
                {
                    // No selection - use Other as default
                    itemName = string.IsNullOrWhiteSpace(viewModel.OtherItemName) ? "Unknown Item" : viewModel.OtherItemName;
                    itemID = null;
                }

                try
                {
                    // Generate description like WPF
                    string displayType = viewModel.HandoffType == "Drop-off" ? "Delivery" : "Pickup";
                    string description = $"{viewModel.Quantity} {itemName} scheduled for {displayType}";
                    if (!string.IsNullOrEmpty(viewModel.Notes))
                    {
                        description += $"\nNotes: {viewModel.Notes}";
                    }

                    // Override Provider if Area of Greatest Need is checked
                    if (viewModel.IsAreaOfGreatestNeed)
                    {
                        viewModel.ProviderID = "47474747-4747-4747-4747-474747474747";
                    }

                    // Create donation header using AddDonationV2 like WPF
                    var donationId = _donationManager.AddDonationV2(userId, userEmail, description, DateTime.Now, viewModel.ProviderID ?? "", viewModel.HandoffType);

                    // If "Other" was selected, create new item
                    if (viewModel.SelectedItemID == "OTHER" && !string.IsNullOrWhiteSpace(viewModel.OtherItemName))
                    {
                        try
                        {
                            var newItem = new Item
                            {
                                ItemID = viewModel.OtherItemName,
                                ItemTypeID = "General",
                                Weight = 0,
                                IsFragile = false,
                                QtyOnHand = 0,
                                QtyReserved = 0,
                                IsActive = true
                            };
                            new ItemManager().AddNewItem(newItem);
                        }
                        catch { }
                    }

                    // Create donation line with ItemID
                    var donationLine = new DonationLine
                    {
                        DonationID = donationId,
                        ItemID = itemID,
                        ItemQuantity = viewModel.Quantity,
                        LineDescription = itemName,
                        Perishable = viewModel.IsPerishable
                    };
                    _donationManager.AddDonationLine(donationLine);

                    // Auto-approve the donation which will automatically map its items to the accepted list
                    _donationManager.ApproveDonation(donationId);

                    try
                    {
                        _notificationManager.CreateDonationConfirmationNotification(donationId);
                    }
                    catch { }

                    TempData["SuccessMessage"] = "Donation created successfully!";
                    return RedirectToAction(nameof(Receipt), new { id = donationId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error creating donation: " + ex.Message);
                }
            }

            // GET - load the form
            try
            {
                ViewData["ActivePage"] = "Donations";
                ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                try
                {
                    ViewData["AcceptedItems"] = new ItemManager().GetAllItems();
                }
                catch
                {
                    ViewData["AcceptedItems"] = new List<DataDomain.Item>();
                }
            }
            catch { }

            return View(new DonationCreateViewModel { HandoffType = "Drop-off" });
        }

        /// <summary>
        /// Gets the current user ID from claims.
        /// </summary>
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "11111111-1111-1111-1111-111111111111";
        }

        /// <summary>
        /// Gets the current user email from claims.
        /// </summary>
        private string GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "John.S@CommunityResource.com";
        }

        /// <summary>
        /// Notifies all admins and managers about an action.
        /// </summary>
        private void NotifyAdminsAndManagers(string title, string message)
        {
            try
            {
                var adminUsers = _roleManager.GetUsersByRole("Administrator");
                var managerUsers = _roleManager.GetUsersByRole("Manager");
                
                var allNotifyUsers = (adminUsers ?? new List<DataDomain.User>())
                    .Concat(managerUsers ?? new List<DataDomain.User>())
                    .Select(u => u.UserID)
                    .Distinct();
                
                foreach (var userId in allNotifyUsers)
                {
                    _notificationManager.CreateCustomNotification(userId, title, message, "Donation");
                }
            }
            catch { }
        }

        /// <summary>
        /// Displays the reschedule form for a donation.
        /// </summary>
        [HttpGet]
        public IActionResult Reschedule(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                ViewData["ActivePage"] = "Donations";
                var userId = GetCurrentUserId();
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    return NotFound();
                }

                // Security check
                if (donation.UserID != userId && !User.IsInRole("Manager"))
                {
                    return Forbid();
                }

                // Check if donation can be rescheduled
                if (donation.Status != "Pending" && donation.Status != "Approved")
                {
                    TempData["ErrorMessage"] = "This donation cannot be rescheduled.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var viewModel = new RescheduleDonationViewModel
                {
                    DonationID = donation.DonationID,
                    CurrentDonationDate = donation.DonationDate,
                    Description = donation.DonationDescription,
                    NewDonationDate = DateTime.Today.AddDays(1)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load reschedule form. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        /// <summary>
        /// Processes the reschedule request for a donation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reschedule(RescheduleDonationViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = _donationManager.RescheduleDonation(viewModel.DonationID, userId, viewModel.NewDonationDate, viewModel.Reason);
                
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Rescheduled", $"Donation {viewModel.DonationID} has been rescheduled to {viewModel.NewDonationDate:yyyy-MM-dd}.");
                    
                    return RedirectToAction(nameof(Details), new { id = viewModel.DonationID });
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                    return View(viewModel);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to reschedule donation. Please try again.");
                return View(viewModel);
            }
        }

        /// <summary>
        /// Displays the pause donation page.
        /// </summary>
        [HttpGet]
        public IActionResult Pause(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["ActivePage"] = "Donations";
            
            try
            {
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    TempData["ErrorMessage"] = "Donation not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Check if user owns this donation
                var userId = GetCurrentUserId();
                if (donation.UserID != userId)
                {
                    TempData["ErrorMessage"] = "You can only pause your own donations.";
                    return RedirectToAction(nameof(Index));
                }

                // Check if donation can be paused
                if (donation.Status != "Pending" && donation.Status != "Approved")
                {
                    TempData["ErrorMessage"] = "This donation cannot be paused in its current status.";
                    return RedirectToAction(nameof(Index));
                }

                return View(donation);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading donation: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Pauses a donation (form submission).
        /// </summary>
        [HttpPost]
        public IActionResult Pause(string donationID, string? reason = null)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    TempData["ErrorMessage"] = "Donation ID is required.";
                    return RedirectToAction(nameof(Index));
                }

                var donation = _donationManager.GetDonationByDonationID(donationID);
                var userId = GetCurrentUserId();
                var result = _donationManager.PauseDonation(donationID, userId, reason);
                
                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Donation successfully paused. You can resume it at any time.";
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Paused", $"Donation {donationID} has been paused by the donor.");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to pause donation. Please try again. Error: " + ex.Message;
            }
            
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays the resume donation page.
        /// </summary>
        [HttpGet]
        public IActionResult Resume(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["ActivePage"] = "Donations";
            
            try
            {
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    TempData["ErrorMessage"] = "Donation not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Check if user owns this donation
                var userId = GetCurrentUserId();
                if (donation.UserID != userId)
                {
                    TempData["ErrorMessage"] = "You can only resume your own donations.";
                    return RedirectToAction(nameof(Index));
                }

                // Check if donation can be resumed
                if (donation.Status != "Paused")
                {
                    TempData["ErrorMessage"] = "This donation cannot be resumed in its current status.";
                    return RedirectToAction(nameof(Index));
                }

                return View(donation);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading donation: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Resumes a paused donation (form submission).
        /// </summary>
        [HttpPost]
        public IActionResult Resume(string donationID, string? reason = null)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    TempData["ErrorMessage"] = "Donation ID is required.";
                    return RedirectToAction(nameof(Index));
                }

                var userId = GetCurrentUserId();
                var result = _donationManager.ResumeDonation(donationID, userId, reason);
                
                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Donation successfully resumed and is now active.";
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Resumed", $"Donation {donationID} has been resumed by the donor.");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to resume donation. Please try again. Error: " + ex.Message;
            }
            
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Receipt(string id)
        {
            ViewData["ActivePage"] = "Donations";
            var receipt = _donationManager.GetDonationReceiptByDonationID(id);
            if (receipt == null)
            {
                TempData["InfoMessage"] = "Receipt is not yet available for this donation.";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            return View(receipt);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            ViewData["ActivePage"] = "Donations";

            var donation = _donationManager.GetDonationByDonationID(id);
            if (donation == null) return NotFound();

            var lines = _donationManager.GetDonationLines(id);
            var firstLine = lines?.FirstOrDefault();

            try
            {
                var itemManager = new ItemManager();
                var items = itemManager.GetAllItems();
                ViewData["AcceptedItems"] = items;
            }
            catch
            {
                ViewData["AcceptedItems"] = new List<DataDomain.Item>();
            }

            var model = new DonationEditViewModel
            {
                DonationID = id,
                Email = donation.Email,
                SelectedItemID = firstLine?.ItemID ?? "",
                OtherItemName = firstLine?.LineDescription ?? "",
                Quantity = firstLine?.ItemQuantity ?? 1,
                HandoffType = donation.HandoffType,
                IsPerishable = firstLine?.Perishable ?? false,
                CurrentStatus = donation.Status,
                OriginalDescription = donation.DonationDescription,
                Notes = donation.Notes
            };

            if (!string.IsNullOrEmpty(firstLine?.ItemID))
            {
                model.SelectedItemID = firstLine.ItemID;
                model.OtherItemName = "";
            }
            else if (!string.IsNullOrEmpty(firstLine?.LineDescription))
            {
                model.SelectedItemID = "OTHER";
                model.OtherItemName = firstLine.LineDescription;
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(DonationEditViewModel model)
        {
            // Handle POST
            if (Request.Method == "POST")
            {
                try
                {
                    // Get existing donation
                    var existingDonation = _donationManager.GetDonationByDonationID(model.DonationID);
                    if (existingDonation == null) return NotFound();

                    string ownerId = existingDonation.UserID;
                    string itemID = null;
                    string itemName = "";

                    // Handle item selection
                    if (model.SelectedItemID == "OTHER")
                    {
                        itemName = string.IsNullOrWhiteSpace(model.OtherItemName) ? existingDonation.DonationDescription : model.OtherItemName;
                        itemID = null;
                    }
                    else if (!string.IsNullOrEmpty(model.SelectedItemID))
                    {
                        itemID = model.SelectedItemID;
                        itemName = model.SelectedItemID;
                    }
                    else
                    {
                        itemName = existingDonation.DonationDescription;
                    }

                    // Generate new description
                    string displayType = model.HandoffType == "Drop-off" ? "Delivery" : "Pickup";
                    string newDescription = $"{model.Quantity} {itemName} scheduled for {displayType}";
                    if (!string.IsNullOrEmpty(model.Notes))
                    {
                        newDescription += $"\nNotes: {model.Notes}";
                    }

                    // Edit donation header
                    _donationManager.EditDonation(model.DonationID, model.Email ?? "", ownerId, model.OriginalDescription ?? "", newDescription);

                    // Edit donation line
                    var lines = _donationManager.GetDonationLines(model.DonationID);
                    if (lines != null && lines.Any())
                    {
                        var oldLine = lines.First();
                        var newLine = new DonationLine
                        {
                            DonationID = model.DonationID,
                            ItemID = itemID,
                            ItemQuantity = model.Quantity,
                            LineDescription = itemName,
                            Perishable = model.IsPerishable
                        };
                        _donationManager.EditDonationLine(oldLine, newLine);
                    }

                    try
                    {
                        _notificationManager.CreateCustomNotification(ownerId, "Donation Updated", $"Your donation ({model.DonationID}) has been successfully updated.", "Donation");
                    }
                    catch { }

                    TempData["SuccessMessage"] = "Donation updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = model.DonationID });
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error updating donation: " + ex.Message;
                }
            }

            // GET - reload items
            try
            {
                ViewData["AcceptedItems"] = new ItemManager().GetAllItems();
            }
            catch
            {
                ViewData["AcceptedItems"] = new List<DataDomain.Item>();
            }

            return View(model);
        }

        /// <summary>
        /// Marks a donation as completed.
        /// </summary>
        [HttpPost]
        public IActionResult Complete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["ErrorMessage"] = "Donation ID is required.";
                    return RedirectToAction(nameof(Index));
                }

                var donation = _donationManager.GetDonationByDonationID(id);
                var success = _donationManager.CompleteDonation(id);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Thank you! Your donation has been marked as completed.";
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Completed", $"Donation {id} has been marked as completed by the donor.");
                }
                else
                {
                    TempData["ErrorMessage"] = "Could not update donation status.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error completing donation: " + ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = id });
        }

        // --- MANAGEMENT FEATURES ---

        [HttpGet]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        public IActionResult Approval()
        {
            ViewData["ActivePage"] = "DonationApproval";
            
            var viewModel = new DonationApprovalViewModel
            {
                PendingDonations = _donationManager.GetPendingDonations() ?? new List<Donation>(),
                PausedDonations = _donationManager.GetDonationsByStatus("Paused") ?? new List<Donation>(),
                RescheduledDonations = _donationManager.GetDonationsByStatus("Rescheduled") ?? new List<Donation>(),
                DeactivationRequests = _donationManager.GetAllDeactivationRequests() ?? new List<DeactivationRequestDetail>()
            };
            
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        public IActionResult Approve(string id)
        {
            try
            {
                var donation = _donationManager.GetDonationByDonationID(id);
                if (_donationManager.ApproveDonation(id))
                {
                    TempData["SuccessMessage"] = "Donation " + id + " approved successfully.";
                    
                    // Notify user
                    if (donation != null && !string.IsNullOrEmpty(donation.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            donation.UserID,
                            "Donation Approved",
                            $"Your donation ({id}) has been approved. You can now proceed with delivery.",
                            "Donation"
                        );
                    }
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Approved", $"Donation {id} has been approved.");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to approve donation " + id + ".";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error approving donation: " + ex.Message;
            }
            return RedirectToAction(nameof(Approval));
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        public IActionResult Decline(string id)
        {
            try
            {
                var donation = _donationManager.GetDonationByDonationID(id);
                if (_donationManager.DeclineDonation(id))
                {
                    TempData["SuccessMessage"] = "Donation " + id + " declined.";
                    
                    // Notify user
                    if (donation != null && !string.IsNullOrEmpty(donation.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            donation.UserID,
                            "Donation Declined",
                            $"Your donation ({id}) has been declined. Please contact us for more information.",
                            "Donation"
                        );
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to decline donation " + id + ".";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error declining donation: " + ex.Message;
            }
            return RedirectToAction(nameof(Approval));
        }

        [HttpPost]
        public IActionResult ApproveDeactivation(string id)
        {
            try
            {
                var requests = _donationManager.GetAllDeactivationRequests();
                var deactivationRequest = requests?.FirstOrDefault(r => r.DeactivationRequestID == id);
                
                var result = _donationManager.AdminApproveDeactivation(id, GetCurrentUserId(), "Approved via Donation Approval page");
                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Deactivation request approved successfully.";
                    
                    // Notify user
                    if (deactivationRequest != null && !string.IsNullOrEmpty(deactivationRequest.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            deactivationRequest.UserID,
                            "Deactivation Request Approved",
                            $"Your deactivation request for donation ({id}) has been approved. The donation is now inactive.",
                            "Donation"
                        );
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error approving deactivation request: " + ex.Message;
            }
            return RedirectToAction(nameof(Approval));
        }

        [HttpPost]
        public IActionResult RejectDeactivation(string id)
        {
            try
            {
                var requests = _donationManager.GetAllDeactivationRequests();
                var deactivationRequest = requests?.FirstOrDefault(r => r.DeactivationRequestID == id);
                
                var result = _donationManager.AdminRejectDeactivation(id, GetCurrentUserId(), "Rejected via Donation Approval page");
                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Deactivation request rejected successfully.";
                    
                    // Notify user
                    if (deactivationRequest != null && !string.IsNullOrEmpty(deactivationRequest.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            deactivationRequest.UserID,
                            "Deactivation Request Rejected",
                            $"Your deactivation request for donation ({id}) has been rejected. Your donation remains active.",
                            "Donation"
                        );
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error rejecting deactivation request: " + ex.Message;
            }
            return RedirectToAction(nameof(Approval));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Displays page for users to request donation deactivation.
        /// </summary>
        [HttpGet]
        public IActionResult RequestDeactivation()
        {
            try
            {
                ViewData["ActivePage"] = "RequestDeactivation";
                var userId = GetCurrentUserId();
                var userDonations = _donationManager.GetDonationsByUser(userId);
                
                // Filter only active donations for deactivation
                var activeDonations = userDonations.Where(d => d.Active).ToList();
                
                // Create SelectList for dropdown
                ViewBag.UserDonations = activeDonations.Select(d => new SelectListItem
                {
                    Value = d.DonationID,
                    Text = $"{d.DonationID} - {d.DonationDescription?.Truncate(50)} ({d.DonationDate:yyyy-MM-dd})"
                }).ToList();
                
                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading deactivation request form: " + ex.Message;
                return View();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Processes a user's donation deactivation request.
        /// </summary>
        [HttpPost]
        public IActionResult SubmitDeactivationRequest(DeactivationRequestViewModel request)
        {
            try
            {
                var userId = GetCurrentUserId();
                
                // Validate that the donation belongs to the user
                var donation = _donationManager.GetDonationByDonationID(request.DonationID);
                if (donation == null || donation.UserID != userId)
                {
                    TempData["ErrorMessage"] = "Invalid donation or you don't have permission to deactivate it.";
                    return RedirectToAction(nameof(RequestDeactivation));
                }

                // Generate unique request ID
                var deactivationRequestID = "DR-" + DateTime.Now.Ticks;

                var result = _donationManager.RequestDonationDeactivation(
                    deactivationRequestID,
                    request.DonationID,
                    userId,
                    request.RequestReason ?? "No reason provided"
                );

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Deactivation request submitted successfully. You will be notified when an admin processes your request.";
                    
                    // Notify admins/managers
                    NotifyAdminsAndManagers("New Deactivation Request", $"A new deactivation request for donation {request.DonationID} has been submitted and is waiting for approval.");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }

                return RedirectToAction(nameof(RequestDeactivation));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error submitting deactivation request: " + ex.Message;
                return RedirectToAction(nameof(RequestDeactivation));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Displays page for users to view their deactivation request status.
        /// </summary>
        [HttpGet]
        public IActionResult DeactivationStatus()
        {
            try
            {
                ViewData["ActivePage"] = "DeactivationStatus";
                var userId = GetCurrentUserId();
                var userRequests = _donationManager.GetUserDeactivationRequests(userId);
                
                return View(userRequests);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading deactivation status: " + ex.Message;
                return View();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin page for managing donation deactivation requests.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Admin")]
        public IActionResult AdminDeactivationManagement()
        {
            try
            {
                ViewData["ActivePage"] = "AdminDeactivationManagement";
                var pendingRequests = _donationManager.GetPendingDeactivationRequests();
                
                return View(pendingRequests);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading admin deactivation management: " + ex.Message;
                return View();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin approves a deactivation request.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator,Admin")]
        public IActionResult AdminApproveDeactivation(string deactivationRequestID, string adminNotes)
        {
            try
            {
                var result = _donationManager.AdminApproveDeactivation(deactivationRequestID, GetCurrentUserId(), adminNotes);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Deactivation request approved and processed successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }

                return RedirectToAction(nameof(AdminDeactivationManagement));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error approving deactivation request: " + ex.Message;
                return RedirectToAction(nameof(AdminDeactivationManagement));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin rejects a deactivation request.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator,Admin")]
        public IActionResult AdminRejectDeactivation(string deactivationRequestID, string adminNotes)
        {
            try
            {
                var result = _donationManager.AdminRejectDeactivation(deactivationRequestID, GetCurrentUserId(), adminNotes);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Deactivation request rejected successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                }

                return RedirectToAction(nameof(AdminDeactivationManagement));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error rejecting deactivation request: " + ex.Message;
                return RedirectToAction(nameof(AdminDeactivationManagement));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin page for viewing all deactivation requests.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Admin")]
        public IActionResult AdminAllDeactivationRequests()
        {
            try
            {
                ViewData["ActivePage"] = "AdminAllDeactivationRequests";
                var allRequests = _donationManager.GetAllDeactivationRequests();
                
                return View(allRequests);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading all deactivation requests: " + ex.Message;
                return View();
            }
        }

        
    }
}
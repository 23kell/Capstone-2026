using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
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
    /// Last Updated: 03/14/2026
    /// What Was Changed: Enhanced with proper authentication, new view models, and pause/reschedule functionality
    /// </summary>
    [Authorize]
    public class DonationController : Controller
    {
        private readonly IDonationManager _donationManager;
        private readonly INotificationManager _notificationManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IRoleManager _roleManager;

        /// <summary>
        /// Constructor for DonationController with dependency injection.
        /// </summary>
        /// <param name="donationManager">The donation manager service</param>
        /// <param name="notificationManager">The notification manager service</param>
        /// <param name="serviceProviderManager">The service provider manager service</param>
        /// <param name="roleManager">The role manager service</param>
        public DonationController(IDonationManager donationManager, 
                                INotificationManager notificationManager,
                                IServiceProviderManager serviceProviderManager,
                                IRoleManager roleManager)
        {
            _donationManager = donationManager;
            _notificationManager = notificationManager;
            _serviceProviderManager = serviceProviderManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Displays the list of donations for the current user.
        /// </summary>
        /// <returns>View with user's donations</returns>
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
        /// Displays details for a specific donation.
        /// </summary>
        /// <param name="id">The donation ID</param>
        /// <returns>View with donation details</returns>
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
                if (donation.UserID != userId && !User.IsInRole("Manager"))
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
        /// <returns>View for creating donation</returns>
        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                ViewData["ActivePage"] = "Donations";
                ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                
                var viewModel = new CreateDonationViewModel
                {
                    DonationDate = DateTime.Today.AddDays(1),
                    HandoffType = "Drop-off"
                };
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
        /// <param name="viewModel">The donation creation view model</param>
        /// <returns>Redirect to index on success, or back to form on error</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateDonationViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                try
                {
                    ViewData["ActivePage"] = "Donations";
                    ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                }
                catch
                {
                    // If we can't load service providers, still return the view with errors
                }
                return View(viewModel);
            }

            try
            {
                var userId = GetCurrentUserId();
                var userEmail = GetUserEmail();

                // Validate service provider if selected (like WPF)
                if (!string.IsNullOrEmpty(viewModel.ProviderID))
                {
                    try
                    {
                        var serviceProvider = _serviceProviderManager.GetServiceProviderById(viewModel.ProviderID);
                        if (serviceProvider == null || !serviceProvider.Active)
                        {
                            ModelState.AddModelError("", "The selected service provider is not valid or is inactive. Please select a different provider.");
                            ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                            return View(viewModel);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Error validating service provider: {ex.Message}");
                        ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                        return View(viewModel);
                    }
                }

                // Generate description like WPF does: "5 Canned Beans scheduled for Drop-off"
                string description = $"{viewModel.Quantity} {viewModel.ItemName} scheduled for {viewModel.HandoffType}";
                if (!string.IsNullOrEmpty(viewModel.Notes))
                {
                    description += $"\nNotes: {viewModel.Notes}";
                }

                // Create the donation header
                var donationId = _donationManager.AddDonation(userId, userEmail, description, viewModel.DonationDate, viewModel.ProviderID ?? "", viewModel.HandoffType);

                // Create a donation line item (like WPF does)
                var donationLine = new DataDomain.DonationLine
                {
                    DonationID = donationId,
                    ItemQuantity = viewModel.Quantity,
                    LineDescription = viewModel.ItemName,
                    Perishable = viewModel.IsPerishable
                };
                _donationManager.AddDonationLine(donationLine);

                TempData["SuccessMessage"] = "Donation created successfully!";
                return RedirectToAction(nameof(Details), new { id = donationId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to create donation. Please try again: " + ex.Message);
                try
                {
                    ViewData["ActivePage"] = "Donations";
                    ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
                }
                catch
                {
                    // If we can't load service providers, still return the view with errors
                }
                return View(viewModel);
            }
        }

        /// <summary>
        /// Gets the current user ID from claims.
        /// </summary>
        /// <returns>User ID or default for testing</returns>
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "11111111-1111-1111-1111-111111111111";
        }

        /// <summary>
        /// Gets the current user email from claims.
        /// </summary>
        /// <returns>User email or default for testing</returns>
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
        /// <param name="id">The donation ID</param>
        /// <returns>View for rescheduling donation</returns>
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
        /// <param name="viewModel">The reschedule view model</param>
        /// <returns>Redirect to details on success, or back to form on error</returns>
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
        /// <param name="id">The donation ID</param>
        /// <returns>Pause donation view</returns>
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
        /// <param name="donationID">The donation ID</param>
        /// <param name="reason">Optional reason for pausing</param>
        /// <returns>Redirect to index with success/error message</returns>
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
        /// <param name="id">The donation ID</param>
        /// <returns>Resume donation view</returns>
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
        /// <param name="donationID">The donation ID</param>
        /// <param name="reason">Optional reason for resuming</param>
        /// <returns>Redirect to index with success/error message</returns>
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

            var model = new DonationEditViewModel
            {
                DonationID = id,
                Email = donation.Email,
                ItemName = firstLine?.LineDescription ?? "",
                Quantity = firstLine?.ItemQuantity ?? 1,
                HandoffType = donation.HandoffType,
                IsPerishable = firstLine?.Perishable ?? false,
                CurrentStatus = donation.Status,
                OriginalDescription = donation.DonationDescription,
                Notes = donation.Notes
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(DonationEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieve original donation to get the correct UserID (required by SQL SP)
                    var existingDonation = _donationManager.GetDonationByDonationID(model.DonationID);
                    if (existingDonation == null) return NotFound();

                    // Use original UserID to satisfy the SP WHERE clause
                    string ownerId = existingDonation.UserID;
                    
                    // Generate new description like WPF/Create
                    string newDescription = $"{model.Quantity} {model.ItemName} scheduled for {model.HandoffType}";
                    if (!string.IsNullOrEmpty(model.Notes))
                    {
                        newDescription += $"\nNotes: {model.Notes}";
                    }

                    // 1. Edit Donation Header
                    _donationManager.EditDonation(model.DonationID, model.Email ?? "", ownerId, model.OriginalDescription ?? "", newDescription);

                    // 2. Edit Donation Line
                    var lines = _donationManager.GetDonationLines(model.DonationID);
                    if (lines != null && lines.Any())
                    {
                        var oldLine = lines.First();
                        var newLine = new DonationLine
                        {
                            DonationID = model.DonationID,
                            ItemQuantity = model.Quantity,
                            LineDescription = model.ItemName,
                            Perishable = model.IsPerishable
                        };
                        _donationManager.EditDonationLine(oldLine, newLine);
                    }

                    TempData["SuccessMessage"] = "Donation updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = model.DonationID });
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error updating donation: " + ex.Message;
                }
            }
            return View(model);
        }

        /// <summary>
        /// Marks a donation as completed (AJAX endpoint).
        /// </summary>
        /// <param name="donationID">The donation ID</param>
        /// <returns>JSON result with success status</returns>
        [HttpPost]
        public IActionResult Complete(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return Json(new { success = false, message = "Donation ID is required." });
                }

                var donation = _donationManager.GetDonationByDonationID(donationID);
                var success = _donationManager.CompleteDonation(donationID);
                
                if (success)
                {
                    // Notify admins/managers
                    NotifyAdminsAndManagers("Donation Completed", $"Donation {donationID} has been marked as completed by the donor.");
                }
                
                return Json(new { 
                    success = success, 
                    message = success ? "Donation marked as completed successfully!" : "Could not update donation status."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error completing donation: " + ex.Message });
            }
        }

        // --- MANAGEMENT FEATURES ---

        [HttpGet]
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>View for requesting donation deactivation</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="request">The deactivation request data</param>
        /// <returns>Redirect to deactivation status page</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>View showing user's deactivation requests</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>View for admins to manage deactivation requests</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to approve</param>
        /// <param name="adminNotes">Admin notes for the approval</param>
        /// <returns>Redirect to admin management page</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to reject</param>
        /// <param name="adminNotes">Admin notes for the rejection</param>
        /// <returns>Redirect to admin management page</returns>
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>View with all deactivation requests for reporting</returns>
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

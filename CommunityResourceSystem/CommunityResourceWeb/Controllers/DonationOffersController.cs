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
    /// Created: 04/15/2026
    /// Summary: Controller for browsing and requesting donation offers.
    ///          Provides a shopping-like experience for users in need (UC-ADO-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - Donation Offers Shopping Experience
    /// </summary>
    [Authorize]
    public class DonationOffersController : Controller
    {
        private readonly IDonationManager _donationManager;
        private readonly INotificationManager _notificationManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IItemManager _itemManager;
        private readonly IUserManager _userManager;
        private readonly IRoleManager _roleManager;

        public DonationOffersController(
            IDonationManager donationManager,
            INotificationManager notificationManager,
            IServiceProviderManager serviceProviderManager,
            IItemManager itemManager,
            IUserManager userManager,
            IRoleManager roleManager)
        {
            _donationManager = donationManager;
            _notificationManager = notificationManager;
            _serviceProviderManager = serviceProviderManager;
            _itemManager = itemManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Displays the catalog of available donation offers for users in need.
        ///          Shopping-like interface with grid of available items.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index(string? searchTerm, string? itemTypeFilter, string? statusFilter)
        {
            try
            {
                ViewData["ActivePage"] = "DonationOffers";
                
                // Get all donations
                var allDonations = _donationManager.GetAllDonations();
                
                // Get all items for type filtering
                var allItems = _itemManager.GetAllItems();
                var availableItemTypes = allItems.Select(i => i.ItemTypeID).Distinct().ToList();
                
                // Build the offers list
                var offers = new List<DonationOfferViewModel>();
                foreach (var donation in allDonations.Where(d => d.Active))
                {
                    var offer = BuildDonationOfferViewModel(donation, allItems);
                    if (offer != null)
                    {
                        offers.Add(offer);
                    }
                }
                
                // Apply filters
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    offers = offers.Where(o => 
                        o.DonationDescription?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                        o.OfferLines.Any(l => l.DisplayName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        o.DisplayName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }
                
                if (!string.IsNullOrWhiteSpace(itemTypeFilter))
                {
                    offers = offers.Where(o => 
                        o.OfferLines.Any(l => l.ItemType == itemTypeFilter)
                    ).ToList();
                }
                
                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    offers = offers.Where(o => o.Status == statusFilter).ToList();
                }
                
                var viewModel = new DonationOffersIndexViewModel
                {
                    AvailableOffers = offers.Where(o => o.IsAvailable).ToList(),
                    PendingOffers = offers.Where(o => o.Status == "Pending" && !o.IsAvailable).ToList(),
                    SearchTerm = searchTerm,
                    ItemTypeFilter = itemTypeFilter,
                    StatusFilter = statusFilter,
                    AvailableItemTypes = availableItemTypes
                };
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load donation offers. Please try again.";
                return View(new DonationOffersIndexViewModel());
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Displays detailed view of a specific donation offer.
        ///          Shows all item details and request options.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Details(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }
                
                ViewData["ActivePage"] = "DonationOffers";
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    return NotFound();
                }
                
                var allItems = _itemManager.GetAllItems();
                var offer = BuildDonationOfferViewModel(donation, allItems);
                
                if (offer == null)
                {
                    return NotFound();
                }
                
                return View(offer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load offer details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Displays the form for requesting a donation offer.
        /// </summary>
        [HttpGet]
        public IActionResult RequestOffer(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }
                
                ViewData["ActivePage"] = "DonationOffers";
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    return NotFound();
                }
                
                var allItems = _itemManager.GetAllItems();
                var offer = BuildDonationOfferViewModel(donation, allItems);
                
                if (offer == null || !offer.IsAvailable)
                {
                    TempData["ErrorMessage"] = "This offer is no longer available.";
                    return RedirectToAction(nameof(Index));
                }
                
                // Get current user info for pre-filling
                var userId = GetCurrentUserId();
                var user = _userManager.GetUser(userId);
                
                var viewModel = new RequestDonationOfferViewModel
                {
                    DonationID = id,
                    Offer = offer,
                    RequestedQuantity = 1,
                    PreferredPickupDate = DateTime.Today.AddDays(1),
                    HandoffType = "Pick-up",
                    ContactPhone = user?.PhoneNumber
                };
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load request form. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Processes the donation offer request.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RequestOffer(RequestDonationOfferViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                // Reload offer details
                var donation = _donationManager.GetDonationByDonationID(viewModel.DonationID);
                var allItems = _itemManager.GetAllItems();
                viewModel.Offer = BuildDonationOfferViewModel(donation, allItems);
                return View(viewModel);
            }
            
            try
            {
                var userId = GetCurrentUserId();
                var userEmail = GetUserEmail();
                
                // Verify the offer is still available
                var donation = _donationManager.GetDonationByDonationID(viewModel.DonationID);
                if (donation == null)
                {
                    TempData["ErrorMessage"] = "Donation offer not found.";
                    return RedirectToAction(nameof(Index));
                }
                
                var allItems = _itemManager.GetAllItems();
                var offer = BuildDonationOfferViewModel(donation, allItems);
                
                if (offer == null || !offer.IsAvailable)
                {
                    TempData["ErrorMessage"] = "This offer is no longer available.";
                    return RedirectToAction(nameof(Index));
                }
                
                if (viewModel.RequestedQuantity > offer.QuantityRemaining)
                {
                    ModelState.AddModelError("RequestedQuantity", $"Only {offer.QuantityRemaining} items available.");
                    viewModel.Offer = offer;
                    return View(viewModel);
                }
                
                // Create a request record (this would typically involve creating a Request record)
                // For now, we'll create a notification to managers
                var requestId = Guid.NewGuid().ToString();
                
                _notificationManager.CreateCustomNotification(
                    userId,
                    "Donation Request Submitted",
                    $"Your request for {viewModel.RequestedQuantity} item(s) from donation {viewModel.DonationID} has been submitted.",
                    "DonationOffer"
                );
                
                // Notify managers/receiving clerks
                NotifyReceivingClerksAndManagers(
                    "New Donation Request",
                    $"User {userEmail} has requested {viewModel.RequestedQuantity} item(s) from donation {viewModel.DonationID}. Preferred pickup: {viewModel.PreferredPickupDate:yyyy-MM-dd}."
                );
                
                var result = new DonationOfferRequestResultViewModel
                {
                    Success = true,
                    Message = "Your request has been submitted successfully!",
                    DonationID = viewModel.DonationID,
                    RequestID = requestId,
                    PickupDate = viewModel.PreferredPickupDate
                };
                
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(RequestConfirmation), new { id = requestId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to submit request. Please try again.");
                var donation = _donationManager.GetDonationByDonationID(viewModel.DonationID);
                var allItems = _itemManager.GetAllItems();
                viewModel.Offer = BuildDonationOfferViewModel(donation, allItems);
                return View(viewModel);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Displays confirmation after successful request submission.
        /// </summary>
        [HttpGet]
        public IActionResult RequestConfirmation(string id)
        {
            ViewData["ActivePage"] = "DonationOffers";
            ViewBag.RequestID = id;
            return View();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Manager review page for donation offers (UC-ADO-01).
        ///          Allows Receiving Clerk and Storage Manager to approve/deny offers.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        public IActionResult Review()
        {
            try
            {
                ViewData["ActivePage"] = "DonationOffersReview";
                
                var allDonations = _donationManager.GetAllDonations();
                var allItems = _itemManager.GetAllItems();
                
                var viewModel = new ReviewDonationOffersViewModel
                {
                    PendingOffers = new List<DonationOfferViewModel>(),
                    ApprovedOffers = new List<DonationOfferViewModel>(),
                    DeclinedOffers = new List<DonationOfferViewModel>()
                };
                
                foreach (var donation in allDonations.Where(d => d.Active))
                {
                    var offer = BuildDonationOfferViewModel(donation, allItems);
                    if (offer != null)
                    {
                        switch (donation.Status)
                        {
                            case "Pending":
                                viewModel.PendingOffers.Add(offer);
                                break;
                            case "Approved":
                                viewModel.ApprovedOffers.Add(offer);
                                break;
                            case "Declined":
                                viewModel.DeclinedOffers.Add(offer);
                                break;
                        }
                    }
                }
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load donation offers review. Please try again.";
                return View(new ReviewDonationOffersViewModel());
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Approves a donation offer (UC-ADO-01).
        ///          Sends the offer along to schedule pickup.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["ErrorMessage"] = "Invalid donation ID.";
                    return RedirectToAction(nameof(Review));
                }
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    TempData["ErrorMessage"] = "Donation not found.";
                    return RedirectToAction(nameof(Review));
                }
                
                // Approve the donation
                var result = _donationManager.ApproveDonation(id);
                
                if (result)
                {
                    TempData["SuccessMessage"] = $"Donation offer {id} has been approved and is now available for users to request.";
                    
                    // Notify the donor
                    if (!string.IsNullOrEmpty(donation.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            donation.UserID,
                            "Donation Offer Approved",
                            $"Your donation offer ({id}) has been approved and is now available for users in need to request.",
                            "DonationOffer"
                        );
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to approve donation offer {id}.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error approving donation offer: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Review));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Declines a donation offer (UC-ADO-01).
        ///          Sends a message to the donor.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin, Manager, Receiving Clerk")]
        [ValidateAntiForgeryToken]
        public IActionResult Decline(string id, string? reason)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["ErrorMessage"] = "Invalid donation ID.";
                    return RedirectToAction(nameof(Review));
                }
                
                var donation = _donationManager.GetDonationByDonationID(id);
                if (donation == null)
                {
                    TempData["ErrorMessage"] = "Donation not found.";
                    return RedirectToAction(nameof(Review));
                }
                
                // Decline the donation
                var result = _donationManager.DeclineDonation(id);
                
                if (result)
                {
                    TempData["SuccessMessage"] = $"Donation offer {id} has been declined.";
                    
                    // Notify the donor with reason
                    var message = $"Your donation offer ({id}) has been declined.";
                    if (!string.IsNullOrEmpty(reason))
                    {
                        message += $" Reason: {reason}";
                    }
                    
                    if (!string.IsNullOrEmpty(donation.UserID))
                    {
                        _notificationManager.CreateCustomNotification(
                            donation.UserID,
                            "Donation Offer Declined",
                            message,
                            "DonationOffer"
                        );
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to decline donation offer {id}.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error declining donation offer: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Review));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Helper method to build a DonationOfferViewModel from a Donation.
        /// </summary>
        private DonationOfferViewModel? BuildDonationOfferViewModel(Donation donation, List<Item> allItems)
        {
            try
            {
                var lines = _donationManager.GetDonationLines(donation.DonationID);
                if (lines == null || !lines.Any())
                {
                    return null;
                }
                
                var offerLines = new List<DonationOfferLineViewModel>();
                int totalQuantity = 0;
                
                foreach (var line in lines.Where(l => l.Active))
                {
                    var item = allItems.FirstOrDefault(i => i.ItemID == line.ItemID);
                    
                    offerLines.Add(new DonationOfferLineViewModel
                    {
                        DonationLineID = line.DonationLineID,
                        ItemID = line.ItemID,
                        LineDescription = line.LineDescription ?? "Unknown Item",
                        ItemQuantity = line.ItemQuantity,
                        Perishable = line.Perishable,
                        ItemType = item?.ItemTypeID ?? "General",
                        Weight = item?.Weight ?? 0,
                        IsFragile = item?.IsFragile ?? false,
                        QuantityRequested = 0 // This would come from request tracking
                    });
                    
                    totalQuantity += line.ItemQuantity;
                }
                
                if (!offerLines.Any())
                {
                    return null;
                }
                
                // Get provider name if available
                string providerName = "Individual Donor";
                if (!string.IsNullOrEmpty(donation.ProviderID))
                {
                    try
                    {
                        var provider = _serviceProviderManager.GetServiceProviderById(donation.ProviderID);
                        if (provider != null)
                        {
                            providerName = provider.OrganizationName ?? "Organization";
                        }
                    }
                    catch { }
                }
                
                return new DonationOfferViewModel
                {
                    DonationID = donation.DonationID,
                    ProviderID = donation.ProviderID,
                    ProviderName = providerName,
                    Email = donation.Email,
                    GivenName = donation.GivenName,
                    FamilyName = donation.FamilyName,
                    DonationDescription = donation.DonationDescription,
                    DonationDate = donation.DonationDate,
                    Status = donation.Status,
                    HandoffType = donation.HandoffType,
                    Notes = donation.Notes,
                    OfferLines = offerLines,
                    TotalQuantityAvailable = totalQuantity,
                    TotalQuantityRequested = 0 // Would be populated from request tracking
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Gets the current user ID from claims.
        /// </summary>
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "11111111-1111-1111-1111-111111111111";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Gets the current user email from claims.
        /// </summary>
        private string GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "user@communityresource.com";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Notifies receiving clerks and managers about a donation offer action.
        /// </summary>
        private void NotifyReceivingClerksAndManagers(string title, string message)
        {
            try
            {
                // Notify all managers and receiving clerks
                var managers = _roleManager.GetUsersByRole("Manager");
                var receivingClerks = _roleManager.GetUsersByRole("Receiving Clerk");
                var admins = _roleManager.GetUsersByRole("Admin");
                
                var allUsers = (managers ?? new List<User>())
                    .Concat(receivingClerks ?? new List<User>())
                    .Concat(admins ?? new List<User>())
                    .Select(u => u.UserID)
                    .Distinct();
                
                foreach (var userId in allUsers)
                {
                    _notificationManager.CreateCustomNotification(userId, title, message, "DonationOffer");
                }
            }
            catch { }
        }
    }
}

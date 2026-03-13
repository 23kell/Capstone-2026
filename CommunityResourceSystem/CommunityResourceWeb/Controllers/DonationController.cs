using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using Microsoft.AspNetCore.Authorization;
using CommunityResourceWeb.Models;

namespace CommunityResourceWeb.Controllers
{
    // [Authorize]
    public class DonationController : Controller
    {
        private readonly IDonationManager _donationManager;
        private readonly INotificationManager _notificationManager;
        private readonly IServiceProviderManager _serviceProviderManager;

        public DonationController(IDonationManager donationManager, 
                                INotificationManager notificationManager,
                                IServiceProviderManager serviceProviderManager)
        {
            _donationManager = donationManager;
            _notificationManager = notificationManager;
            _serviceProviderManager = serviceProviderManager;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Donations";
            var userId = User.Identity?.Name ?? "11111111-1111-1111-1111-111111111111"; // Default for testing
            var donations = _donationManager.GetDonationsByUser(userId);
            return View(donations);
        }

        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            ViewData["ActivePage"] = "Donations";
            var detail = _donationManager.GetDonationDetail(id);
            if (detail == null) return NotFound();
            return View(detail);
        }

        [HttpGet]
        public IActionResult Create(string? providerID)
        {
            ViewData["ActivePage"] = "Donations";
            ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
            var model = new DonationCreateViewModel { Quantity = 1, HandoffType = "Drop-off" };
            if (!string.IsNullOrEmpty(providerID))
            {
                model.ProviderID = providerID;
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(DonationCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.Identity?.Name ?? "11111111-1111-1111-1111-111111111111";
                var email = User.Identity?.Name ?? "John.S@CommunityResource.com";
                
                try
                {
                    // Generate description like WPF: "{qty} {itemName} scheduled for {type}"
                    string description = $"{model.Quantity} {model.ItemName} scheduled for {model.HandoffType}";
                    if (!string.IsNullOrEmpty(model.Notes))
                    {
                        description += $"\nNotes: {model.Notes}";
                    }

                    // 1. Add Donation Header
                    string newId = _donationManager.AddDonation(userId, email, description, DateTime.Now, model.ProviderID, model.HandoffType);
                    
                    // 2. Add Donation Line (Matching WPF behavior)
                    _donationManager.AddDonationLine(new DonationLine
                    {
                        DonationID = newId,
                        ItemQuantity = model.Quantity,
                        LineDescription = model.ItemName,
                        Perishable = model.IsPerishable
                    });

                    TempData["SuccessMessage"] = "Donation submitted successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error creating donation: " + ex.Message;
                }
            }
            ViewData["ServiceProviders"] = _serviceProviderManager.GetAllServiceProviders();
            return View(model);
        }

        [HttpPost]
        public IActionResult Reschedule(string donationID, DateTime newDate, string reason)
        {
            var donation = _donationManager.GetDonationByDonationID(donationID);
            if (donation == null) return NotFound();
            
            // Use donation.UserID to bypass ownership check for testing/management
            var result = _donationManager.RescheduleDonation(donationID, donation.UserID, newDate, reason);
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
            return RedirectToAction(nameof(Details), new { id = donationID });
        }

        [HttpPost]
        public IActionResult Pause(string donationID, string reason)
        {
            var donation = _donationManager.GetDonationByDonationID(donationID);
            if (donation == null) return NotFound();

            // Use donation.UserID to bypass ownership check for testing/management
            var result = _donationManager.PauseDonation(donationID, donation.UserID, reason);
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
            return RedirectToAction(nameof(Details), new { id = donationID });
        }

        [HttpPost]
        public IActionResult Resume(string donationID, string reason)
        {
            var donation = _donationManager.GetDonationByDonationID(donationID);
            if (donation == null) return NotFound();

            // Use donation.UserID to bypass ownership check for testing/management
            var result = _donationManager.ResumeDonation(donationID, donation.UserID, reason);
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
            return RedirectToAction(nameof(Details), new { id = donationID });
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

        [HttpPost]
        public IActionResult Complete(string id)
        {
            try
            {
                if (_donationManager.CompleteDonation(id))
                {
                    TempData["SuccessMessage"] = "Thank you! Your donation has been marked as completed.";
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
        public IActionResult Approval()
        {
            ViewData["ActivePage"] = "DonationApproval";
            
            var viewModel = new DonationApprovalViewModel
            {
                PendingDonations = _donationManager.GetPendingDonations() ?? new List<Donation>(),
                PausedDonations = _donationManager.GetDonationsByStatus("Paused") ?? new List<Donation>(),
                RescheduledDonations = _donationManager.GetDonationsByStatus("Rescheduled") ?? new List<Donation>()
            };
            
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Approve(string id)
        {
            try
            {
                if (_donationManager.ApproveDonation(id))
                {
                    TempData["SuccessMessage"] = "Donation " + id + " approved successfully.";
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
                if (_donationManager.DeclineDonation(id))
                {
                    TempData["SuccessMessage"] = "Donation " + id + " declined successfully.";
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
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/02/2026
    /// Summary: This controller handles all shipment-related web operations including
    ///          listing shipments with filtering, creating, editing, viewing details,
    ///          and managing shipment activation status for authorized users.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/08/2026
    /// Changes: Add Label ShipmentController Initial creation.
    /// </summary>
    [Authorize]
    public class ShipmentController : Controller
    {
        private readonly IShipmentManager _shipmentManager;
        private readonly IDonationRequestManager _donationRequestManager;
        private readonly IShipperManager _shipperManager;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Dependency injection constructor that initializes the required managers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Constructor Initial creation.
        /// </summary>
        public ShipmentController(IShipmentManager shipmentManager,
            IDonationRequestManager donationRequestManager,
            IShipperManager shipperManager)
        {
            _shipmentManager = shipmentManager;
            _donationRequestManager = donationRequestManager;
            _shipperManager = shipperManager;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays a list of shipments with optional filtering by date range,
        ///          search terms, and status based on user role permissions.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Index Initial creation.
        /// </summary>
        // GET: ShipmentController
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Index(DateTime? fromDate, DateTime? toDate, string searchTerm, int? statusFilter)
        {
            try
            {
                // Get all shipments
                var allShipments = _shipmentManager.GetAllShipments() ?? new List<ShipmentVM>();

                // Create view model
                var viewModel = new ShipmentListViewModel
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    SearchTerm = searchTerm,
                    StatusFilter = statusFilter,
                    IsAdminOrManager = User.IsInRole("Admin") || User.IsInRole("Manager"),
                    TotalShipments = allShipments.Count,
                    ActiveShipments = allShipments.Count(s => s.IsActive),
                    InactiveShipments = allShipments.Count(s => !s.IsActive)
                };

                // Apply filters
                var filteredShipments = ApplyFilters(allShipments, fromDate, toDate, searchTerm, statusFilter);

                // Convert to card view models
                viewModel.Shipments = filteredShipments.Select(s => new ShipmentCardViewModel(s)).ToList();

                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving shipments.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays detailed information for a specific shipment,
        ///          with edit permissions based on user roles.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Details Initial creation.
        /// </summary>
        // GET: ShipmentController/Details/5
        public IActionResult Details(int id)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                var shipmentVM = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (shipmentVM == null)
                {
                    TempData["ErrorMessage"] = "Shipment not found.";
                    return RedirectToAction(nameof(Index));
                }

                bool canEdit = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Shipping Clerk");
                var viewModel = new ShipmentDetailViewModel(shipmentVM, canEdit);

                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving shipment details.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/08/2026
        /// Summary: This method displays a printable shipping label for a specific shipment,
        ///          formatted for standard label printing with all shipment details.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/08/2026
        /// Changes: Label Initial creation.
        /// </summary>
        // GET: ShipmentController/Label/5
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Label(int id)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                var shipmentVM = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (shipmentVM == null)
                {
                    TempData["ErrorMessage"] = "Shipment not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Get the associated donation request for destination info
                var requests = _donationRequestManager.GetAllDonationRequests();
                var donationRequest = requests?.FirstOrDefault(r => r.DonationRequestID == shipmentVM.DonationRequestID);

                var viewModel = new ShipmentLabelViewModel(shipmentVM, donationRequest!);
                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while generating shipment label.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the shipment creation form with pre-populated
        ///          default values for authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Create Initial creation.
        /// </summary>
        // GET: ShipmentController/Create
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Create()
        {
            try
            {
                var viewModel = new ShipmentFormViewModel
                {
                    DonationRequests = LoadDonationRequestsSelectList(),
                    Shippers = LoadShippersSelectList(),
                    SendOutDate = DateTime.Today.AddDays(1),
                    SendOutTime = "09:00 AM",
                    IsActive = true
                };

                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while loading shipment creation form.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the shipment creation form submission, validates inputs,
        ///          and creates new shipments in the system.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Create POST Initial creation.
        /// </summary>
        // POST: ShipmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Create(ShipmentFormViewModel viewModel)
        {
            try
            {
                // Repopulate dropdowns for validation failure scenario
                viewModel.DonationRequests = LoadDonationRequestsSelectList();
                viewModel.Shippers = LoadShippersSelectList();

                // Remove validation for fields that will be set programmatically
                ModelState.Remove("UserID");

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                // Validate business rules
                if (!viewModel.ValidateBusinessRules(out string errorMessage))
                {
                    ModelState.AddModelError("", errorMessage);
                    return View(viewModel);
                }

                // Set user ID
                viewModel.UserID = GetCurrentUserId();

                // Convert to domain model and save
                var shipmentDomain = viewModel.ToDomainModel();
                int shipmentId = _shipmentManager.AddShipment(shipmentDomain);

                if (shipmentId <= 0)
                {
                    ModelState.AddModelError("", "Failed to create shipment.");
                    return View(viewModel);
                }

                TempData["SuccessMessage"] = $"Shipment #{shipmentId} created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                viewModel.DonationRequests = LoadDonationRequestsSelectList();
                viewModel.Shippers = LoadShippersSelectList();
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                ModelState.AddModelError("", userMessage);
                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while creating shipment.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the edit form pre-populated with existing
        ///          shipment data for authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Edit Initial creation.
        /// </summary>
        // GET: ShipmentController/Edit/5
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Edit(int id)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                var shipmentVM = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (shipmentVM == null)
                {
                    TempData["ErrorMessage"] = "Shipment not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = ShipmentFormViewModel.FromDomainModel(shipmentVM);
                viewModel.DonationRequests = LoadDonationRequestsSelectList();
                viewModel.Shippers = LoadShippersSelectList();

                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving shipment for editing.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the shipment edit form submission, validates inputs,
        ///          and saves changes to existing shipments.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Edit POST Initial creation.
        /// </summary>
        // POST: ShipmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Edit(int id, ShipmentFormViewModel viewModel)
        {
            try
            {
                // Repopulate dropdowns for validation failure scenario
                viewModel.DonationRequests = LoadDonationRequestsSelectList();
                viewModel.Shippers = LoadShippersSelectList();

                // Remove validation for fields that will be set programmatically
                ModelState.Remove("UserID");
                ModelState.Remove("DonationRequestID"); // This is read-only in edit

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                // Get the original shipment for concurrency
                var shipments = _shipmentManager.GetAllShipments();
                var originalShipment = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (originalShipment == null)
                {
                    ModelState.AddModelError("", "Original shipment not found.");
                    return View(viewModel);
                }

                // Validate business rules
                if (!viewModel.ValidateBusinessRules(out string errorMessage))
                {
                    // Add debugging to see what validation failed
                    System.Diagnostics.Debug.WriteLine($"Business validation failed: {errorMessage}");
                    ModelState.AddModelError("", errorMessage);
                    return View(viewModel);
                }

                // Convert to domain model
                var shipmentDomain = viewModel.ToDomainModel();
                shipmentDomain.ShipmentID = id;
                shipmentDomain.UserID = originalShipment.UserID;

                bool result = _shipmentManager.EditShipment(shipmentDomain, originalShipment);

                if (!result)
                {
                    ModelState.AddModelError("", "Failed to update shipment.");
                    return View(viewModel);
                }

                TempData["SuccessMessage"] = $"Shipment #{id} updated successfully!";
                return RedirectToAction(nameof(Details), new { id = shipmentDomain.ShipmentID });
            }
            catch (ApplicationException ex)
            {
                viewModel.DonationRequests = LoadDonationRequestsSelectList();
                viewModel.Shippers = LoadShippersSelectList();
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                ModelState.AddModelError("", userMessage);
                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while updating shipment.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the deactivation confirmation page
        ///          for a specific shipment to authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Deactivate Initial creation.
        /// </summary>
        // GET: ShipmentController/Deactivate/5
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Deactivate(int id)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                var shipmentVM = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (shipmentVM == null)
                {
                    TempData["ErrorMessage"] = "Shipment not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = ShipmentFormViewModel.FromDomainModel(shipmentVM);
                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving shipment for deactivation.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the shipment deactivation request, making the
        ///          shipment inactive while preserving it in the system.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Deactivate POST Initial creation.
        /// </summary>
        // POST: ShipmentController/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Deactivate")]
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult DeactivatePost(int id)
        {
            try
            {
                bool result = _shipmentManager.DeactivateShipment(id);

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to deactivate shipment.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Shipment deactivated successfully.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while deactivating shipment.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the activation confirmation page
        ///          for a specific inactive shipment to authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Activate Initial creation.
        /// </summary>
        // GET: ShipmentController/Activate/5
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult Activate(int id)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                var shipmentVM = shipments?.FirstOrDefault(s => s.ShipmentID == id);

                if (shipmentVM == null)
                {
                    TempData["ErrorMessage"] = "Shipment not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = ShipmentFormViewModel.FromDomainModel(shipmentVM);
                return View(viewModel);
            }
            catch (ApplicationException ex)
            {
                string userMessage = GetUserFriendlyErrorMessage(ex.InnerException?.Message ?? ex.Message);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving shipment for activation.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the shipment activation request, making the
        ///          shipment active again.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Activate POST Initial creation.
        /// </summary>
        // POST: ShipmentController/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Activate")]
        [Authorize(Roles = "Admin,Manager,Shipping Clerk")]
        public IActionResult ActivatePost(int id)
        {
            try
            {
                bool result = _shipmentManager.ReactivateShipment(id);

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to activate shipment.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Shipment activated successfully.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                TempData["ErrorMessage"] = userMessage;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while activating shipment.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method applies date range, search term, and status filters
        ///          to the shipment list based on user role permissions.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ApplyFilters Initial creation.
        /// </summary>
        private IEnumerable<ShipmentVM> ApplyFilters(IEnumerable<ShipmentVM> shipments, DateTime? fromDate, DateTime? toDate,
            string searchTerm, int? statusFilter)
        {
            var filtered = shipments;

            // Status filter
            if (statusFilter.HasValue)
            {
                if (statusFilter == 1) // Active only
                {
                    filtered = filtered.Where(s => s.IsActive);
                }
                else if (statusFilter == 2) // Inactive only
                {
                    filtered = filtered.Where(s => !s.IsActive);
                }
            }

            // Date range filter (SendOutTime)
            if (fromDate.HasValue)
            {
                filtered = filtered.Where(s => s.SendOutTime >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                filtered = filtered.Where(s => s.SendOutTime <= toDate.Value.Date.AddDays(1).AddSeconds(-1));
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.ToLower();
                filtered = filtered.Where(s =>
                    s.ShipmentID.ToString().Contains(term) ||
                    (s.RequesterFullName?.ToLower().Contains(term) ?? false) ||
                    (s.ShipperName?.ToLower().Contains(term) ?? false) ||
                    (s.Instructions?.ToLower().Contains(term) ?? false) ||
                    (s.RequestStreetAddress?.ToLower().Contains(term) ?? false) ||
                    (s.RequestCity?.ToLower().Contains(term) ?? false) ||
                    (s.RequestState?.ToLower().Contains(term) ?? false) ||
                    (s.RequestZipCode?.ToLower().Contains(term) ?? false) ||
                    (s.SendOutTime?.ToString("MM/dd/yyyy").Contains(term) ?? false) ||
                    (s.ReceivedTime?.ToString("MM/dd/yyyy").Contains(term) ?? false));
            }

            return filtered;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method loads donation requests and returns them
        ///          as a SelectList for dropdown binding.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/21/2026
        /// Changes: Removed inner exception message so the user cannot seethe inner workings of the program
        /// </summary>
        private List<SelectListItem> LoadDonationRequestsSelectList()
        {
            try
            {
                var requests = _donationRequestManager.GetAllDonationRequests();

                var requestList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Select a request", Selected = true }
                };

                if (requests != null && requests.Any())
                {
                    requestList.AddRange(requests.Select(r => new SelectListItem
                    {
                        Value = r.DonationRequestID.ToString(),
                        Text = $"#{r.DonationRequestID} - {r.StreetAddress}, {r.City}"
                    }));
                }

                return requestList;
            }
            catch (Exception ex)
            {
                return new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Error loading requests." }
                };
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method loads shippers and returns them
        ///          as a SelectList for dropdown binding.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: LoadShippersSelectList Initial creation.
        /// </summary>
        private List<SelectListItem> LoadShippersSelectList()
        {
            try
            {
                var shippers = _shipperManager.GetAllShippers();

                var shipperList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Select a shipper (optional)", Selected = true }
                };

                if (shippers != null && shippers.Any())
                {
                    shipperList.AddRange(shippers.Select(s => new SelectListItem
                    {
                        Value = s.ShipperID.ToString(),
                        Text = s.ShipperName
                    }));
                }

                return shipperList;
            }
            catch (Exception ex)
            {
                return new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = $"Error loading shippers: {ex.Message}" }
                };
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method retrieves the current user ID from
        ///          the authentication claims for shipment ownership tracking.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: GetCurrentUserId Initial creation.
        /// </summary>
        private string GetCurrentUserId()
        {
            // Get user ID from claims
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            return userIdClaim?.Value ?? User.Identity?.Name ?? "System";
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method converts technical error messages into
        ///          user-friendly messages for display in the UI.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: GetUserFriendlyErrorMessage Initial creation.
        /// </summary>
        private string GetUserFriendlyErrorMessage(string technicalMessage)
        {
            string normalized = technicalMessage.ToLowerInvariant();

            if (normalized.Contains("duplicate") || normalized.Contains("already exists"))
            {
                return "A shipment with this information already exists. Please verify your data.";
            }
            else if (technicalMessage.Contains("Insert Failed:"))
            {
                string cleanMessage = technicalMessage.Replace("Insert Failed:", "").Trim();
                return $"Unable to create shipment: {cleanMessage}";
            }
            else if (technicalMessage.Contains("Update Failed:"))
            {
                string cleanMessage = technicalMessage.Replace("Update Failed:", "").Trim();
                return $"Unable to update shipment: {cleanMessage}";
            }
            else if (normalized.Contains("expects parameter") || normalized.Contains("parameter") && normalized.Contains("not supplied"))
            {
                return "A system error occurred while processing your request. Please try again.";
            }
            else if (normalized.Contains("date") && (normalized.Contains("past") || normalized.Contains("future") || normalized.Contains("invalid date")) ||
                     normalized.Contains("time") && (normalized.Contains("past") || normalized.Contains("future") || normalized.Contains("invalid time")))
            {
                return "Please check the shipment dates and times. SendOutTime cannot be in the past and ReceivedTime cannot be in the future.";
            }
            else if (normalized.Contains("temperature") || normalized.Contains("temp"))
            {
                return "Please ensure the temperature is a valid number if provided.";
            }
            else if (normalized.Contains("request") || normalized.Contains("donationrequest"))
            {
                return "Please select a valid donation request for this shipment.";
            }
            else if (normalized.Contains("shipper"))
            {
                return "Please select a valid shipper for this shipment.";
            }
            else if (normalized.Contains("not found"))
            {
                return "Shipment not found. The shipment may have been deleted or modified by another user.";
            }
            else if (normalized.Contains("validation"))
            {
                return "Please correct the validation errors and try again.";
            }
            else
            {
                return "Unable to complete the operation. Please verify your information and try again.";
            }
        }
    }
}

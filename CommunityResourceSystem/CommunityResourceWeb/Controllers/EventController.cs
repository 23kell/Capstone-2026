
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/02/2026
    /// Summary: This controller handles all event-related web operations including
    ///          listing events with filtering, creating, editing, viewing details,
    ///          and managing event activation status for authorized users.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/30/2026
    /// Changes: EventController Initial creation.
    /// </summary>
    [Authorize]
    public class EventController : Controller
    {
        private readonly IEventManager _eventManager;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Dependency injection constructor that initializes the EventManager.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Constructor Initial creation.
        /// </summary>
        public EventController(IEventManager eventManager)
        {
            _eventManager = eventManager;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays a list of events with optional filtering by date range,
        ///          search terms, and status based on user role permissions.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Index Initial creation.
        /// </summary>
        // GET: EventController
        public IActionResult Index(DateTime? fromDate, DateTime? toDate, string searchTerm, int? statusFilter)
        {
            try
            {
                bool isAdminOrManager = User.IsInRole("Admin") || User.IsInRole("Manager");

                // Get all events
                var allEvents = _eventManager.GetAllEvents() ?? new List<EventVM>();

                // Create view model
                var viewModel = new EventListViewModel
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    SearchTerm = searchTerm,
                    StatusFilter = statusFilter,
                    IsAdminOrManager = isAdminOrManager,
                    TotalEvents = allEvents.Count,
                    ActiveEvents = allEvents.Count(e => e.IsActive),
                    InactiveEvents = allEvents.Count(e => !e.IsActive)
                };

                // Apply filters
                var filteredEvents = ApplyFilters(allEvents, fromDate, toDate, searchTerm, statusFilter, isAdminOrManager);

                // Convert to card view models
                viewModel.Events = filteredEvents.Select(e => new EventCardViewModel(e)).ToList();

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
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving events.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays detailed information for a specific event,
        ///          with edit permissions based on user roles.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Details Initial creation.
        /// </summary>
        // GET: EventController/Details/5
        public IActionResult Details(int id)
        {
            try
            {
                var events = _eventManager.GetAllEvents();
                var eventVM = events?.FirstOrDefault(e => e.EventID == id);

                if (eventVM == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(Index));
                }

                bool canEdit = User.IsInRole("Admin") || User.IsInRole("Manager");
                var viewModel = new EventDetailViewModel(eventVM, canEdit);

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
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving event details.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the event creation form with pre-populated
        ///          default values for authorized admin and manager users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Create Initial creation.
        /// </summary>
        // GET: EventController/Create
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            try
            {
                var viewModel = new EventFormViewModel
                {
                    Groups = LoadGroupsSelectList(),
                    EventDate = DateTime.Today.AddDays(1),
                    EventTime = "09:00 AM",
                    VolunteersRequested = 10,
                    VolunteersNeeded = 10,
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
                TempData["ErrorMessage"] = "Unexpected error occurred while loading event creation form.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the event creation form submission, validates inputs,
        ///          handles image uploads, and creates new events in the system.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Create POST Initial creation.
        /// </summary>
        // POST: EventController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create(EventFormViewModel viewModel, IFormFile? uploadedImage)
        {
            try
            {
                // Repopulate groups dropdown for validation failure scenario
                viewModel.Groups = LoadGroupsSelectList();

                // Remove validation for fields 
                ModelState.Remove("UserID");
                ModelState.Remove("Image");
                ModelState.Remove("Notes");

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

                // Handle image upload - only if a file was provided
                if (uploadedImage != null && uploadedImage.Length > 0)
                {
                    // Validate file size (5MB max)
                    if (uploadedImage.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "Image file size cannot exceed 5MB.");
                        return View(viewModel);
                    }

                    // Validate file type
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/bmp" };
                    var contentType = uploadedImage.ContentType.ToLower();
                    if (!allowedTypes.Contains(contentType))
                    {
                        ModelState.AddModelError("", "Please upload a valid image file (JPG, PNG, or BMP).");
                        return View(viewModel);
                    }

                    using (var ms = new MemoryStream())
                    {
                        uploadedImage.CopyTo(ms);
                        viewModel.Image = ms.ToArray();
                    }
                }
                // If no image uploaded, viewModel.Image remains null - that's fine

                // Set user ID
                viewModel.UserID = GetCurrentUserId();

                // Convert to domain model and save
                var eventDomain = viewModel.ToDomainModel();
                int eventId = _eventManager.AddEvent(eventDomain);

                if (eventId <= 0)
                {
                    ModelState.AddModelError("", "Failed to create event.");
                    return View(viewModel);
                }

                TempData["SuccessMessage"] = $"Event \"{viewModel.EventName}\" created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (ApplicationException ex)
            {
                viewModel.Groups = LoadGroupsSelectList();
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                ModelState.AddModelError("", userMessage);
                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while creating event.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the edit form pre-populated with existing
        ///          event data for authorized admin and manager users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Edit Initial creation.
        /// </summary>
        // GET: EventController/Edit/5
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(int id)
        {
            try
            {
                var events = _eventManager.GetAllEvents();
                var eventVM = events?.FirstOrDefault(e => e.EventID == id);

                if (eventVM == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = EventFormViewModel.FromDomainModel(eventVM);
                viewModel.Groups = LoadGroupsSelectList();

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
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving event for editing.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the event edit form submission, validates inputs,
        ///          handles image updates, and saves changes to existing events.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Edit POST Initial creation.
        /// </summary>
        // POST: EventController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(int id, EventFormViewModel viewModel, IFormFile? uploadedImage)
        {
            try
            {
                // Repopulate groups dropdown for validation failure scenario
                viewModel.Groups = LoadGroupsSelectList();

                // Remove validation for fields 
                ModelState.Remove("UserID");
                ModelState.Remove("Image");
                ModelState.Remove("Notes");

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                // Get the original event for concurrency
                var events = _eventManager.GetAllEvents();
                var originalEvent = events?.FirstOrDefault(e => e.EventID == id);

                if (originalEvent == null)
                {
                    ModelState.AddModelError("", "Original event not found.");
                    return View(viewModel);
                }

                // Validate business rules
                if (!viewModel.ValidateBusinessRules(out string errorMessage))
                {
                    ModelState.AddModelError("", errorMessage);
                    return View(viewModel);
                }

                // Handle image upload - only if a new image was provided
                if (uploadedImage != null && uploadedImage.Length > 0)
                {
                    // Validate file size (5MB max)
                    if (uploadedImage.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "Image file size cannot exceed 5MB.");
                        return View(viewModel);
                    }

                    // Validate file type
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/bmp" };
                    var contentType = uploadedImage.ContentType.ToLower();
                    if (!allowedTypes.Contains(contentType))
                    {
                        ModelState.AddModelError("", "Please upload a valid image file (JPG, PNG, or BMP).");
                        return View(viewModel);
                    }

                    using (var ms = new MemoryStream())
                    {
                        uploadedImage.CopyTo(ms);
                        viewModel.Image = ms.ToArray();
                    }
                }
                else
                {
                    // Keep existing image if no new image uploaded
                    viewModel.Image = originalEvent.Image;
                }

                // Convert to domain model
                var eventDomain = viewModel.ToDomainModel();
                eventDomain.EventID = id;
                eventDomain.UserID = originalEvent.UserID;

                bool result = _eventManager.EditEvent(eventDomain, originalEvent);

                if (!result)
                {
                    ModelState.AddModelError("", "Failed to update event.");
                    return View(viewModel);
                }

                TempData["SuccessMessage"] = $"Event \"{viewModel.EventName}\" updated successfully!";
                return RedirectToAction(nameof(Details), new { id = eventDomain.EventID });
            }
            catch (ApplicationException ex)
            {
                viewModel.Groups = LoadGroupsSelectList();
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                string userMessage = GetUserFriendlyErrorMessage(errorMessage);
                ModelState.AddModelError("", userMessage);
                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unexpected error occurred while updating event.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the deactivation confirmation page
        ///          for a specific event to authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Deactivate Initial creation.
        /// </summary>
        // GET: EventController/Deactivate/5
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Deactivate(int id)
        {
            try
            {
                var events = _eventManager.GetAllEvents();
                var eventVM = events?.FirstOrDefault(e => e.EventID == id);

                if (eventVM == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = EventFormViewModel.FromDomainModel(eventVM);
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
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving event for deactivation.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the event deactivation request, making the
        ///          event invisible to volunteers while preserving it in the system.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Deactivate POST Initial creation.
        /// </summary>
        // POST: EventController/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Deactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult DeactivatePost(int id)
        {
            try
            {
                bool result = _eventManager.DeactivateEvent(id);

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to deactivate event.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Event deactivated successfully.";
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
                TempData["ErrorMessage"] = "Unexpected error occurred while deactivating event.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method displays the activation confirmation page
        ///          for a specific inactive event to authorized users.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Activate Initial creation.
        /// </summary>
        // GET: EventController/Activate/5
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Activate(int id)
        {
            try
            {
                var events = _eventManager.GetAllEvents();
                var eventVM = events?.FirstOrDefault(e => e.EventID == id);

                if (eventVM == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = EventFormViewModel.FromDomainModel(eventVM);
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
                TempData["ErrorMessage"] = "Unexpected error occurred while retrieving event for activation.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This method processes the event activation request, making the
        ///          event visible to volunteers again.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: Activate POST Initial creation.
        /// </summary>
        // POST: EventController/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Activate")]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult ActivatePost(int id)
        {
            try
            {
                bool result = _eventManager.ReactivateEvent(id);

                if (!result)
                {
                    TempData["ErrorMessage"] = "Failed to activate event.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Event activated successfully.";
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
                TempData["ErrorMessage"] = "Unexpected error occurred while activating event.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method applies date range, search term, and status filters
        ///          to the event list based on user role permissions.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: ApplyFilters Initial creation.
        /// </summary>
        private IEnumerable<EventVM> ApplyFilters(IEnumerable<EventVM> events, DateTime? fromDate, DateTime? toDate,
            string searchTerm, int? statusFilter, bool isAdminOrManager)
        {
            var filtered = events;

            // Role-based visibility (non-admin/manager see only active events)
            if (!isAdminOrManager)
            {
                filtered = filtered.Where(e => e.IsActive);
            }
            else
            {
                // Status filter for admin/manager
                if (statusFilter.HasValue)
                {
                    if (statusFilter == 1) // Active only
                    {
                        filtered = filtered.Where(e => e.IsActive);
                    }
                    else if (statusFilter == 2) // Inactive only
                    {
                        filtered = filtered.Where(e => !e.IsActive);
                    }
                }
            }

            // Date range filter
            if (fromDate.HasValue)
            {
                filtered = filtered.Where(e => e.EventDateTime >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                filtered = filtered.Where(e => e.EventDateTime <= toDate.Value.Date.AddDays(1).AddSeconds(-1));
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.ToLower();
                filtered = filtered.Where(e =>
                    (e.EventName?.ToLower().Contains(term) ?? false) ||
                    (e.Location?.ToLower().Contains(term) ?? false) ||
                    (e.GroupName?.ToLower().Contains(term) ?? false) ||
                    e.EventDateTime.ToString("MM/dd/yyyy").ToLower().Contains(term) ||
                    (e.Description?.ToLower().Contains(term) ?? false));
            }

            return filtered;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method loads unique groups from existing events
        ///          and returns them as a SelectList for dropdown binding.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
        /// Changes: LoadGroupsSelectList Initial creation.
        /// </summary>
        private List<SelectListItem> LoadGroupsSelectList()
        {
            try
            {
                var events = _eventManager.GetAllEvents();

                var uniqueGroups = events?
                    .Where(e => e.GroupID != 0 && !string.IsNullOrWhiteSpace(e.GroupName))
                    .Select(e => new { e.GroupID, e.GroupName })
                    .Distinct()
                    .OrderBy(g => g.GroupName)
                    .ToList();

                var groupList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Select a group", Selected = true }
                };

                if (uniqueGroups != null && uniqueGroups.Any())
                {
                    groupList.AddRange(uniqueGroups.Select(g => new SelectListItem
                    {
                        Value = g.GroupID.ToString(),
                        Text = g.GroupName
                    }));
                }

                return groupList;
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                System.Diagnostics.Debug.WriteLine($"Error loading groups: {ex.Message}");
                
                return new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Error loading groups" }
                };
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: This helper method retrieves the current user ID from
        ///          the authentication claims for event ownership tracking.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/30/2026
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
        /// Last Updated: 03/30/2026
        /// Changes: GetUserFriendlyErrorMessage Initial creation.
        /// </summary>
        private string GetUserFriendlyErrorMessage(string technicalMessage)
        {
            string normalized = technicalMessage.ToLowerInvariant();

            if (normalized.Contains("duplicate") || normalized.Contains("already exists"))
            {
                return "An event with this name already exists. Please use a different name.";
            }
            else if (technicalMessage.Contains("Insert Failed:"))
            {
                string cleanMessage = technicalMessage.Replace("Insert Failed:", "").Trim();
                return $"Unable to create event: {cleanMessage}";
            }
            else if (technicalMessage.Contains("Update Failed:"))
            {
                string cleanMessage = technicalMessage.Replace("Update Failed:", "").Trim();
                return $"Unable to update event: {cleanMessage}";
            }
            else if (normalized.Contains("expects parameter") || normalized.Contains("parameter") && normalized.Contains("not supplied"))
            {
                return "A system error occurred while processing your request. Please try again.";
            }
            else if (normalized.Contains("date") && (normalized.Contains("past") || normalized.Contains("future") || normalized.Contains("invalid date")) || 
                     normalized.Contains("time") && (normalized.Contains("past") || normalized.Contains("future") || normalized.Contains("invalid time")))
            {
                return "Please check the event date and time. Events cannot be scheduled in the past.";
            }
            else if (normalized.Contains("volunteer") && (normalized.Contains("needed") || normalized.Contains("requested")))
            {
                return "Please ensure volunteer numbers are valid (positive numbers, needed ≤ requested).";
            }
            else if (normalized.Contains("group") || normalized.Contains("groupid"))
            {
                return "Please select a valid group for this event.";
            }
            else if (normalized.Contains("not found"))
            {
                return "Event not found. The event may have been deleted or modified by another user.";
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
// Creator:        Edward McKeown
// Created:        03/07/2026
// Summary:        MVC Controller for Walk-In Period pages. Handles Index (list/filter),
//                 Detail, Create, Edit, Deactivate, Activate, and CloseEarly actions.
//                 Uses IWalkInPeriodManager and IServiceProviderManager from the
//                 logic layer. Views live in Views/Pages/WalkIn/.
// Last Updated By: Edward McKeown
// Last Updated:    03/09/2026
// What Was Changed: Added [Authorize] at the controller level so all actions require
//                   login. Index and Detail are open to any authenticated user;
//                   Create, Edit, Deactivate, Activate, and CloseEarly require
//                   Admin, Manager, or ServiceProvider role. This mirrors the WPF
//                   mnuWalkInPeriodListPage / mnuManageWalkInPeriodPage authentication
//                   checks in MainWindow.xaml.cs.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: MVC Controller for Walk-In Period pages. All actions require an
    ///          authenticated user ([Authorize] at controller level). Write actions
    ///          additionally require Admin, Manager, or ServiceProvider role.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/09/2026
    /// What Was Changed: Added controller-level [Authorize]. Read actions (Index, Detail)
    ///                   are open to any authenticated user. Write actions retain their
    ///                   individual [Authorize(Roles = "...")] constraints.
    /// </summary>
    [Authorize]
    public class WalkInController : Controller
    {
        private readonly IWalkInPeriodManager _walkInPeriodManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly ILogger<WalkInController> _logger;

        public WalkInController(
            IWalkInPeriodManager walkInPeriodManager,
            IServiceProviderManager serviceProviderManager,
            ILogger<WalkInController> logger)
        {
            _walkInPeriodManager = walkInPeriodManager;
            _serviceProviderManager = serviceProviderManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SP-14 / CRS-SP-15  —  Index: View All + Filter
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads walk-in periods, optionally scoped to a provider.
        ///          Uses GetFilteredWalkInPeriods when filter params are present,
        ///          otherwise GetAllWalkInPeriodsByProvider. Passes a
        ///          WalkInIndexViewModel to the view.
        ///          Requires authentication (controller-level [Authorize]).
        ///          Route: /WalkIn/Index  (or /WalkIn)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Authentication now enforced via controller-level [Authorize].
        /// </summary>
        [HttpGet]
        public IActionResult Index(string providerId, string serviceTypeFilter,
                                   string urgencyFilter, DateTime? dateFilter,
                                   string activeFilter = "active")
        {
            var vm = new WalkInIndexViewModel
            {
                ProviderId = providerId,
                ServiceTypeFilter = serviceTypeFilter,
                UrgencyFilter = urgencyFilter,
                DateFilter = dateFilter,
                ActiveFilter = activeFilter
            };

            try
            {
                // Resolve provider display name for breadcrumb / banner
                if (!string.IsNullOrWhiteSpace(providerId))
                {
                    var provider = _serviceProviderManager.GetServiceProviderById(providerId);
                    vm.ProviderName = provider?.OrganizationName;
                }

                // Determine active bool? for logic layer
                bool? activeBool = activeFilter switch
                {
                    "inactive" => false,
                    "all" => null,
                    _ => true
                };

                // Use filtered query when a provider is specified
                List<WalkInPeriod> all;
                if (!string.IsNullOrWhiteSpace(providerId))
                {
                    all = _walkInPeriodManager.GetFilteredWalkInPeriods(
                        providerId,
                        walkInServiceType: serviceTypeFilter,
                        urgencyLevel: urgencyFilter,
                        serviceDate: dateFilter,
                        active: activeBool);
                }
                else
                {
                    // No provider scope — load all then filter in memory
                    // (logic layer GetFilteredWalkInPeriods requires a providerID)
                    all = new List<WalkInPeriod>();
                    var providers = _serviceProviderManager
                        .GetFilteredServiceProviders(serviceType: "Walk-in", active: true);

                    foreach (var p in providers)
                        all.AddRange(_walkInPeriodManager.GetAllWalkInPeriodsByProvider(p.ProviderID));

                    // Apply in-memory filters when browsing across all providers
                    if (!string.IsNullOrWhiteSpace(serviceTypeFilter))
                        all = all.Where(p => p.WalkInServiceType == serviceTypeFilter).ToList();
                    if (!string.IsNullOrWhiteSpace(urgencyFilter))
                        all = all.Where(p => p.UrgencyLevel == urgencyFilter).ToList();
                    if (dateFilter.HasValue)
                        all = all.Where(p => p.ServiceDate.Date == dateFilter.Value.Date).ToList();
                    if (activeBool.HasValue)
                        all = all.Where(p => p.Active == activeBool.Value).ToList();
                }

                // Populate service type dropdown from result set
                vm.ServiceTypes = all.Select(p => p.WalkInServiceType)
                                     .Where(t => !string.IsNullOrWhiteSpace(t))
                                     .Distinct().OrderBy(t => t).ToList();

                vm.Periods = all.OrderBy(p => p.ServiceDate)
                                .ThenBy(p => p.StartTime)
                                .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading walk-in periods");
                TempData["ErrorMessage"] = $"Failed to load walk-in periods: {ex.Message}";
            }

            return View("~/Views/Pages/WalkIn/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-16  —  Detail: View Single Period
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads a single walk-in period by PeriodID and passes the
        ///          domain object directly to the read-only detail view.
        ///          Requires authentication (controller-level [Authorize]).
        ///          Route: /WalkIn/Detail/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Authentication now enforced via controller-level [Authorize].
        /// </summary>
        [HttpGet]
        public IActionResult Detail(string id)
        {
            try
            {
                var period = _walkInPeriodManager.GetWalkInPeriodById(id);
                if (period == null)
                {
                    TempData["ErrorMessage"] = "Walk-in period not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/WalkIn/Detail.cshtml", period);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading walk-in period {Id}", id);
                TempData["ErrorMessage"] = $"Failed to load period: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // CRS-SP-13  —  Create
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Returns a blank Manage form pre-filled from the provider
        ///          profile where possible. Mirrors WPF PreFillFromProviderProfile.
        ///          Route: /WalkIn/Create?providerId={id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult Create(string providerId)
        {
            var vm = new WalkInManageViewModel
            {
                ProviderID = providerId ?? string.Empty,
                ServiceDate = DateTime.Today,
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };

            if (!string.IsNullOrWhiteSpace(providerId))
                PreFillFromProvider(vm, providerId);

            return View("~/Views/Pages/WalkIn/Manage.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Validates the form, maps to a domain object, calls
        ///          CreateWalkInPeriod, and redirects to Detail on success.
        ///          Route: POST /WalkIn/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(WalkInManageViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Pages/WalkIn/Manage.cshtml", vm);

            try
            {
                var created = _walkInPeriodManager.CreateWalkInPeriod(vm.ToDomain());
                TempData["SuccessMessage"] = $"Walk-in period '{created.ServiceName}' created successfully!";
                return RedirectToAction(nameof(Detail), new { id = created.PeriodID });
            }
            catch (ValidationException vex)
            {
                ModelState.AddModelError(string.Empty, vex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating walk-in period");
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
            }

            return View("~/Views/Pages/WalkIn/Manage.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-17  —  Edit
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads the existing period into the Manage form ViewModel
        ///          for editing.
        ///          Route: /WalkIn/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult Edit(string id)
        {
            try
            {
                var period = _walkInPeriodManager.GetWalkInPeriodById(id);
                if (period == null)
                {
                    TempData["ErrorMessage"] = "Walk-in period not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/WalkIn/Manage.cshtml",
                            WalkInManageViewModel.FromDomain(period));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading walk-in period for edit {Id}", id);
                TempData["ErrorMessage"] = $"Could not load period: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Validates the form, loads original for optimistic concurrency,
        ///          calls UpdateWalkInPeriod, and redirects to Detail on success.
        ///          Route: POST /WalkIn/Edit
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(WalkInManageViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Pages/WalkIn/Manage.cshtml", vm);

            try
            {
                var original = _walkInPeriodManager.GetWalkInPeriodById(vm.PeriodID);
                var updated = vm.ToDomain();

                var result = _walkInPeriodManager.UpdateWalkInPeriod(original, updated);
                TempData["SuccessMessage"] = $"'{result.ServiceName}' has been updated.";
                return RedirectToAction(nameof(Detail), new { id = result.PeriodID });
            }
            catch (ValidationException vex)
            {
                ModelState.AddModelError(string.Empty, vex.Message);
            }
            catch (InvalidOperationException ioex)
            {
                ModelState.AddModelError(string.Empty, ioex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating walk-in period {Id}", vm.PeriodID);
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
            }

            return View("~/Views/Pages/WalkIn/Manage.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-18  —  Deactivate / CloseEarly / Activate
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Deactivates a walk-in period using the reason, timing,
        ///          and notes submitted from the deactivation panel on the Manage view.
        ///          Route: POST /WalkIn/Deactivate
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Deactivate(string periodId, string deactivationReason,
                                        string deactivationTiming, string deactivationNotes)
        {
            if (string.IsNullOrWhiteSpace(deactivationReason))
            {
                TempData["ErrorMessage"] = "A deactivation reason is required.";
                return RedirectToAction(nameof(Edit), new { id = periodId });
            }

            try
            {
                _walkInPeriodManager.DeactivateWalkInPeriod(
                    periodId,
                    deactivationReason,
                    deactivationNotes ?? string.Empty,
                    deactivationTiming ?? "Immediate");

                TempData["SuccessMessage"] = "Walk-in period has been deactivated.";
                return RedirectToAction(nameof(Detail), new { id = periodId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating walk-in period {Id}", periodId);
                TempData["ErrorMessage"] = $"Could not deactivate period: {ex.Message}";
                return RedirectToAction(nameof(Edit), new { id = periodId });
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Closes a walk-in period early from the Detail view.
        ///          Uses "Closed Early" reason and Immediate timing.
        ///          Route: POST /WalkIn/CloseEarly/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult CloseEarly(string id)
        {
            try
            {
                _walkInPeriodManager.DeactivateWalkInPeriod(
                    id,
                    reason: "Closed Early",
                    notes: "Period closed early via web interface.",
                    timing: "Immediate");

                TempData["SuccessMessage"] = "Walk-in period has been closed.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing walk-in period {Id}", id);
                TempData["ErrorMessage"] = $"Could not close period: {ex.Message}";
            }
            return RedirectToAction(nameof(Detail), new { id });
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Reactivates a previously deactivated walk-in period
        ///          and redirects back to Detail.
        ///          Route: POST /WalkIn/Activate/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Activate(string id)
        {
            try
            {
                _walkInPeriodManager.ActivateWalkInPeriod(id);
                TempData["SuccessMessage"] = "Walk-in period has been reactivated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating walk-in period {Id}", id);
                TempData["ErrorMessage"] = $"Could not reactivate period: {ex.Message}";
            }
            return RedirectToAction(nameof(Detail), new { id });
        }

        // =====================================================================
        // Private Helpers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Pre-fills a WalkInManageViewModel from the provider's profile
        ///          fields. Mirrors the WPF PreFillFromProviderProfile behaviour.
        ///          Silently ignores failures — pre-fill is best-effort.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PreFillFromProvider(WalkInManageViewModel vm, string providerId)
        {
            try
            {
                var provider = _serviceProviderManager.GetServiceProviderById(providerId);
                if (provider == null) return;

                vm.AppointmentLocation = provider.Address;
                vm.City = provider.City;
                vm.State = provider.State;
                vm.ZipCode = provider.ZipCode;
                vm.Phone = provider.PhoneNumber;
                vm.Email = provider.Email;
                vm.ServiceAreas = provider.ServiceAreas;
                vm.EligibilityRequirements = provider.EligibilityRequirements;
                vm.BeforeInstructions = provider.BeforeInstructions;
                vm.DuringInstructions = provider.DuringInstructions;
                vm.AfterInstructions = provider.AfterInstructions;
                vm.OnlineBooking = provider.OnlineBooking;
                vm.PhoneCheckIn = provider.PhoneCheckIn;
                vm.OnlineQueueSystem = provider.OnlineQueueSystem;
                vm.RecommendedArrivalWindow = provider.RecommendedArrivalWindow;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Pre-fill from provider {Id} failed silently", providerId);
            }
        }
    }
}
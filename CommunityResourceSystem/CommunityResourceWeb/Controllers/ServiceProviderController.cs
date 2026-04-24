// Creator:        Edward McKeown
// Created:        03/07/2026
// Summary:        MVC Controller for Service Provider pages. Handles Index (list/filter),
//                 Detail, Create, Edit, Deactivate, and Activate actions. Uses
//                 IServiceProviderManager from the logic layer. Views live in
//                 Views/Pages/ServiceProviders/.
// Last Updated By: Edward McKeown
// Last Updated:    03/09/2026
// What Was Changed: Added [Authorize] at the controller level so all actions require
//                   login. Index and Detail are read-only (any authenticated user);
//                   Create, Edit, Deactivate, and Activate are Admin/Manager only.
//                   This mirrors the WPF mnuViewAllProviders / mnuCreateProvider
//                   authentication checks in MainWindow.xaml.cs.
// Last Updated By: Edward McKeown
// Last Updated:    04/17/2026
// What Was Changed: Injected IUserManager to support assigned user dropdown on Create/Edit.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: MVC Controller for Service Provider pages. All actions require an
    ///          authenticated user ([Authorize] at controller level). Write actions
    ///          additionally require Admin or Manager role.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/09/2026
    /// What Was Changed: Added controller-level [Authorize]. Read actions (Index, Detail)
    ///                   are open to any authenticated user. Write actions retain their
    ///                   individual [Authorize(Roles = "Admin,Manager")] constraints.
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/17/2026
    /// What Was Changed: Injected IUserManager to support assigned user dropdown on Create/Edit.
    /// </summary>
    [Authorize]
    public class ServiceProviderController : Controller
    {
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IUserManager _userManager;
        private readonly ILogger<ServiceProviderController> _logger;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Constructor with constructor injection per n-tier rules.
        ///          Accepts IServiceProviderManager, IUserManager, and ILogger.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Added IUserManager parameter to support assigned user
        ///                   dropdown population on Create and Edit actions.
        /// </summary>
        public ServiceProviderController(
            IServiceProviderManager serviceProviderManager,
            IUserManager userManager,
            ILogger<ServiceProviderController> logger)
        {
            _serviceProviderManager = serviceProviderManager;
            _userManager = userManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SP-11 / CRS-SP-12  —  Index: View All + Filter
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads all service providers and applies search/filter
        ///          parameters passed via query string. Populates dropdown options
        ///          from the full unfiltered data set before filtering.
        ///          Requires authentication (controller-level [Authorize]).
        ///          Route: /ServiceProvider/Index  (or /ServiceProvider)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Authentication now enforced via controller-level [Authorize].
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: Changes internal error message to friendly message for user
        /// </summary>
        [HttpGet]
        public IActionResult Index(string searchText, string serviceType,
                                   string city, string activeFilter = "active")
        {
            var vm = new ServiceProviderIndexViewModel
            {
                SearchText = searchText,
                ServiceType = serviceType,
                City = city,
                ActiveFilter = activeFilter
            };

            try
            {
                var all = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Select(ServiceProviderViewModel.FromServiceProvider)
                    .ToList();

                // Populate filter dropdown data from full set
                vm.ServiceTypes = all.Select(p => p.ServiceType)
                                     .Where(t => !string.IsNullOrWhiteSpace(t))
                                     .Distinct().OrderBy(t => t).ToList();

                vm.Cities = all.Select(p => p.City)
                               .Where(c => !string.IsNullOrWhiteSpace(c))
                               .Distinct().OrderBy(c => c).ToList();

                // Apply active/inactive filter
                IEnumerable<ServiceProviderViewModel> filtered = activeFilter switch
                {
                    "inactive" => all.Where(p => !p.Active),
                    "all" => all,
                    _ => all.Where(p => p.Active)
                };

                // Apply service type filter
                if (!string.IsNullOrWhiteSpace(serviceType))
                    filtered = filtered.Where(p => p.ServiceType == serviceType);

                // Apply city filter
                if (!string.IsNullOrWhiteSpace(city))
                    filtered = filtered.Where(p => p.City == city);

                // Apply text search across name, contact, email, city
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var q = searchText.Trim().ToLower();
                    filtered = filtered.Where(p =>
                        (p.OrganizationName?.ToLower().Contains(q) ?? false) ||
                        (p.ContactName?.ToLower().Contains(q) ?? false) ||
                        (p.Email?.ToLower().Contains(q) ?? false) ||
                        (p.City?.ToLower().Contains(q) ?? false));
                }

                vm.Providers = filtered.OrderBy(p => p.OrganizationName).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service providers");
                TempData["ErrorMessage"] = "Failed to load service providers.";
            }

            return View("~/Views/Pages/ServiceProvider/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-10  —  Detail: View Single Provider
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads a single service provider by ID and passes the
        ///          domain object directly to the detail view (read-only).
        ///          Requires authentication (controller-level [Authorize]).
        ///          Route: /ServiceProvider/Detail/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Authentication now enforced via controller-level [Authorize].
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: Changes internal error message to friendly message for user
        /// </summary>
        [HttpGet]
        public IActionResult Detail(string id)
        {
            try
            {
                var provider = _serviceProviderManager.GetServiceProviderById(id);
                if (provider == null)
                {
                    TempData["ErrorMessage"] = "Service provider not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/ServiceProvider/Detail.cshtml", provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading provider {Id}", id);
                TempData["ErrorMessage"] = "Failed to load provider.";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // CRS-SP-08  —  Create
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Returns a blank create form with a populated user dropdown
        ///          so the admin can assign a user account to the new provider.
        ///          Admin/Manager only.
        ///          Route: /ServiceProvider/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Added AvailableUsers population via IUserManager so the
        ///                   admin can select the assigned user account from a dropdown
        ///                   rather than entering a raw UserID.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Create()
        {
            var vm = new ServiceProviderFormViewModel();
            vm.AvailableUsers = _userManager.GetUsers()
                .Select(u => new SelectListItem
                {
                    Value = u.UserID,
                    Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                })
                .ToList();
            return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Validates the form ViewModel, maps AssignedUserID to the
        ///          domain UserID, calls CreateServiceProvider, and redirects to Detail
        ///          on success. Repopulates AvailableUsers dropdown on validation failure.
        ///          Admin/Manager only.
        ///          Route: POST /ServiceProvider/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Replaced admin claims-based UserID assignment with
        ///                   AssignedUserID from the admin's dropdown selection.
        ///                   Added AvailableUsers repopulation on both validation
        ///                   failure and exception paths.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceProviderFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableUsers = _userManager.GetUsers()
                    .Select(u => new SelectListItem
                    {
                        Value = u.UserID,
                        Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                    })
                    .ToList();
                return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
            }

            try
            {
                var domain = vm.ToDomain();
                // UserID comes from the admin's selection, not the admin's own claims
                domain.UserID = vm.AssignedUserID;

                var created = _serviceProviderManager.CreateServiceProvider(domain);
                TempData["SuccessMessage"] = $"Service provider '{created.OrganizationName}' created successfully!";
                return RedirectToAction(nameof(Detail), new { id = created.ProviderID });
            }
            catch (ValidationException vex)
            {
                ModelState.AddModelError(string.Empty, vex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating provider");
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
            }

            vm.AvailableUsers = _userManager.GetUsers()
                .Select(u => new SelectListItem
                {
                    Value = u.UserID,
                    Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                })
                .ToList();
            return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-09  —  Edit
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: GET — Loads the existing provider into the form ViewModel for editing.
        ///          Populates AvailableUsers dropdown and pre-selects the current owner
        ///          via AssignedUserID. Admin/Manager only.
        ///          Route: /ServiceProvider/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Added AvailableUsers population and AssignedUserID
        ///                   pre-selection so the admin can view and change the
        ///                   assigned user account on edit.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(string id)
        {
            try
            {
                var provider = _serviceProviderManager.GetServiceProviderById(id);
                if (provider == null)
                {
                    TempData["ErrorMessage"] = "Provider not found.";
                    return RedirectToAction(nameof(Index));
                }
                var vm = ServiceProviderFormViewModel.FromDomain(provider);
                vm.AvailableUsers = _userManager.GetUsers()
                    .Select(u => new SelectListItem
                    {
                        Value = u.UserID,
                        Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                    })
                    .ToList();
                return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading provider for edit {Id}", id);
                TempData["ErrorMessage"] = $"Could not load provider: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Validates the form, maps AssignedUserID to the domain UserID,
        ///          calls UpdateServiceProvider, and redirects to Detail on success.
        ///          Repopulates AvailableUsers dropdown on validation failure or exception.
        ///          Admin/Manager only.
        ///          Route: POST /ServiceProvider/Edit
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Added AssignedUserID-to-UserID mapping on update.
        ///                   Added AvailableUsers repopulation on validation failure
        ///                   and exception paths to prevent empty dropdown on re-render.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ServiceProviderFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableUsers = _userManager.GetUsers()
                    .Select(u => new SelectListItem
                    {
                        Value = u.UserID,
                        Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                    })
                    .ToList();
                return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
            }

            try
            {
                var original = _serviceProviderManager.GetServiceProviderById(vm.ProviderID);
                var updated = vm.ToDomain();
                updated.UserID = vm.AssignedUserID;

                _serviceProviderManager.UpdateServiceProvider(original, updated);
                TempData["SuccessMessage"] = $"'{vm.OrganizationName}' has been updated.";
                return RedirectToAction(nameof(Detail), new { id = vm.ProviderID });
            }
            catch (ValidationException vex)
            {
                ModelState.AddModelError(string.Empty, vex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating provider {Id}", vm.ProviderID);
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
            }

            vm.AvailableUsers = _userManager.GetUsers()
                .Select(u => new SelectListItem
                {
                    Value = u.UserID,
                    Text = $"{u.GivenName} {u.FamilyName} ({u.Email})"
                })
                .ToList();
            return View("~/Views/Pages/ServiceProvider/CreateEdit.cshtml", vm);
        }

        // =====================================================================
        // CRS-SP-18  —  Deactivate / Activate
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Deactivates the specified service provider and redirects
        ///          back to Detail. Admin/Manager only.
        ///          Route: POST /ServiceProvider/Deactivate/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Deactivate(string id)
        {
            try
            {
                _serviceProviderManager.DeactivateServiceProvider(id, "Deactivated via web interface", string.Empty);
                TempData["SuccessMessage"] = "Service provider has been deactivated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating provider {Id}", id);
                TempData["ErrorMessage"] = $"Could not deactivate provider: {ex.Message}";
            }
            return RedirectToAction(nameof(Detail), new { id });
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: POST — Reactivates the specified service provider and redirects
        ///          back to Detail. Admin/Manager only.
        ///          Route: POST /ServiceProvider/Activate/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Activate(string id)
        {
            try
            {
                _serviceProviderManager.ActivateServiceProvider(id);
                TempData["SuccessMessage"] = "Service provider has been reactivated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating provider {Id}", id);
                TempData["ErrorMessage"] = $"Could not reactivate provider: {ex.Message}";
            }
            return RedirectToAction(nameof(Detail), new { id });
        }
    }
}
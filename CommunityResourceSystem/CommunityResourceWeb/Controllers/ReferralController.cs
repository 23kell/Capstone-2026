// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        MVC Controller for Referral pages (CRS-SYS-55).
//                 Handles Create (GET form + POST submit). Requires authentication —
//                 the actor is a Service Referral Employee (social worker / case manager).
//                 Views live in Views/Pages/Referral/.
// Last Updated By: Edward McKeown
// Last Updated:    03/20/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: MVC Controller for CRS-SYS-55 (Create a Referral Entry for a Client).
    ///          All actions require authentication. Create GET returns the blank form;
    ///          Create POST validates, maps to the domain object, and calls AddReferral.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [Authorize]
    public class ReferralController : Controller
    {
        private readonly IReferralManager _referralManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly ILogger<ReferralController> _logger;

        public ReferralController(
            IReferralManager referralManager,
            IServiceProviderManager serviceProviderManager,
            ILogger<ReferralController> logger)
        {
            _referralManager = referralManager;
            _serviceProviderManager = serviceProviderManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SYS-55  —  Create: GET (blank form)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Returns the blank Create Referral form pre-populated
        ///          with the active service provider list for the dropdown.
        ///          Maps to CRS-SYS-55 Normal Flow steps 2–3.
        ///          Route: /Referral/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new ReferralCreateViewModel();
            LoadProviders(vm);
            return View("~/Views/Pages/Referral/Create.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-55  —  Create: POST (submit form)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: POST — Validates the submitted referral form, maps to the
        ///          Referral domain object, calls ReferralManager.AddReferral,
        ///          and redirects to a confirmation view on success.
        ///          Maps to CRS-SYS-55 Normal Flow steps 7–9.
        ///          Route: POST /Referral/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReferralCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                LoadProviders(vm);
                return View("~/Views/Pages/Referral/Create.cshtml", vm);
            }

            try
            {
                // Get the current user's ID from the auth cookie claim
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                var referral = new Referral
                {
                    UserID = userID,
                    ProviderID = vm.ProviderID,
                    Title = vm.Title.Trim(),
                    Description = vm.Description?.Trim() ?? string.Empty,
                    Status = "Submitted",
                    Priority = vm.Priority,
                    ReferredGivenName = vm.ReferredGivenName.Trim(),
                    ReferredFamilyName = vm.ReferredFamilyName.Trim(),
                    ReferredEmail = vm.ReferredEmail?.Trim() ?? string.Empty,
                    ReferredPhone = vm.ReferredPhone?.Trim() ?? string.Empty,
                    PreferredContactMethod = vm.PreferredContactMethod ?? string.Empty,
                    Considerations = vm.Considerations?.Trim() ?? string.Empty,
                    IsVeteran = vm.IsVeteran,
                    HasDisability = vm.HasDisability,
                    IsSenior = vm.IsSenior
                };

                int newID = _referralManager.AddReferral(referral);

                TempData["SuccessMessage"] =
                    $"Referral submitted successfully. Reference ID: {newID}";

                return RedirectToAction(nameof(Confirmation),
                    new { id = newID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating referral");
                ModelState.AddModelError(string.Empty,
                    $"Unable to submit referral: {ex.Message}");
                LoadProviders(vm);
                return View("~/Views/Pages/Referral/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-55  —  Confirmation
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Displays a submission confirmation page with the
        ///          generated referral ID. Maps to CRS-SYS-55 Normal Flow step 9.
        ///          Route: /Referral/Confirmation/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Confirmation(int id)
        {
            return View("~/Views/Pages/Referral/Confirmation.cshtml", id);
        }

        // =====================================================================
        // Private helpers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Populates the Providers list on the ViewModel for the dropdown.
        ///          Silently catches errors so a provider-load failure doesn't
        ///          prevent the form from rendering.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadProviders(ReferralCreateViewModel vm)
        {
            try
            {
                vm.Providers = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Where(p => p.Active)
                    .OrderBy(p => p.OrganizationName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load providers for referral form");
                vm.Providers = new List<DataDomain.ServiceProvider>();
            }
        }

        // =====================================================================
        // CRS-SYS-56  —  My Referrals: List view
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads all referrals submitted by the logged-in user,
        ///          newest first. Maps to CRS-SYS-56 Normal Flow steps 2–4.
        ///          Route: /Referral/MyReferrals
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult MyReferrals()
        {
            ViewData["ActivePage"] = "MyReferrals";
            var vm = new ReferralListViewModel();
            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                var referrals = _referralManager.GetReferralsByUser(userID);

                // Enrich with provider name where possible
                vm.ReferralCards = referrals
                    .Select(r => new ReferralListCardViewModel(r,
                        TryGetProviderName(r.ProviderID)))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading referral list");
                TempData["ErrorMessage"] =
                    $"Unable to load referrals: {ex.Message}";
            }

            return View("~/Views/Pages/Referral/MyReferrals.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-49  —  Detail: View single referral status and details
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads a single referral by ID and enforces ownership —
        ///          a user may only view their own referrals.
        ///          Maps to CRS-SYS-49 Normal Flow steps 6–7.
        ///          Route: /Referral/Detail/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/17/2026
        /// What Was Changed: Now sends referral id in ViewBag.ReferralID
        /// </summary>
        [HttpGet]
        public IActionResult Detail(int id)
        {
            try
            {
                ViewBag.ReferralID = id;
                var referral = _referralManager.GetReferralById(id);

                // Access control — users may only see their own referrals
                // (CRS-SYS-49 exception: system denies access to another user's referral)
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                if (!User.IsInRole("Admin") &&
                    !User.IsInRole("Manager") &&
                    referral.UserID != userID)
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to view this referral.";
                    return RedirectToAction(nameof(MyReferrals));
                }

                var providerName = TryGetProviderName(referral.ProviderID);
                var vm = new ReferralDetailViewModel(referral, providerName);

                return View("~/Views/Pages/Referral/Detail.cshtml", vm);
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] = "Referral not available.";
                return RedirectToAction(nameof(MyReferrals));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading referral detail {Id}", id);
                TempData["ErrorMessage"] = $"Failed to load referral: {ex.Message}";
                return RedirectToAction(nameof(MyReferrals));
            }
        }
        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/17/2026
        /// Summary: Shows the initial edit form populated
        ///          with the chosen referral's details
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="id">The id of the referral to edit</param>
        /// <returns>The edit page with the referral details</returns>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var referral = _referralManager.GetReferralById(id);
                ReferralCreateViewModel vm = new ReferralCreateViewModel()
                {
                    ProviderID = referral.ProviderID,
                    Title = referral.Title,
                    Description = referral.Description,
                    Priority = referral.Priority,
                    ReferredGivenName = referral.ReferredGivenName,
                    ReferredFamilyName = referral.ReferredFamilyName,
                    ReferredEmail = referral.ReferredEmail,
                    ReferredPhone = referral.ReferredPhone,
                    PreferredContactMethod = referral.PreferredContactMethod,
                    Considerations = referral.Considerations,
                    IsVeteran = referral.IsVeteran,
                    HasDisability = referral.HasDisability,
                    IsSenior = referral.IsSenior
                };
                LoadProviders(vm);
                ViewBag.ReferralID = referral.ReferralID;
                return View("~/Views/Pages/Referral/Edit.cshtml", vm);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Referral";
                ViewBag.Action = "MyReferrals";
                ViewBag.LinkText = "Return to Referral List";
                return RedirectToAction("Error");
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/17/2026
        /// Summary: If input has no errors, updates the referral and returns
        ///          user to the detail page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="id">The id of the referral being edited</param>
        /// <param name="vm">The view model of the referral to save</param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Edit(int id, ReferralCreateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Get the current user's ID from the auth cookie claim
                    var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                                 ?? string.Empty;

                    var referral = new Referral
                    {
                        UserID = userID,
                        ProviderID = vm.ProviderID,
                        Title = vm.Title.Trim(),
                        Description = vm.Description?.Trim() ?? string.Empty,
                        Status = "Submitted",
                        Priority = vm.Priority,
                        ReferredGivenName = vm.ReferredGivenName.Trim(),
                        ReferredFamilyName = vm.ReferredFamilyName.Trim(),
                        ReferredEmail = vm.ReferredEmail?.Trim() ?? string.Empty,
                        ReferredPhone = vm.ReferredPhone?.Trim() ?? string.Empty,
                        PreferredContactMethod = vm.PreferredContactMethod ?? string.Empty,
                        Considerations = vm.Considerations?.Trim() ?? string.Empty,
                        IsVeteran = vm.IsVeteran,
                        HasDisability = vm.HasDisability,
                        IsSenior = vm.IsSenior
                    };
                    if (_referralManager.UpdateReferral(referral, id))
                    {
                        TempData["SuccessMessage"] = "Successfully updated referral";
                        return RedirectToAction("Detail", new { id = id });
                    }
                    else
                    {
                        LoadProviders(vm);
                        TempData["ErrorMessage"] = "Failed to save changes. Please try again later.";
                        return View("~/Views/Pages/Referral/Edit.cshtml", vm);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Exception = ex;
                    ViewBag.Controller = "Referral";
                    ViewBag.Action = "MyReferrals";
                    ViewBag.LinkText = "Return to Referral List";
                    return RedirectToAction("Error");
                }
            }
            else
            {
                LoadProviders(vm);
                ViewBag.ReferralID = id;
                return View("~/Views/Pages/Referral/Edit.cshtml", vm);
            }
        }

        // ─── additional private helper ────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Attempts to resolve a ProviderID to an OrganizationName.
        ///          Returns the ProviderID itself if lookup fails — so the page
        ///          always has something to show rather than crashing.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string TryGetProviderName(string providerID)
        {
            try
            {
                var p = _serviceProviderManager.GetServiceProviderById(providerID);
                return p?.OrganizationName ?? providerID;
            }
            catch
            {
                return providerID;
            }
        }
    }
}
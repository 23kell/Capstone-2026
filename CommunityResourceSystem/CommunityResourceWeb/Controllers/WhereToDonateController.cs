using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using CommunityResourceWeb.Models;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: Controller for "Where to Donate" page displaying service provider cards
    ///          with filtering, search, and donation initiation capabilities.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/14/2026
    /// What Was Changed: Removed [Authorize] to allow guest access
    /// </summary>
    [AllowAnonymous]
    public class WhereToDonateController : Controller
    {
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IDonationManager _donationManager;
        private readonly ILogger<WhereToDonateController> _logger;

        /// <summary>
        /// Constructor for WhereToDonateController with dependency injection.
        /// </summary>
        /// <param name="serviceProviderManager">The service provider manager service</param>
        /// <param name="donationManager">The donation manager service</param>
        /// <param name="logger">Logger instance</param>
        public WhereToDonateController(IServiceProviderManager serviceProviderManager, 
                                     IDonationManager donationManager,
                                     ILogger<WhereToDonateController> logger)
        {
            _serviceProviderManager = serviceProviderManager;
            _donationManager = donationManager;
            _logger = logger;
        }

        /// <summary>
        /// Displays the "Where to Donate" page with service provider cards.
        /// </summary>
        /// <param name="category">Optional category filter</param>
        /// <param name="search">Optional search term</param>
        /// <returns>View with filtered service providers</returns>
        public IActionResult Index(string? category = null, string? search = null)
        {
            try
            {
                ViewData["ActivePage"] = "WhereToDonate";
                
                var allProviders = _serviceProviderManager.GetAllServiceProviders();
                var filteredProviders = FilterProviders(allProviders, category, search);

                var viewModel = new WhereToDonateViewModel
                {
                    ServiceProviders = filteredProviders,
                    SelectedCategory = category,
                    SearchTerm = search,
                    Categories = GetProviderCategories(allProviders)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service providers");
                TempData["ErrorMessage"] = "Unable to load service providers. Please try again.";
                return View(new WhereToDonateViewModel());
            }
        }

        /// <summary>
        /// Displays details for a specific service provider.
        /// </summary>
        /// <param name="id">The service provider ID</param>
        /// <returns>View with provider details</returns>
        public IActionResult Details(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                ViewData["ActivePage"] = "WhereToDonate";
                var provider = _serviceProviderManager.GetServiceProviderById(id);
                
                if (provider == null)
                {
                    return NotFound();
                }

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving provider details for ID: {ProviderID}", id);
                TempData["ErrorMessage"] = "Unable to retrieve provider details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Redirects to donation creation page with pre-selected provider.
        /// </summary>
        /// <param name="providerId">The provider ID to pre-select</param>
        /// <returns>Redirect to donation creation page</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DonateNow(string providerId)
        {
            try
            {
                if (string.IsNullOrEmpty(providerId))
                {
                    TempData["ErrorMessage"] = "Please select a service provider.";
                    return RedirectToAction(nameof(Index));
                }

                var provider = _serviceProviderManager.GetServiceProviderById(providerId);
                if (provider == null)
                {
                    TempData["ErrorMessage"] = "Selected service provider not found.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = $"Selected {provider.OrganizationName} for donation.";
                return RedirectToAction("Create", "Donation", new { providerID = providerId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating donation for provider ID: {ProviderID}", providerId);
                TempData["ErrorMessage"] = "Unable to initiate donation. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Filters service providers based on category and search term.
        /// </summary>
        /// <param name="providers">List of all providers</param>
        /// <param name="category">Category filter</param>
        /// <param name="search">Search term</param>
        /// <returns>Filtered list of providers</returns>
        private List<DataDomain.ServiceProvider> FilterProviders(List<DataDomain.ServiceProvider> providers, string? category, string? search)
        {
            var filtered = providers;

            if (!string.IsNullOrEmpty(category))
            {
                filtered = filtered.Where(p => p.ServiceType?.Equals(category, StringComparison.OrdinalIgnoreCase) == true).ToList();
            }

            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                filtered = filtered.Where(p => 
                    p.OrganizationName.ToLower().Contains(searchLower) ||
                    (p.Description?.ToLower().Contains(searchLower) == true) ||
                    (p.Address?.ToLower().Contains(searchLower) == true) ||
                    (p.City?.ToLower().Contains(searchLower) == true)).ToList();
            }

            return filtered;
        }

        /// <summary>
        /// Gets unique categories from service providers.
        /// </summary>
        /// <param name="providers">List of providers</param>
        /// <returns>List of unique categories</returns>
        private List<string> GetProviderCategories(List<DataDomain.ServiceProvider> providers)
        {
            return providers
                .Where(p => !string.IsNullOrEmpty(p.ServiceType))
                .Select(p => p.ServiceType!)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
}

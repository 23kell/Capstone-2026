using Microsoft.AspNetCore.Mvc;
using LogicLayer;
using LogicLayerInterfaces;
using CommunityResourceWeb.Models;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Web controller for managing donation requirements.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    
    /// </summary>
    public class DonationRequirementController : Controller
    {
        private readonly IDonationRequirementManager _requirementManager;

        public DonationRequirementController(IDonationRequirementManager requirementManager)
        {
            _requirementManager = requirementManager;
        }

        /// <summary>
        /// Displays the main donation requirements page.
        
    /// </summary>
        /// <param name="category">Optional category filter</param>
        /// <param name="search">Optional search term</param>
        /// <returns>View with donation requirements</returns>
        public IActionResult Index(string? category, string? search)
        {
            try
            {
                ViewData["ActivePage"] = "DonationRequirements";
                ViewData["Title"] = "Requirements for Donations";

                var model = new DonationRequirementIndexViewModel();

                // Get all requirements
                var allRequirements = _requirementManager.GetAllDonationRequirements();
                
                // Apply filters
                if (!string.IsNullOrEmpty(category))
                {
                    allRequirements = allRequirements
                        .Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    allRequirements = allRequirements
                        .Where(r => r.Title.ToLower().Contains(searchLower) ||
                                   r.Description.ToLower().Contains(searchLower) ||
                                   (r.Requirements?.ToLower().Contains(searchLower) ?? false))
                        .ToList();
                }

                model.Requirements = allRequirements;
                model.SelectedCategory = category;
                model.SearchTerm = search;
                model.Categories = _requirementManager.GetDistinctCategories();

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading donation requirements.";
                return View("Error", ex);
            }
        }

        /// <summary>
        /// Displays details for a specific donation requirement.
        
    /// </summary>
        /// <param name="id">The requirement ID</param>
        /// <returns>View with requirement details</returns>
        public IActionResult Details(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                var requirement = _requirementManager.GetDonationRequirementByID(id);
                if (requirement == null)
                {
                    return NotFound();
                }

                ViewData["ActivePage"] = "DonationRequirements";
                ViewData["Title"] = requirement.Title;

                return View(requirement);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading requirement details.";
                return View("Error", ex);
            }
        }

        /// <summary>
        /// Displays the quickly perishable requirements (primary use case).
        
    /// </summary>
        /// <returns>View with quickly perishable requirements</returns>
        public IActionResult QuicklyPerishable()
        {
            try
            {
                ViewData["ActivePage"] = "DonationRequirements";
                ViewData["Title"] = "Quickly Perishable Goods Requirements";

                var requirements = _requirementManager.GetQuicklyPerishableRequirements();
                var model = new DonationRequirementIndexViewModel
                {
                    Requirements = requirements,
                    SelectedCategory = "Quickly Perishable",
                    Categories = _requirementManager.GetDistinctCategories()
                };

                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading quickly perishable requirements.";
                return View("Error", ex);
            }
        }

        /// <summary>
        /// API endpoint to get requirements filtered by category (for AJAX calls).
        
    /// </summary>
        /// <param name="category">The category to filter by</param>
        /// <returns>JSON result with filtered requirements</returns>
        [HttpGet]
        public IActionResult GetByCategory(string category)
        {
            try
            {
                if (string.IsNullOrEmpty(category))
                {
                    return Json(new { success = false, message = "Category is required." });
                }

                var requirements = _requirementManager.GetDonationRequirementsByCategory(category);
                return Json(new { success = true, data = requirements });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// API endpoint to search requirements (for AJAX calls).
        
    /// </summary>
        /// <param name="term">The search term</param>
        /// <returns>JSON result with matching requirements</returns>
        [HttpGet]
        public IActionResult Search(string term)
        {
            try
            {
                if (string.IsNullOrEmpty(term))
                {
                    return Json(new { success = false, message = "Search term is required." });
                }

                var requirements = _requirementManager.SearchDonationRequirements(term);
                return Json(new { success = true, data = requirements });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Downloads a PDF guide for a requirement.
        
    /// </summary>
        /// <param name="id">The requirement ID</param>
        /// <returns>File download result</returns>
        public IActionResult Download(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                var requirement = _requirementManager.GetDonationRequirementByID(id);
                if (requirement == null || string.IsNullOrEmpty(requirement.DownloadURL))
                {
                    return NotFound();
                }

                // For demo purposes, return a placeholder response
                // In production, this would return the actual PDF file
                TempData["InfoMessage"] = $"Download requested for: {requirement.DownloadURL}";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error downloading guide.";
                return View("Error", ex);
            }
        }
    }
}

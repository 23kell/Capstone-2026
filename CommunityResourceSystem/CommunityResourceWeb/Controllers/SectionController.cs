using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/06/2026
    /// Summary: MVC Controller for Section pages. Handles Index, Detail, Create, and Edit actions using manually created SectionManager and CourseManager instances instead of dependency injection.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/07/2026
    /// What Was Changed: Removed dependency injection for section and course managers, updated create/edit view paths, and replaced logger usage with local error logging.
    /// Last Updated By: Celeste Brammer
    /// Last Updated:    04/22/2026
    /// What Was Changed: Added methods to view section details and deactivate a section
    /// </summary>
    [Authorize]
    public class SectionController : Controller
    {
        private readonly ISectionManager _sectionManager = new SectionManager();
        private readonly ICourseManager _courseManager = new CourseManager();

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: Writes exception details to console output for development troubleshooting.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/06/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LogError(Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        // =====================================================================
        // SECTION-01 / SECTION-02  —  Index: View All + Filter
        // =====================================================================

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: GET — Loads all sections, optionally filters by course, active status, and search text, and returns the Index view.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Removed dependency injection dependency and retained section/course loading through local manager instances.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Index(string searchText, int? courseId, string activeFilter = "active")
        {
            var vm = new SectionIndexViewModel
            {
                SearchText = searchText,
                CourseId = courseId,
                ActiveFilter = activeFilter
            };

            try
            {
                var allSections = _sectionManager.SelectSections().ToList();
                var allCourses = _courseManager.GetAllActiveCourses().ToList();

                vm.Courses = allCourses;

                IEnumerable<SectionRequest> filtered = activeFilter switch
                {
                    "inactive" => allSections.Where(s => !s.Active),
                    "all" => allSections,
                    _ => allSections.Where(s => s.Active)
                };

                if (courseId.HasValue)
                {
                    filtered = filtered.Where(s => s.CourseId == courseId.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string q = searchText.Trim().ToLower();

                    filtered = filtered.Where(s =>
                        (s.SectionId?.ToLower().Contains(q) ?? false) ||
                        (s.SectionSummary?.ToLower().Contains(q) ?? false) ||
                        (s.SectionDetails?.ToLower().Contains(q) ?? false));
                }

                vm.Sections = filtered
                    .OrderBy(s => s.CourseId)
                    .ThenBy(s => s.SectionSummary)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Failed to load sections: {ex.Message}";
            }

            return View("~/Views/Pages/Section/Index.cshtml", vm);
        }



        // =====================================================================
        // SECTION-04  —  Create
        // =====================================================================

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: GET — Returns a blank create form with active courses loaded for the dropdown.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Updated to use Create.cshtml and local manager instances.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            var vm = new SectionFormViewModel();

            try
            {
                vm.Courses = _courseManager.GetAllActiveCourses().ToList();
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not load courses: {ex.Message}";
            }

            return View("~/Views/Pages/Section/Create.cshtml", vm);
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: POST — Validates the section form, maps it to SectionRequest, calls CreateSection, and redirects to Index on success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Updated to use Create.cshtml and local manager instances.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SectionFormViewModel vm)
        {
            try
            {
                vm.Courses = _courseManager.GetAllActiveCourses().ToList();
            }
            catch (Exception ex)
            {
                LogError(ex);
                ModelState.AddModelError(string.Empty, $"Could not load courses: {ex.Message}");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Section/Create.cshtml", vm);
            }

            try
            {
                var request = vm.ToDomain();
                string[] errors = _sectionManager.CreateSection(request);

                if (errors.Length > 0)
                {
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError(string.Empty, error);
                    }

                    return View("~/Views/Pages/Section/Create.cshtml", vm);
                }

                TempData["SuccessMessage"] = "Section created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex);
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
                return View("~/Views/Pages/Section/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // SECTION-05  —  Edit
        // =====================================================================

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: GET — Loads an existing section into the form ViewModel for editing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Updated to use Edit.cshtml and local manager instances.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(string id)
        {
            try
            {
                var item = _sectionManager
                    .SelectSections()
                    .FirstOrDefault(s => s.SectionId == id);

                if (item == null)
                {
                    TempData["ErrorMessage"] = "Section not found.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = SectionFormViewModel.FromDomain(item);
                vm.Courses = _courseManager.GetAllActiveCourses().ToList();

                return View("~/Views/Pages/Section/Edit.cshtml", vm);
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not load section: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: POST — Validates the edited section form, maps it to SectionRequest, calls UpdateSection, and redirects to Detail on success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Updated to use Edit.cshtml and local manager instances.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SectionFormViewModel vm)
        {
            try
            {
                vm.Courses = _courseManager.GetAllActiveCourses().ToList();
            }
            catch (Exception ex)
            {
                LogError(ex);
                ModelState.AddModelError(string.Empty, $"Could not load courses: {ex.Message}");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Section/Edit.cshtml", vm);
            }

            try
            {
                var request = vm.ToDomain();
                string[] errors = _sectionManager.UpdateSection(request);

                if (errors.Length > 0)
                {
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError(string.Empty, error);
                    }

                    return View("~/Views/Pages/Section/Edit.cshtml", vm);
                }

                TempData["SuccessMessage"] = "Section updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex);
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");
                return View("~/Views/Pages/Section/Edit.cshtml", vm);
            }
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(string id)
        {
            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return RedirectToAction(nameof(BrowseSignUp));
                }

                int rows = _sectionManager.SignUpUserForSection(id, userId);

                if (rows > 0)
                {
                    TempData["SuccessMessage"] = "Successfully signed up for section.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Section sign-up failed.";
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Sign-up failed: {ex.Message}";
            }

            return RedirectToAction(nameof(BrowseSignUp));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(string id)
        {
            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return RedirectToAction(nameof(MySignedUpSections));
                }

                int rows = _sectionManager.CancelUserFromSection(id, userId);

                if (rows > 0)
                {
                    TempData["SuccessMessage"] = "Successfully removed from section.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Cancel sign-up failed.";
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Cancel sign-up failed: {ex.Message}";
            }

            return RedirectToAction(nameof(MySignedUpSections));
        }
        [HttpGet]
        [Authorize]
        public IActionResult MySignedUpSections()
        {
            ViewData["ActivePage"] = "MySignedUpSections";

            var vm = new SectionIndexViewModel();

            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";
                var allSections = _sectionManager.SelectSections().ToList();
                var allCourses = _courseManager.GetAllActiveCourses().ToList();

                vm.Courses = allCourses;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return RedirectToAction(nameof(Index));
                }

                vm.Sections = _sectionManager.GetSignedUpSectionsForUser(userId);
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Failed to load signed-up sections: {ex.Message}";
            }

            return View("~/Views/Pages/Section/MySignedUpSections.cshtml", vm);
        }
        [HttpGet]
        [Authorize]
        public IActionResult BrowseSignUp(string searchText, int? courseId, string activeFilter = "active")
        {
            ViewData["ActivePage"] = "BrowseSignUp";

            var vm = new SectionIndexViewModel
            {
                SearchText = searchText,
                CourseId = courseId,
                ActiveFilter = activeFilter
            };

            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                var allSections = _sectionManager.SelectSections().ToList();
                var allCourses = _courseManager.GetAllActiveCourses().ToList();

                vm.Courses = allCourses;

                IEnumerable<SectionRequest> filtered = activeFilter switch
                {
                    "inactive" => allSections.Where(s => !s.Active),
                    "all" => allSections,
                    _ => allSections.Where(s => s.Active)
                };

                if (courseId.HasValue)
                {
                    filtered = filtered.Where(s => s.CourseId == courseId.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string q = searchText.Trim().ToLower();

                    filtered = filtered.Where(s =>
                        (s.SectionId?.ToLower().Contains(q) ?? false) ||
                        (s.SectionSummary?.ToLower().Contains(q) ?? false) ||
                        (s.SectionDetails?.ToLower().Contains(q) ?? false));
                }

                vm.Sections = filtered
                    .OrderBy(s => s.CourseId)
                    .ThenBy(s => s.SectionSummary)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(userId))
                {
                    vm.SignedUpSectionIds = _sectionManager
                        .GetSignedUpSectionsForUser(userId)
                        .Select(s => s.SectionId)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Failed to load sections: {ex.Message}";
            }

            return View(viewName: "~/Views/Pages/Section/BrowseSignUp.cshtml", model: vm);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/22/2026
        /// Summary: Shows the details of the selected section
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="id">The id of the section to view</param>
        [HttpGet]
        [Authorize]
        public IActionResult Detail(string id)
        {
            try
            {
                var item = _sectionManager
                    .SelectSections()
                    .FirstOrDefault(s => s.SectionId == id);

                if (item == null)
                {
                    TempData["ErrorMessage"] = "Section not found.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = SectionFormViewModel.FromDomain(item);
                vm.Courses = _courseManager.GetAllActiveCourses().ToList();

                return View("~/Views/Pages/Section/Detail.cshtml", vm);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Section";
                ViewBag.Action = "Index";
                ViewBag.LinkText = "Return to Section List";
                return RedirectToAction("Error");
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/22/2026
        /// Summary: Deactivates the given section
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="id">The id of the section to deactivate</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Deactivate(string id)
        {
            try
            {
                bool result = _sectionManager.DeactivateSection(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Deactivated section";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to deactivcate section";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Section";
                ViewBag.Action = "Index";
                ViewBag.LinkText = "Return to Section List";
                return RedirectToAction("Error");
            }
        }

    }
}
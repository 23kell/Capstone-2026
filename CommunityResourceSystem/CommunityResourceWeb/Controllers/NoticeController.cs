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
    /// Created: 04/07/2026
    /// Summary: MVC Controller for Notice pages. Handles Index, Detail, Create, Edit, and Deactivate actions using NoticeManager.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added full inline comments for clarity and maintainability.
    /// </summary>
    [Authorize]
    public class NoticeController : Controller
    {

        private readonly INoticeManager _noticeManager = new NoticeManager();

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Writes exception details to console output for development troubleshooting.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LogError(Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        // =====================================================================
        // NOTICE-01 / NOTICE-02  —  Index: View All + Filter
        // =====================================================================

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: Loads active notices for a given target type and ID, and displays them in the Index view.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Added try-catch block for error handling.
        /// </summary>
        [HttpGet]
        public IActionResult Index(string targetType, string targetId)
        {
            var vm = new NoticeIndexViewModel
            {
                TargetType = targetType,
                TargetID = targetId
            };

            try
            {
                vm.Notices = _noticeManager.GetActiveNotices(targetType, targetId);
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Failed to load notices: {ex.Message}";
            }

            return View("~/Views/Pages/Notice/Index.cshtml", vm);
        }

        // =====================================================================
        // NOTICE-3  — Detail  
        // =====================================================================

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Loads a single notice by ID and displays its details in the Detail view.
        ///          If the notice is not found, redirects to Index with an error message.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [HttpGet]
        public IActionResult Detail(string id)
        {
            try
            {
                var notice = _noticeManager.GetNoticeById(id);

                if (notice == null)
                {
                    TempData["ErrorMessage"] = "Notice not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Pages/Notice/Detail.cshtml", notice);
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Failed to load notice: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // CREATE NOTICE
        // =====================================================================
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Creates a new notice. The GET action initializes a form with default values and displays the Create view.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial creation.
        /// </summary>

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            var vm = new NoticeFormViewModel
            {
                TargetType = "System",
                Active = true
            };

            return View("~/Views/Pages/Notice/Create.cshtml", vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NoticeFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "The form is invalid.";
                return View("~/Views/Pages/Notice/Create.cshtml", vm);
            }

            try
            {
                Notice notice = vm.ToDomain(null);

                _noticeManager.CreateNotice(notice);

                TempData["SuccessMessage"] = "Notice created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = ex.ToString();
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // EDIT NOTICE
        // =====================================================================
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Edits an existing notice. The GET action loads the notice by ID and populates the form for editing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(string id)
        {
            try
            {
                var notice = _noticeManager.GetNoticeById(id);

                if (notice == null)
                {
                    TempData["ErrorMessage"] = "Notice not found.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = NoticeFormViewModel.FromDomain(notice);

                return View("~/Views/Pages/Notice/Edit.cshtml", vm);
            }
            catch (Exception ex)
            {
                // Log error and notify user
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not load notice: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(NoticeFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Notice/Edit.cshtml", vm);
            }

            try
            {
                string userId = "Nvar-User1";

                Notice notice = vm.ToDomain(userId);

                _noticeManager.UpdateNotice(notice);

                TempData["SuccessMessage"] = "Notice updated successfully.";

                return RedirectToAction(nameof(Detail), new { id = vm.NoticeID });
            }
            catch (Exception ex)
            {
                LogError(ex);
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.Message}");

                return View("~/Views/Pages/Notice/Edit.cshtml", vm);
            }
        }

        // =====================================================================
        // DEACTIVATE NOTICE
        // =====================================================================
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Deactivates a notice by ID. The POST action calls the NoticeManager to deactivate the notice and handles success or failure with appropriate messages.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Deactivate(string id)
        {
            try
            {

                int rowsAffected = _noticeManager.DeactivateNotice(id);


                if (rowsAffected > 0)
                {
                    TempData["SuccessMessage"] = "Notice deactivated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Notice was not deactivated.";
                }
            }
            catch (Exception ex)
            {

                LogError(ex);
                TempData["ErrorMessage"] = $"Could not deactivate notice: {ex.Message}";
            }


            return RedirectToAction(nameof(Index));
        }
    }
}
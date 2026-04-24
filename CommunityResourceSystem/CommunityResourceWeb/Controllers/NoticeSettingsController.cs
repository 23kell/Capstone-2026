using CommunityResourceWeb.Models;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/14/2026
    /// Summary: Controller for enabling/disabling notice preferences for a user.
    /// </summary>
    [Authorize]
    public class NoticeSettingsController : Controller
    {
        private readonly INoticeManager _noticeManager = new NoticeManager();

        private void LogError(Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "NoticeSettings";

            var vm = new NoticeSettingsViewModel();

            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID not found.";
                    return View("~/Views/Pages/NoticeSettings/Index.cshtml", vm);
                }

                vm.MessagesStatus = _noticeManager.GetNotificationStatus(userId);
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = ex.Message;
            }

            return View("~/Views/Pages/NoticeSettings/Index.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetNoticePreference(bool enabled)
        {
            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                int rows = _noticeManager.UpdateNotificationStatus(userId, enabled);

                TempData["SuccessMessage"] = enabled
                    ? "Notices turned ON."
                    : "Notices turned OFF.";
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
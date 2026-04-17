using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    //[Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationManager _notificationManager;

        public NotificationController(INotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Notifications";
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "11111111-1111-1111-1111-111111111111";
            var notifications = _notificationManager.GetUserNotifications(userId);
            return View(notifications);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult MarkRead(string id)
        {
            try
            {
                if (_notificationManager.MarkNotificationAsRead(id))
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public IActionResult MarkAsRead(string id)
        {
            try
            {
                if (_notificationManager.MarkNotificationAsRead(id))
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public IActionResult GetRecent()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "11111111-1111-1111-1111-111111111111";
            var notifications = _notificationManager.GetUserNotifications(userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(5)
                .Select(n => new {
                    id = n.NotificationID,
                    title = n.Title,
                    message = n.Message,
                    isRead = n.IsRead,
                    time = n.CreatedAt.ToString("MMM dd, h:mm tt")
                });
            
            var unreadCount = _notificationManager.GetUnreadNotificationCount(userId);

            return Json(new { notifications, unreadCount });
        }
    }
}

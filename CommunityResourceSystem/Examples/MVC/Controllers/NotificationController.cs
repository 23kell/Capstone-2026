using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace Examples.MVC.Controllers
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: MVC Controller for handling notifications and real-time alerts.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48 MVC Integration
    /// </summary>
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly IDonationNotificationService _notificationService;
        private readonly INotificationManager _notificationManager;

        public NotificationController(IDonationNotificationService notificationService,
                                    INotificationManager notificationManager)
        {
            _notificationService = notificationService;
            _notificationManager = notificationManager;
        }

        #region Notification Views

        /// <summary>
        /// Main notification center view
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var userID = User.Identity.Name;
                var viewModel = await CreateNotificationViewModelAsync(userID);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error loading notifications: {ex.Message}");
                return View(new NotificationViewModel());
            }
        }

        /// <summary>
        /// Unread notifications view
        /// </summary>
        public async Task<IActionResult> Unread()
        {
            try
            {
                var userID = User.Identity.Name;
                var unreadNotifications = _notificationManager.GetUnreadNotifications(userID);
                var viewModel = new NotificationViewModel
                {
                    Notifications = unreadNotifications,
                    UnreadNotifications = unreadNotifications,
                    UnreadCount = unreadNotifications.Count,
                    UserPreferences = _notificationManager.GetUserNotificationPreferences(userID)
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error loading unread notifications: {ex.Message}");
                return View(new NotificationViewModel());
            }
        }

        /// <summary>
        /// Notification preferences view
        /// </summary>
        public async Task<IActionResult> Preferences()
        {
            try
            {
                var userID = User.Identity.Name;
                var preferences = _notificationManager.GetUserNotificationPreferences(userID);
                return View(preferences);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error loading preferences: {ex.Message}");
                return View(new NotificationPreferences());
            }
        }

        #endregion

        #region AJAX/JSON Actions for Real-Time Updates

        /// <summary>
        /// Gets unread notifications for AJAX calls
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUnreadNotifications()
        {
            try
            {
                var userID = User.Identity.Name;
                var unreadNotifications = _notificationManager.GetUnreadNotifications(userID);
                
                var result = new
                {
                    success = true,
                    notifications = unreadNotifications.Select(n => new
                    {
                        n.NotificationID,
                        n.Title,
                        n.Message,
                        n.Type,
                        n.Priority,
                        n.CreatedAt,
                        n.ActionURL
                    }),
                    count = unreadNotifications.Count
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Gets notification count for AJAX calls
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            try
            {
                var userID = User.Identity.Name;
                var count = _notificationManager.GetUnreadNotificationCount(userID);
                
                return Json(new { success = true, count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Marks notification as read via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(string notificationID)
        {
            try
            {
                bool success = _notificationManager.MarkNotificationAsRead(notificationID);
                
                if (success)
                {
                    var userID = User.Identity.Name;
                    var newCount = _notificationManager.GetUnreadNotificationCount(userID);
                    
                    return Json(new { success = true, newCount });
                }
                
                return Json(new { success = false, message = "Failed to mark notification as read" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Marks all notifications as read via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            try
            {
                var userID = User.Identity.Name;
                var unreadNotifications = _notificationManager.GetUnreadNotifications(userID);
                
                foreach (var notification in unreadNotifications)
                {
                    _notificationManager.MarkNotificationAsRead(notification.NotificationID);
                }
                
                return Json(new { success = true, newCount = 0 });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Gets notification statistics for AJAX calls
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetNotificationStatistics()
        {
            try
            {
                var userID = User.Identity.Name;
                var statistics = _notificationManager.GetNotificationStatistics(userID);
                
                var result = new
                {
                    success = true,
                    statistics = statistics.ToDictionary(
                        kvp => kvp.Key.ToString(),
                        kvp => kvp.Value
                    )
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

        #region POST Actions

        /// <summary>
        /// Updates user notification preferences
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePreferences(NotificationPreferences preferences)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userID = User.Identity.Name;
                    preferences.UserID = userID;
                    preferences.UpdatedBy = userID;
                    preferences.UpdatedAt = DateTime.UtcNow;

                    bool success = _notificationManager.UpdateUserNotificationPreferences(preferences);
                    
                    if (success)
                    {
                        TempData["Success"] = "Preferences updated successfully!";
                        return RedirectToAction(nameof(Preferences));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to update preferences. Please try again.");
                    }
                }
                
                return View(preferences);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating preferences: {ex.Message}");
                return View(preferences);
            }
        }

        /// <summary>
        /// Creates a test notification for demonstration
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTestNotification()
        {
            try
            {
                var userID = User.Identity.Name;
                var result = _notificationService.CreateDonationStatusNotification(
                    "TEST-DON-001", 
                    "Approved", 
                    "Pending"
                );

                if (result.Success)
                {
                    // Send real-time alert
                    var notification = new Notification
                    {
                        NotificationID = result.NotificationID,
                        UserID = userID,
                        Title = "Test Notification",
                        Message = "This is a test notification from the MVC application.",
                        Type = NotificationType.DonationStatus,
                        Priority = NotificationPriority.Medium,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _notificationService.SendRealTimeAlertAsync(userID, notification);
                    
                    TempData["Success"] = "Test notification created successfully!";
                }
                else
                {
                    TempData["Error"] = $"Failed to create test notification: {result.Message}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating test notification: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Business Announcement Actions

        /// <summary>
        /// Creates a business announcement (for admin users)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Business")]
        public async Task<IActionResult> CreateBusinessAnnouncement(BusinessAnnouncement announcement)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    announcement.AnnouncementID = $"BIZ-ANN-{Guid.NewGuid()}";
                    announcement.CreatedAt = DateTime.UtcNow;
                    announcement.CreatedBy = User.Identity.Name;

                    var results = _notificationService.CreateBusinessAnnouncementNotifications(announcement);
                    
                    var successCount = results.Count(r => r.Success);
                    var failureCount = results.Count(r => !r.Success);

                    if (successCount > 0)
                    {
                        TempData["Success"] = $"Business announcement sent to {successCount} donors!";
                        if (failureCount > 0)
                        {
                            TempData["Warning"] = $"Failed to send to {failureCount} donors.";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Failed to send business announcement to any donors.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating business announcement: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Private Helper Methods

        private async Task<NotificationViewModel> CreateNotificationViewModelAsync(string userID)
        {
            var allNotifications = _notificationManager.GetUserNotifications(userID);
            var unreadNotifications = _notificationManager.GetUnreadNotifications(userID);
            var userPreferences = _notificationManager.GetUserNotificationPreferences(userID);

            return new NotificationViewModel
            {
                Notifications = allNotifications,
                UnreadNotifications = unreadNotifications,
                UnreadCount = unreadNotifications.Count,
                UserPreferences = userPreferences
            };
        }

        #endregion
    }

    #region View Models

    public class NotificationViewModel
    {
        public List<Notification> Notifications { get; set; } = new List<Notification>();
        public List<Notification> UnreadNotifications { get; set; } = new List<Notification>();
        public int UnreadCount { get; set; }
        public NotificationPreferences UserPreferences { get; set; }
    }

    #endregion
}

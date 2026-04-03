using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Fake implementation of IDonationNotificationService for testing purposes.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48
    /// </summary>
    public class DonationNotificationServiceFake : IDonationNotificationService
    {
        private Dictionary<string, NotificationPreferences> _userPreferences = new Dictionary<string, NotificationPreferences>();
        private List<Notification> _notifications = new List<Notification>();

        public DonationNotificationServiceFake()
        {
            // Initialize with some default preferences
            InitializeDefaultPreferences();
        }

        private void InitializeDefaultPreferences()
        {
            var defaultUserIDs = new[] { "USER-001", "USER-002", "USER-003", "USER-004", "USER-005" };
            
            foreach (var userID in defaultUserIDs)
            {
                _userPreferences[userID] = new NotificationPreferences
                {
                    UserID = userID,
                    EnableRealTimeAlerts = true,
                    EnableTransactionNotifications = true,
                    EnableBusinessAnnouncements = true,
                    EnableSystemAlerts = true,
                    EnableEmailNotifications = false,
                    EnableSMSNotifications = false,
                    MinimumAlertPriority = NotificationPriority.Medium,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
            }
        }

        public NotificationOperationResult CreateDonationStatusNotification(string donationID, string newStatus, string oldStatus)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return NotificationOperationResult.Failed("Donation ID cannot be null or empty.");
                }

                var notification = new Notification
                {
                    NotificationID = $"NOT-STATUS-{Guid.NewGuid()}",
                    UserID = "USER-001", // Default user for testing
                    Title = GetStatusChangeTitle(newStatus, oldStatus),
                    Message = GetStatusChangeMessage(newStatus, oldStatus, "Test Donation"),
                    Type = NotificationType.DonationStatus,
                    Priority = GetStatusChangePriority(newStatus, oldStatus),
                    DonationID = donationID,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _notifications.Add(notification);

                return NotificationOperationResult.Successful(
                    "Donation status notification created successfully",
                    notification.NotificationID,
                    1,
                    true // Real-time alert sent
                );
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating donation status notification: {ex.Message}");
            }
        }

        public List<NotificationOperationResult> CreateBusinessAnnouncementNotifications(BusinessAnnouncement announcement)
        {
            var results = new List<NotificationOperationResult>();
            
            if (announcement == null)
            {
                results.Add(NotificationOperationResult.Failed("Announcement cannot be null."));
                return results;
            }

            // Simulate creating notifications for multiple donors
            var donorIDs = new[] { "USER-001", "USER-002", "USER-003" };
            
            foreach (var donorID in donorIDs)
            {
                try
                {
                    var notification = new Notification
                    {
                        NotificationID = $"NOT-BIZ-{Guid.NewGuid()}",
                        UserID = donorID,
                        Title = announcement.Title,
                        Message = announcement.Message,
                        Type = NotificationType.BusinessAnnouncement,
                        Priority = announcement.Priority,
                        BusinessID = announcement.BusinessID,
                        ActionURL = announcement.ActionURL,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    _notifications.Add(notification);
                    results.Add(NotificationOperationResult.Successful(
                        "Business announcement notification created successfully",
                        notification.NotificationID,
                        1,
                        true // Real-time alert sent
                    ));
                }
                catch (Exception ex)
                {
                    results.Add(NotificationOperationResult.Failed($"Error creating notification for donor {donorID}: {ex.Message}"));
                }
            }

            return results;
        }

        public NotificationPreferences GetUserNotificationPreferences(string userID)
        {
            if (string.IsNullOrEmpty(userID))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
            }

            if (_userPreferences.TryGetValue(userID, out var preferences))
            {
                return preferences;
            }

            // Return default preferences if not found
            var defaultPreferences = new NotificationPreferences
            {
                UserID = userID,
                EnableRealTimeAlerts = true,
                EnableTransactionNotifications = true,
                EnableBusinessAnnouncements = true,
                EnableSystemAlerts = true,
                EnableEmailNotifications = false,
                EnableSMSNotifications = false,
                MinimumAlertPriority = NotificationPriority.Medium,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _userPreferences[userID] = defaultPreferences;
            return defaultPreferences;
        }

        public bool UpdateUserNotificationPreferences(NotificationPreferences preferences)
        {
            try
            {
                if (preferences == null || string.IsNullOrEmpty(preferences.UserID))
                {
                    return false;
                }

                preferences.UpdatedAt = DateTime.UtcNow;
                _userPreferences[preferences.UserID] = preferences;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Task<bool> SendRealTimeAlertAsync(string userID, Notification notification)
        {
            try
            {
                // Simulate real-time alert processing
                return Task.FromResult(ShouldSendRealTimeAlert(userID, notification.Type, notification.Priority));
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public List<Notification> GetUnreadNotifications(string userID)
        {
            if (string.IsNullOrEmpty(userID))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
            }

            return _notifications.Where(n => n.UserID == userID && !n.IsRead).ToList();
        }

        public NotificationOperationResult CreateDonationFulfillmentNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return NotificationOperationResult.Failed("Donation ID cannot be null or empty.");
                }

                var notification = new Notification
                {
                    NotificationID = $"NOT-FULF-{Guid.NewGuid()}",
                    UserID = "USER-001", // Default user for testing
                    Title = "Donation Fulfilled",
                    Message = "Your donation has been successfully fulfilled. Thank you for your contribution!",
                    Type = NotificationType.TransactionUpdate,
                    Priority = NotificationPriority.High,
                    DonationID = donationID,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _notifications.Add(notification);

                return NotificationOperationResult.Successful(
                    "Donation fulfillment notification created successfully",
                    notification.NotificationID,
                    1,
                    true // Real-time alert sent
                );
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating donation fulfillment notification: {ex.Message}");
            }
        }

        public NotificationOperationResult CreateReceiptNotification(string receiptID)
        {
            try
            {
                if (string.IsNullOrEmpty(receiptID))
                {
                    return NotificationOperationResult.Failed("Receipt ID cannot be null or empty.");
                }

                var notification = new Notification
                {
                    NotificationID = $"NOT-REC-{Guid.NewGuid()}",
                    UserID = "USER-001", // Default user for testing
                    Title = "Donation Receipt Generated",
                    Message = "Your donation receipt has been generated and is available for download.",
                    Type = NotificationType.ReceiptGenerated,
                    Priority = NotificationPriority.Medium,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _notifications.Add(notification);

                return NotificationOperationResult.Successful(
                    "Receipt notification created successfully",
                    notification.NotificationID,
                    1
                );
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating receipt notification: {ex.Message}");
            }
        }

        public bool ShouldSendRealTimeAlert(string userID, NotificationType notificationType, NotificationPriority priority)
        {
            try
            {
                var preferences = GetUserNotificationPreferences(userID);
                
                if (!preferences.EnableRealTimeAlerts)
                {
                    return false;
                }

                // Check if notification type is enabled
                switch (notificationType)
                {
                    case NotificationType.TransactionUpdate:
                    case NotificationType.DonationStatus:
                        return preferences.EnableTransactionNotifications;
                    case NotificationType.BusinessAnnouncement:
                        return preferences.EnableBusinessAnnouncements;
                    case NotificationType.SystemAlert:
                        return preferences.EnableSystemAlerts;
                    default:
                        return true;
                }
            }
            catch
            {
                // Default to sending alerts if preferences can't be retrieved
                return true;
            }
        }

        public Dictionary<NotificationType, int> GetNotificationStatistics(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _notifications
                    .Where(n => n.UserID == userID)
                    .GroupBy(n => n.Type)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error getting notification statistics: {ex.Message}", ex);
            }
        }

        #region Private Helper Methods

        private NotificationPriority GetStatusChangePriority(string newStatus, string oldStatus)
        {
            if (newStatus == "Completed" || newStatus == "Approved")
                return NotificationPriority.High;
            if (newStatus == "Declined" || newStatus == "Cancelled")
                return NotificationPriority.High;
            if (newStatus == "Paused")
                return NotificationPriority.Medium;
            
            return NotificationPriority.Medium;
        }

        private string GetStatusChangeTitle(string newStatus, string oldStatus)
        {
            return newStatus switch
            {
                "Completed" => "Donation Completed",
                "Approved" => "Donation Approved",
                "Declined" => "Donation Declined",
                "Cancelled" => "Donation Cancelled",
                "Paused" => "Donation Paused",
                "Pending" => "Donation Pending",
                _ => "Donation Status Updated"
            };
        }

        private string GetStatusChangeMessage(string newStatus, string oldStatus, string? donationDescription)
        {
            var donationDesc = string.IsNullOrEmpty(donationDescription) ? "Your donation" : $"Your donation '{donationDescription}'";
            
            return newStatus switch
            {
                "Completed" => $"{donationDesc} has been successfully completed. Thank you for your contribution!",
                "Approved" => $"{donationDesc} has been approved. Please proceed with the donation process.",
                "Declined" => $"{donationDesc} has been declined. Please contact us for more information.",
                "Cancelled" => $"{donationDesc} has been cancelled.",
                "Paused" => $"{donationDesc} has been paused. You can resume it at any time.",
                "Pending" => $"{donationDesc} is pending approval.",
                _ => $"{donationDesc} status has been updated to {newStatus}."
            };
        }

        #endregion
    }
}

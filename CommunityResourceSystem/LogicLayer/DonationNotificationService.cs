using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Service for handling donation transaction notifications and real-time alerts.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48
    /// </summary>
    public class DonationNotificationService : IDonationNotificationService
    {
        private readonly INotificationAccessor _notificationAccessor;
        private readonly IDonationAccessor _donationAccessor;
        private readonly IUserAccessor _userAccessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Default constructor for DonationNotificationService.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationNotificationService()
        {
            _notificationAccessor = new DataAccessLayer.NotificationAccessor();
            _donationAccessor = new DataAccessLayer.DonationAccessor();
            _userAccessor = new DataAccessLayer.UserAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationNotificationService(INotificationAccessor notificationAccessor, 
                                       IDonationAccessor donationAccessor, 
                                       IUserAccessor userAccessor)
        {
            _notificationAccessor = notificationAccessor;
            _donationAccessor = donationAccessor;
            _userAccessor = userAccessor;
        }

        /// <summary>
        /// Creates and sends a notification for donation transaction status updates.
        /// </summary>
        public NotificationOperationResult CreateDonationStatusNotification(string donationID, string newStatus, string oldStatus)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return NotificationOperationResult.Failed("Donation ID cannot be null or empty.");
                }

                // Get donation details
                var donation = _donationAccessor.GetDonationById(donationID);
                if (donation == null)
                {
                    return NotificationOperationResult.Failed("Donation not found.");
                }

                // Create notification based on status change
                var notification = new Notification
                {
                    NotificationID = Guid.NewGuid().ToString(),
                    UserID = donation.UserID,
                    DonationID = donationID,
                    Type = NotificationType.DonationStatus,
                    Priority = GetStatusChangePriority(newStatus, oldStatus),
                    CreatedAt = DateTime.UtcNow,
                    Title = GetStatusChangeTitle(newStatus, oldStatus),
                    Message = GetStatusChangeMessage(newStatus, oldStatus, donation.DonationDescription),
                    IsRead = false,
                    RealTimeAlertSent = false,
                    ActionURL = $"/donations/{donationID}"
                };

                // Insert notification
                var insertedNotificationID = _notificationAccessor.InsertNotification(notification);
                if (string.IsNullOrEmpty(insertedNotificationID))
                {
                    return NotificationOperationResult.Failed("Failed to insert notification.");
                }

                // Send real-time alert if user has enabled notifications
                bool realTimeAlertSent = false;
                if (ShouldSendRealTimeAlert(donation.UserID, NotificationType.DonationStatus, notification.Priority))
                {
                    realTimeAlertSent = SendRealTimeAlertAsync(donation.UserID, notification).Result;
                }

                return NotificationOperationResult.Successful(
                    "Donation status notification created successfully.", 
                    insertedNotificationID, 
                    1, 
                    realTimeAlertSent);
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating donation status notification: {ex.Message}");
            }
        }

        

        /// <summary>
        /// Gets notification preferences for a user.
        /// </summary>
        public NotificationPreferences GetUserNotificationPreferences(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                var preferences = _notificationAccessor.GetUserNotificationPreferences(userID);
                
                // If no preferences exist, create default preferences
                if (preferences == null)
                {
                    preferences = CreateDefaultPreferences(userID);
                    _notificationAccessor.InsertUserNotificationPreferences(preferences);
                }

                return preferences;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error getting user notification preferences: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates notification preferences for a user.
        /// </summary>
        public bool UpdateUserNotificationPreferences(NotificationPreferences preferences)
        {
            try
            {
                if (preferences == null || string.IsNullOrEmpty(preferences.UserID))
                {
                    throw new ArgumentException("Invalid preferences data.");
                }

                preferences.UpdatedAt = DateTime.UtcNow;
                return _notificationAccessor.UpdateUserNotificationPreferences(preferences) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating user notification preferences: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sends a real-time alert to the UI if user has enabled notifications.
        /// </summary>
        public async Task<bool> SendRealTimeAlertAsync(string userID, Notification notification)
        {
            try
            {
                if (!ShouldSendRealTimeAlert(userID, notification.Type, notification.Priority))
                {
                    return false;
                }

                // Create real-time alert object
                var alert = new RealTimeAlert
                {
                    NotificationID = notification.NotificationID,
                    Title = notification.Title,
                    Message = notification.Message,
                    Type = notification.Type,
                    Priority = notification.Priority,
                    ActionURL = notification.ActionURL,
                    CreatedAt = notification.CreatedAt,
                    DonationID = notification.DonationID,
                    BusinessID = notification.BusinessID
                };

                // In a real implementation, this would use SignalR or similar real-time communication
                // For now, we'll simulate the real-time alert by updating the notification
                bool alertSent = await SimulateRealTimeAlert(userID, alert);
                
                if (alertSent)
                {
                    // Update notification to mark real-time alert as sent
                    _notificationAccessor.UpdateRealTimeAlertStatus(notification.NotificationID, true, DateTime.UtcNow);
                }

                return alertSent;
            }
            catch (Exception ex)
            {
                // Log error but don't throw - real-time alerts are non-critical
                Console.WriteLine($"Error sending real-time alert: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Gets unread notifications for a user with real-time alert capability.
        /// </summary>
        public List<Notification> GetUnreadNotifications(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _notificationAccessor.SelectUnreadNotificationsByUser(userID);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error getting unread notifications: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Creates a notification for donation fulfillment/completion.
        /// </summary>
        public NotificationOperationResult CreateDonationFulfillmentNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    return NotificationOperationResult.Failed("Donation ID cannot be null or empty.");
                }

                var donation = _donationAccessor.GetDonationById(donationID);
                if (donation == null)
                {
                    return NotificationOperationResult.Failed("Donation not found.");
                }

                var notification = new Notification
                {
                    NotificationID = Guid.NewGuid().ToString(),
                    UserID = donation.UserID,
                    DonationID = donationID,
                    Type = NotificationType.TransactionUpdate,
                    Priority = NotificationPriority.High,
                    CreatedAt = DateTime.UtcNow,
                    Title = "Donation Fulfilled",
                    Message = $"Your donation '{donation.DonationDescription ?? "Donation"}' has been successfully fulfilled. Thank you for your contribution!",
                    IsRead = false,
                    RealTimeAlertSent = false,
                    ActionURL = $"/donations/{donationID}"
                };

                var insertedNotificationID = _notificationAccessor.InsertNotification(notification);
                if (string.IsNullOrEmpty(insertedNotificationID))
                {
                    return NotificationOperationResult.Failed("Failed to insert fulfillment notification.");
                }

                // Send real-time alert
                bool realTimeAlertSent = false;
                if (ShouldSendRealTimeAlert(donation.UserID, NotificationType.TransactionUpdate, notification.Priority))
                {
                    realTimeAlertSent = SendRealTimeAlertAsync(donation.UserID, notification).Result;
                }

                return NotificationOperationResult.Successful(
                    "Donation fulfillment notification created successfully.",
                    insertedNotificationID,
                    1,
                    realTimeAlertSent);
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating donation fulfillment notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a notification for donation receipt generation.
        /// </summary>
        public NotificationOperationResult CreateReceiptNotification(string receiptID)
        {
            try
            {
                if (string.IsNullOrEmpty(receiptID))
                {
                    return NotificationOperationResult.Failed("Receipt ID cannot be null or empty.");
                }

                // Get receipt details (would need to implement receipt accessor)
                // For now, we'll create a basic notification
                var notification = new Notification
                {
                    NotificationID = Guid.NewGuid().ToString(),
                    UserID = "11111111-1111-1111-1111-111111111111",
                    Type = NotificationType.ReceiptGenerated,
                    Priority = NotificationPriority.Medium,
                    CreatedAt = DateTime.UtcNow,
                    Title = "Donation Receipt Generated",
                    Message = "Your donation receipt has been generated and is available for download.",
                    IsRead = false,
                    RealTimeAlertSent = false,
                    ActionURL = $"/receipts/{receiptID}"
                };

                var insertedNotificationID = _notificationAccessor.InsertNotification(notification);
                if (string.IsNullOrEmpty(insertedNotificationID))
                {
                    return NotificationOperationResult.Failed("Failed to insert receipt notification.");
                }

                return NotificationOperationResult.Successful(
                    "Receipt notification created successfully.",
                    insertedNotificationID);
            }
            catch (Exception ex)
            {
                return NotificationOperationResult.Failed($"Error creating receipt notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if user should receive real-time alerts based on preferences.
        /// </summary>
        public bool ShouldSendRealTimeAlert(string userID, NotificationType notificationType, NotificationPriority priority)
        {
            try
            {
                var preferences = GetUserNotificationPreferences(userID);
                
                if (!preferences.EnableRealTimeAlerts)
                {
                    return false;
                }

                // Check minimum priority threshold
                if (priority < preferences.MinimumAlertPriority)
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
                // If preferences can't be retrieved, default to sending alerts
                return true;
            }
        }

        /// <summary>
        /// Gets notification statistics for a user.
        /// </summary>
        public Dictionary<NotificationType, int> GetNotificationStatistics(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _notificationAccessor.GetNotificationStatisticsByUser(userID);
            }
            catch (ArgumentException)
            {
                throw;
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

        private NotificationPreferences CreateDefaultPreferences(string userID)
        {
            return new NotificationPreferences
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

        private async Task<bool> SimulateRealTimeAlert(string userID, RealTimeAlert alert)
        {
            // Simulate real-time alert processing
            await Task.Delay(100); // Simulate network delay
            
            // In a real implementation, this would:
            // 1. Connect to SignalR hub
            // 2. Send alert to specific user's connection
            // 3. Handle connection failures gracefully
            
            Console.WriteLine($"Real-time alert sent to user {userID}: {alert.Title}");
            return true;
        }

        #endregion
    }
}

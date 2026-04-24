using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Interface for donation notification service handling real-time alerts and notification storage.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48
    /// </summary>
    public interface IDonationNotificationService
    {
        /// <summary>
        /// Creates and sends a notification for donation transaction status updates.
        /// </summary>
        /// <param name="donationID">The ID of the donation</param>
        /// <param name="newStatus">The new status of the donation</param>
        /// <param name="oldStatus">The previous status of the donation</param>
        /// <returns>Notification operation result</returns>
        NotificationOperationResult CreateDonationStatusNotification(string donationID, string newStatus, string oldStatus);

        
        /// <summary>
        /// Gets notification preferences for a user.
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>User notification preferences</returns>
        NotificationPreferences GetUserNotificationPreferences(string userID);

        /// <summary>
        /// Updates notification preferences for a user.
        /// </summary>
        /// <param name="preferences">The notification preferences to update</param>
        /// <returns>True if successful</returns>
        bool UpdateUserNotificationPreferences(NotificationPreferences preferences);

        /// <summary>
        /// Sends a real-time alert to the UI if user has enabled notifications.
        /// </summary>
        /// <param name="userID">The user ID to send alert to</param>
        /// <param name="notification">The notification to send as real-time alert</param>
        /// <returns>True if alert was sent successfully</returns>
        Task<bool> SendRealTimeAlertAsync(string userID, Notification notification);

        /// <summary>
        /// Gets unread notifications for a user with real-time alert capability.
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>List of unread notifications</returns>
        List<Notification> GetUnreadNotifications(string userID);

        /// <summary>
        /// Creates a notification for donation fulfillment/completion.
        /// </summary>
        /// <param name="donationID">The ID of the fulfilled donation</param>
        /// <returns>Notification operation result</returns>
        NotificationOperationResult CreateDonationFulfillmentNotification(string donationID);

        /// <summary>
        /// Creates a notification for donation receipt generation.
        /// </summary>
        /// <param name="receiptID">The ID of the generated receipt</param>
        /// <returns>Notification operation result</returns>
        NotificationOperationResult CreateReceiptNotification(string receiptID);

        /// <summary>
        /// Checks if user should receive real-time alerts based on preferences.
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <param name="notificationType">The type of notification</param>
        /// <param name="priority">The priority of the notification</param>
        /// <returns>True if user should receive real-time alert</returns>
        bool ShouldSendRealTimeAlert(string userID, NotificationType notificationType, NotificationPriority priority);

        /// <summary>
        /// Gets notification statistics for a user.
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>Dictionary with notification counts by type</returns>
        Dictionary<NotificationType, int> GetNotificationStatistics(string userID);
    }
}

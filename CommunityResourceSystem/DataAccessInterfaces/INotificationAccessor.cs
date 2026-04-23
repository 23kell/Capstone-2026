
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Interface for Notification data access for the notification center.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Added notification preferences, business announcements, and real-time alerts
    /// Last Updated By: Edward McKeown
    ///   Last Updated:    04/05/2026
    ///   What Was Changed: Added InsertApplicationDecisionNotification for CRS-SYS-110.
    /// </summary>

    public interface INotificationAccessor
    {
        #region Existing Methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a completion notification for UC-EPK-00.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertCompletionNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a cancellation notification for UC-EPK-01.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the cancelled donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertCancellationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a donation request notification for managers when users request donations.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the requested donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertDonationRequestNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates an approval notification for users when managers approve their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the approved donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertDonationApprovalNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a decline notification for users when managers decline their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the declined donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertDonationDeclineNotification(string donationID);

        /// <summary>
        /// Creator: 
        /// Created: 03/31/2026
        /// Summary: Inserts a donation confirmation notification for the donor.
        /// Last Updated By: 
        /// Last Updated: 03/31/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertDonationConfirmationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Gets all notifications for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The user ID to get notifications for</param>
        /// <returns>List of notifications for the user</returns>
        List<Notification> SelectNotificationsByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Updates the read status of a notification.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="notificationID">The notification ID to update</param>
        /// <param name="isRead">The read status</param>
        /// <returns>Number of rows affected</returns>
        int UpdateNotificationReadStatus(string notificationID, bool isRead);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Creates a delivery reminder notification for users when they need to drop off a donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to deliver</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertDeliveryReminderNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Creates a pick-up confirmation notification for users when someone is scheduled to pick up their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to be picked up</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertPickUpConfirmationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/14/2026
        /// Summary: Inserts a receipt notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/14/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="receiptID">The ID of the generated receipt</param>
        /// <returns>The notification ID if successful, null if not found</returns>
        string? InsertReceiptNotification(string receiptID);

        #endregion


        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Inserts a notification using the enhanced stored procedure with new fields.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="notification">The notification to insert</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        string? InsertNotification(Notification notification);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Updates real-time alert status for a notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="notificationID">The notification ID</param>
        /// <param name="realTimeAlertSent">Whether real-time alert was sent</param>
        /// <param name="realTimeAlertSentAt">When the real-time alert was sent</param>
        /// <returns>Number of rows affected</returns>
        int UpdateRealTimeAlertStatus(string notificationID, bool realTimeAlertSent, DateTime realTimeAlertSentAt);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets unread notifications for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>List of unread notifications</returns>
        List<Notification> SelectUnreadNotificationsByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets notification statistics by user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>Dictionary with notification counts by type</returns>
        Dictionary<NotificationType, int> GetNotificationStatisticsByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets donor IDs by business for business announcements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="businessID">The business ID</param>
        /// <returns>List of donor IDs</returns>
        List<string> GetDonorIDsByBusiness(string businessID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Creates donation fulfillment notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="donationID">The donation ID</param>
        /// <returns>Notification ID if successful, null otherwise</returns>
        string? CreateDonationFulfillmentNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>User notification preferences or null if not found</returns>
        NotificationPreferences? GetUserNotificationPreferences(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Inserts user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="preferences">The notification preferences to insert</param>
        /// <returns>Number of rows affected</returns>
        int InsertUserNotificationPreferences(NotificationPreferences preferences);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Updates user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="preferences">The notification preferences to update</param>
        /// <returns>Number of rows affected</returns>
        int UpdateUserNotificationPreferences(NotificationPreferences preferences);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts a notification directly for a given UserID
        ///                     with the supplied title, message, and type.
        ///                     Used by CRS-SYS-110 to notify applicants of
        ///                     approval or denial decisions.
        ///                     Calls: sp_insert_application_decision_notification
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="userID">The applicant's UserID</param>
        /// <param name="title">Short notification title</param>
        /// <param name="message">Full notification message body</param>
        /// <param name="type">Notification type   ApplicationApproved or ApplicationDenied</param>
        /// <returns>1 on success, 0 on failure</returns>
        int InsertApplicationDecisionNotification(string userID, string title,
                                                  string message, string type);


    }
}

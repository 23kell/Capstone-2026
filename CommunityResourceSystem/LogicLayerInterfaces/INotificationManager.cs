using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Interface for Notification logic manager for the notification center.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Added notification preferences, business announcements, and real-time alerts
    /// </summary>
    public interface INotificationManager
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
        /// <returns>True if the notification was created successfully</returns>
        bool CreateCompletionNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a cancellation notification for UC-EPK-01.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the cancelled donation</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateCancellationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a donation request notification for managers when users request donations.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the requested donation</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDonationRequestNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates an approval notification for users when managers approve their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the approved donation</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDonationApprovalNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Creates a decline notification for users when managers decline their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the declined donation</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDonationDeclineNotification(string donationID);

        /// <summary>
        /// Creator: 
        /// Created: 03/31/2026
        /// Summary: Creates a donation confirmation notification for the donor.
        /// Last Updated By: 
        /// Last Updated: 03/31/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDonationConfirmationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Creates a re-approval notification for managers when users edit paused/rescheduled donations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="donationID">The ID of the edited donation that needs re-approval</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateReApprovalNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Gets all notifications for a user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The user ID to get notifications for</param>
        /// <returns>List of notifications for the user</returns>
        List<Notification> GetUserNotifications(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Marks a notification as read.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="notificationID">The notification ID to mark as read</param>
        /// <returns>True if the update was successful</returns>
        bool MarkNotificationAsRead(string notificationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Gets the count of unread notifications for a user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The user ID to get unread count for</param>
        /// <returns>Number of unread notifications</returns>
        int GetUnreadNotificationCount(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Creates a delivery reminder notification for users when they need to drop off a donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to deliver</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDeliveryReminderNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Creates a pick-up confirmation notification for users when someone is scheduled to pick up their donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to be picked up</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreatePickUpConfirmationNotification(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Creates a donation receipt notification for UC-DON-19.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        /// </summary>
        /// <param name="receiptID">The ID of the generated receipt</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateDonationReceiptNotification(string receiptID);

        #endregion

        #region Enhanced CRS-VT-48 Methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets unread notifications for a user with enhanced functionality.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>List of unread notifications</returns>
        List<Notification> GetUnreadNotifications(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>User notification preferences</returns>
        NotificationPreferences GetUserNotificationPreferences(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Updates user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="preferences">The notification preferences to update</param>
        /// <returns>True if successful</returns>
        bool UpdateUserNotificationPreferences(NotificationPreferences preferences);

       

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets notification statistics for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>Dictionary with notification counts by type</returns>
        Dictionary<NotificationType, int> GetNotificationStatistics(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Creates a custom notification for admin deactivation actions.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="userID">The user ID to notify</param>
        /// <param name="title">The notification title</param>
        /// <param name="message">The notification message</param>
        /// <param name="category">The notification category</param>
        /// <returns>True if the notification was created successfully</returns>
        bool CreateCustomNotification(string userID, string title, string message, string category);

        #endregion
		
		/// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Sends an approval notification to the applicant
        ///                     whose provider application was approved.
        ///                     CRS-SYS-110   Notify Applicant of Application Decision.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicantUserID">UserID of the approved applicant</param>
        /// <param name="organizationName">Name of the approved organization</param>
        /// <returns>True if notification was created successfully</returns>
        bool NotifyApplicationApproved(string applicantUserID, string organizationName);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Sends a denial notification to the applicant
        ///                     whose provider application was denied.
        ///                     CRS-SYS-110   Notify Applicant of Application Decision.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicantUserID">UserID of the denied applicant</param>
        /// <param name="organizationName">Name of the organization on the application</param>
        /// <param name="reviewNotes">Optional denial reason to include in the message</param>
        /// <returns>True if notification was created successfully</returns>
        bool NotifyApplicationDenied(string applicantUserID, string organizationName,
                                     string reviewNotes = null);

    }
}

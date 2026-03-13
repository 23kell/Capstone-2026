
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Interface for Notification data access for the notification center.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface INotificationAccessor
    {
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
    }
}

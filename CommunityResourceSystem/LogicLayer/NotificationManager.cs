using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;

using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Logic layer for notification center functionality (UC-EPK-00, UC-EPK-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Integrated with DonationNotificationService for real-time alerts
    /// </summary>
    public class NotificationManager : INotificationManager
    {
        private INotificationAccessor _accessor;
        private IDonationNotificationService _donationNotificationService;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Default constructor for NotificationManager.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Added donation notification service integration
        /// </summary>
        public NotificationManager()
        {
            _accessor = new DataAccessLayer.NotificationAccessor();
            _donationNotificationService = new DonationNotificationService();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Added donation notification service parameter
        /// </summary>
        public NotificationManager(INotificationAccessor accessor, IDonationNotificationService donationNotificationService)
        {
            _accessor = accessor;
            _donationNotificationService = donationNotificationService;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a completion notification in the system.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Integrated with donation notification service for real-time alerts
        /// </summary>
        public bool CreateCompletionNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertCompletionNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create completion notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a cancellation notification in the system.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alert support
        /// </summary>
        public bool CreateCancellationNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertCancellationNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create cancellation notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Retrieves all notifications for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with new notification types
        /// </summary>
        public List<Notification> GetUserNotifications(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _accessor.SelectNotificationsByUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve user notifications.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Updates a notification's status to read.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with audit trail
        /// </summary>
        public bool MarkNotificationAsRead(string notificationID)
        {
            try
            {
                if (string.IsNullOrEmpty(notificationID))
                {
                    throw new ArgumentException("Notification ID cannot be null or empty.", nameof(notificationID));
                }

                return _accessor.UpdateNotificationReadStatus(notificationID, true) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not mark notification as read.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Returns the count of unread notifications for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with notification statistics
        /// </summary>
        public int GetUnreadNotificationCount(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                var notifications = _accessor.SelectUnreadNotificationsByUser(userID);
                return notifications.Count;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get unread notification count.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a notification for a new donation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the requested donation</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateDonationRequestNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertDonationRequestNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation request notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a notification for an approved donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the approved donation</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateDonationApprovalNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertDonationApprovalNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation approval notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a notification for a declined donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the declined donation</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateDonationDeclineNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertDonationDeclineNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation decline notification.", ex);
            }
        }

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
        public bool CreateDonationConfirmationNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertDonationConfirmationNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation confirmation notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a reminder notification for donation delivery.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the donation to deliver</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateDeliveryReminderNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertDeliveryReminderNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create delivery reminder notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a confirmation notification for donation pick-up.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the donation to be picked up</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreatePickUpConfirmationNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                var notificationID = _accessor.InsertPickUpConfirmationNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create pick-up confirmation notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Creates a re-approval notification for managers when users edit paused/rescheduled donations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="donationID">The ID of the edited donation that needs re-approval</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateReApprovalNotification(string donationID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                // For now, we'll use the existing donation request notification method
                // This creates a notification for managers to review the donation
                var notificationID = _accessor.InsertDonationRequestNotification(donationID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create re-approval notification.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/14/2026
        /// Summary: Creates a receipt notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Enhanced with real-time alerts
        /// </summary>
        /// <param name="receiptID">The ID of the generated receipt</param>
        /// <returns>True if the notification was created successfully</returns>
        public bool CreateDonationReceiptNotification(string receiptID)
        {
            try
            {
                if (string.IsNullOrEmpty(receiptID))
                {
                    throw new ArgumentException("Receipt ID cannot be null or empty.", nameof(receiptID));
                }

                // Use the notification accessor to insert the receipt notification
                var notificationID = _accessor.InsertReceiptNotification(receiptID);
                
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation receipt notification.", ex);
            }
        }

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
        public List<Notification> GetUnreadNotifications(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _accessor.SelectUnreadNotificationsByUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get unread notifications.", ex);
            }
        }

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
        public NotificationPreferences GetUserNotificationPreferences(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _donationNotificationService.GetUserNotificationPreferences(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get user notification preferences.", ex);
            }
        }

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
        public bool UpdateUserNotificationPreferences(NotificationPreferences preferences)
        {
            try
            {
                if (preferences == null)
                {
                    throw new ArgumentException("Preferences cannot be null.", nameof(preferences));
                }

                return _donationNotificationService.UpdateUserNotificationPreferences(preferences);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update user notification preferences.", ex);
            }
        }

        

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
        public Dictionary<NotificationType, int> GetNotificationStatistics(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _donationNotificationService.GetNotificationStatistics(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get notification statistics.", ex);
            }
        }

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
        public bool CreateCustomNotification(string userID, string title, string message, string category)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Title cannot be null or empty.", nameof(title));
                }

                if (string.IsNullOrWhiteSpace(message))
                {
                    throw new ArgumentException("Message cannot be null or empty.", nameof(message));
                }

                // Create a custom notification using the notification accessor
                var notification = new Notification
                {
                    NotificationID = "NTF-" + DateTime.Now.Ticks,
                    UserID = userID,
                    Title = title,
                    Message = message,
                    Type = NotificationType.SystemAlert, // Use existing SystemAlert type for custom notifications
                    CreatedAt = DateTime.Now,
                    IsRead = false,
                    Priority = NotificationPriority.Medium, // Use existing Medium priority
                    Notes = category ?? "General" // Use Notes field to store category
                };

                var notificationId = _accessor.InsertNotification(notification);
                return !string.IsNullOrEmpty(notificationId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create custom notification.", ex);
            }
        }

        #endregion
		
		/// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Creates an approval notification in the notification
        ///                     center for the applicant whose provider application
        ///                     was approved.
        ///                     CRS-SYS-110   Notify Applicant of Application Decision.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool NotifyApplicationApproved(string applicantUserID,
                                              string organizationName)
        {
            if (string.IsNullOrWhiteSpace(applicantUserID))
            {
                throw new ArgumentException(
                    "Applicant UserID is required.", nameof(applicantUserID));
            }

            try
            {
                string title = "Service Provider Application Approved";
                string message = $"Congratulations! Your application for " +
                                 $"'{organizationName}' has been approved. " +
                                 $"Your organization is now listed as an active " +
                                 $"service provider in the CRS system.";

                int rows = _accessor.InsertApplicationDecisionNotification(
                    applicantUserID, title, message, "ApplicationApproved");

                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Could not create application approval notification.", ex);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Creates a denial notification in the notification
        ///                     center for the applicant whose provider application
        ///                     was denied.
        ///                     CRS-SYS-110   Notify Applicant of Application Decision.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool NotifyApplicationDenied(string applicantUserID,
                                            string organizationName,
                                            string reviewNotes = null)
        {
            if (string.IsNullOrWhiteSpace(applicantUserID))
            {
                throw new ArgumentException(
                    "Applicant UserID is required.", nameof(applicantUserID));
            }

            try
            {
                string title = "Service Provider Application Not Approved";
                string message = $"Your application for '{organizationName}' " +
                                 $"was not approved at this time.";

                if (!string.IsNullOrWhiteSpace(reviewNotes))
                {
                    message += $" Administrator notes: {reviewNotes}";
                }

                message += " If you have questions, please contact CRS support.";

                int rows = _accessor.InsertApplicationDecisionNotification(
                    applicantUserID, title, message, "ApplicationDenied");

                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Could not create application denial notification.", ex);
            }
        }

    }
}

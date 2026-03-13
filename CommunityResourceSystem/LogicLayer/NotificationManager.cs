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
    /// Last Updated: 02/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class NotificationManager : INotificationManager
    {
        private INotificationAccessor _accessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Default constructor for NotificationManager.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public NotificationManager()
        {
            _accessor = new DataAccessLayer.NotificationAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public NotificationManager(INotificationAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a completion notification in the system.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int GetUnreadNotificationCount(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                var notifications = _accessor.SelectNotificationsByUser(userID);
                return notifications.Count(n => !n.IsRead);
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Creates a reminder notification for donation delivery.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 02/15/2026
        /// What Was Changed: Initial Creation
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
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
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
        /// Created: 03/04/2026
        /// Summary: Creates a donation receipt notification for UC-DON-19.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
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

                // Get receipt details to determine the user and donation information
                var donationAccessor = new DataAccessLayer.DonationAccessor();
                var receipt = donationAccessor.GetReceiptDetails(receiptID);
                
                if (receipt == null)
                {
                    throw new InvalidOperationException($"Receipt with ID {receiptID} not found.");
                }

                // Create a notification for the user about their receipt
                var notification = new Notification
                {
                    NotificationID = Guid.NewGuid().ToString(),
                    UserID = receipt.UserID,
                    Title = "Donation Receipt Generated",
                    Message = $"Your donation receipt has been generated. Receipt ID: {receiptID}. Thank you for your generosity!",
                    Type = "Receipt",
                    DonationID = receipt.DonationID,
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };

                var notificationID = _accessor.InsertCompletionNotification(receiptID);
                return !string.IsNullOrEmpty(notificationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create donation receipt notification.", ex);
            }
        }
    }
}

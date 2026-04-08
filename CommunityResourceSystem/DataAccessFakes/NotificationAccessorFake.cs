using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{/// <summary>
 /// Creator: Yahya Halim
 /// Created: 02/15/2026
 /// Summary: Fake implementation of INotificationAccessor for testing UC-EPK-00 and UC-EPK-01.
 ///         Provides in-memory data storage and manipulation without database dependency
 ///         UPDATED: Now follows same pattern as ServiceProviderAccessorFake with helper methods
 /// Last Updated By: Yahya Halim
 /// Last Updated: 02/23/2026
 /// What Was Changed: 
 /// </summary>
    public class NotificationAccessorFake : INotificationAccessor
    {
        public string? CompletionNotificationResult { get; set; }
        public string? CancellationNotificationResult { get; set; }
        public string LastCompletionDonationID { get; set; } = string.Empty;
        public string LastCancellationDonationID { get; set; } = string.Empty;
        public Dictionary<string, bool> UpdatedNotifications { get; set; } = new();
        public Dictionary<string, List<Notification>> NotificationsByUser { get; set; } = new();

        public NotificationAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: NOTIF-{YYYYMMDD}-{6-random}
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake notification for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public void AddFakeNotification(string userID, Notification notification)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            if (!NotificationsByUser.ContainsKey(userID))
            {
                NotificationsByUser[userID] = new List<Notification>();
            }
            NotificationsByUser[userID].Add(notification);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public void ClearFakeData()
        {
            NotificationsByUser.Clear();
            UpdatedNotifications.Clear();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of notifications for verification
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int GetNotificationCount()
        {
            return NotificationsByUser.Values.Sum(list => list.Count);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of notifications for a specific user
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int GetNotificationCountForUser(string userID)
        {
            return NotificationsByUser.ContainsKey(userID) ? NotificationsByUser[userID].Count : 0;
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        public string? InsertCompletionNotification(string donationID)
        {
            LastCompletionDonationID = donationID;

            // Create a mock completion notification
            var notification = new Notification
            {
                NotificationID = CompletionNotificationResult ?? "notif-comp-123",
                UserID = "user-123",
                Title = "Donation Completed",
                Message = $"Your donation request {donationID} has been completed successfully!",
                Type = "Completion",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            AddNotificationToUser("user-123", notification);
            return CompletionNotificationResult;
        }

        public string? InsertCancellationNotification(string donationID)
        {
            LastCancellationDonationID = donationID;

            // Create a mock cancellation notification
            var notification = new Notification
            {
                NotificationID = CancellationNotificationResult ?? "notif-cancel-123",
                UserID = "user-123",
                Title = "Donation Cancelled",
                Message = $"Your donation request {donationID} has been cancelled.",
                Type = "Cancellation",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            AddNotificationToUser("user-123", notification);
            return CancellationNotificationResult;
        }

        public List<Notification> SelectNotificationsByUser(string userID)
        {
            if (NotificationsByUser.ContainsKey(userID))
            {
                return NotificationsByUser[userID].OrderByDescending(n => n.CreatedAt).ToList();
            }
            return new List<Notification>();
        }

        public string? InsertDonationRequestNotification(string donationID)
        {
            // Create a mock request notification
            var notification = new Notification
            {
                NotificationID = "notif-req-" + Guid.NewGuid().ToString(),
                UserID = "manager-123", // Mock manager
                Title = "Donation Request",
                Message = $"New donation request {donationID} pending approval.",
                Type = "DonationRequest",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            AddNotificationToUser("manager-123", notification); // Assuming manager-123 is manager
            return notification.NotificationID;
        }

        public string? InsertDonationApprovalNotification(string donationID)
        {
            // Create a mock approval notification
            var notification = new Notification
            {
                NotificationID = "notif-appr-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Donation Approved",
                Message = $"Your donation {donationID} has been approved.",
                Type = "DonationApproval",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public string? InsertDonationDeclineNotification(string donationID)
        {
            // Create a mock decline notification
            var notification = new Notification
            {
                NotificationID = "notif-decl-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Donation Declined",
                Message = $"Your donation {donationID} has been declined.",
                Type = "DonationDecline",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public int UpdateNotificationReadStatus(string notificationID, bool isRead)
        {
            UpdatedNotifications[notificationID] = isRead;

            // Update notification in user's list
            foreach (var userNotifications in NotificationsByUser.Values)
            {
                var notification = userNotifications.FirstOrDefault(n => n.NotificationID == notificationID);
                if (notification != null)
                {
                    notification.IsRead = isRead;
                    return 1;
                }
            }

            return 0;
        }

        private void AddNotificationToUser(string userID, Notification notification)
        {
            if (!NotificationsByUser.ContainsKey(userID))
            {
                NotificationsByUser[userID] = new List<Notification>();
            }
            NotificationsByUser[userID].Add(notification);
        }

        public string? InsertDeliveryReminderNotification(string donationID)
        {
            var notification = new Notification
            {
                NotificationID = "notif-del-rem-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Delivery Reminder",
                Message = $"Please remember to deliver your donation {donationID}.",
                Type = "DeliveryReminder",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public string? InsertPickUpConfirmationNotification(string donationID)
        {
            var notification = new Notification
            {
                NotificationID = "notif-pu-conf-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Pick-up Confirmation",
                Message = $"Did someone pick up your donation {donationID}?",
                Type = "PickUpConfirmation",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public int InsertApplicationDecisionNotification(string userID, string title,
                                                         string message, string type)
        {
            var notification = new Notification
            {
                NotificationID = "notif-app-decision-" + Guid.NewGuid().ToString(),
                UserID = userID,
                Title = title,
                Message = message,
                Type = type,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            if (!NotificationsByUser.ContainsKey(userID))
            {
                NotificationsByUser[userID] = new List<Notification>();
            }
            NotificationsByUser[userID].Add(notification);

            return 1;
        }
    }
}

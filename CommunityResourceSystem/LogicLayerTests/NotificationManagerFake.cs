using System;
using System.Collections.Generic;
using System.Linq;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/24/2026
    /// Summary: Fake implementation of INotificationManager for testing purposes.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Added notification preferences, business announcements, and real-time alerts
    /// </summary>
    public class NotificationManagerFake : INotificationManager
    {
        

        public bool CreateCompletionNotification(string donationID)
        {
            return true;
        }

        public bool CreateCancellationNotification(string donationID)
        {
            return true;
        }

        public bool CreateDonationRequestNotification(string donationID)
        {
            return true;
        }

        public bool CreateDonationApprovalNotification(string donationID)
        {
            return true;
        }

        public bool CreateDonationDeclineNotification(string donationID)
        {
            return true;
        }

        public bool CreateDonationConfirmationNotification(string donationID)
        {
            return true;
        }

        public List<Notification> GetUserNotifications(string userID)
        {
            return new List<Notification>();
        }

        public bool MarkNotificationAsRead(string notificationID)
        {
            return true;
        }

        public int GetUnreadNotificationCount(string userID)
        {
            return 0;
        }

        public bool CreateDeliveryReminderNotification(string donationID)
        {
            return true;
        }

        public bool CreatePickUpConfirmationNotification(string donationID)
        {
            return true;
        }


        // ── Capture lists for assertion in tests ─────────────────────────────

        /// <summary>
        /// Records every (applicantUserID, organizationName) pair passed to
        /// NotifyApplicationApproved so tests can assert it was called correctly.
        /// </summary>
        public List<(string UserID, string OrgName)> CapturedApprovals { get; }
            = new List<(string, string)>();

        /// <summary>
        /// Records every (applicantUserID, organizationName, reviewNotes) tuple
        /// passed to NotifyApplicationDenied so tests can assert it was called correctly.
        /// </summary>
        public List<(string UserID, string OrgName, string Notes)> CapturedDenials { get; }
            = new List<(string, string, string)>();

        /// <summary>
        /// Clears all captured state between tests.
        /// </summary>
        public void Reset()
        {
            CapturedApprovals.Clear();
            CapturedDenials.Clear();
        }

        public bool CreateReApprovalNotification(string donationID)
        {
            return true;
        }

        public bool CreateDonationReceiptNotification(string receiptID)
        {
            return true;
        }



        public List<Notification> GetUnreadNotifications(string userID)
        {
            // Return sample unread notifications for testing
            return new List<Notification>
            {
                new Notification
                {
                    NotificationID = "NOT-FAKE-001",
                    UserID = userID,
                    Title = "Test Unread Notification",
                    Message = "This is a test unread notification",
                    Type = NotificationType.TransactionUpdate,
                    Priority = NotificationPriority.Medium,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                }
            };
        }

        public NotificationPreferences GetUserNotificationPreferences(string userID)
        {
            // Return default preferences for testing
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

        public bool UpdateUserNotificationPreferences(NotificationPreferences preferences)
        {
            // Simulate successful update
            return preferences != null && !string.IsNullOrEmpty(preferences.UserID);
        }

        public List<NotificationOperationResult> CreateBusinessAnnouncementNotifications(BusinessAnnouncement announcement)
        {
            var results = new List<NotificationOperationResult>();
            
            if (announcement != null && !string.IsNullOrEmpty(announcement.BusinessID))
            {
                // Simulate creating notifications for multiple donors
                var donorIDs = new[] { "USER-FAKE-001", "USER-FAKE-002", "USER-FAKE-003" };
                
                foreach (var donorID in donorIDs)
                {
                    results.Add(NotificationOperationResult.Successful(
                        "Business announcement notification created successfully",
                        $"NOT-BIZ-{Guid.NewGuid()}",
                        1,
                        true // Real-time alert sent
                    ));
                }
            }
            else
            {
                results.Add(NotificationOperationResult.Failed("Invalid announcement data"));
            }
            
            return results;
        }

        public Dictionary<NotificationType, int> GetNotificationStatistics(string userID)
        {
            // Return sample statistics for testing
            return new Dictionary<NotificationType, int>
            {
                { NotificationType.TransactionUpdate, 5 },
                { NotificationType.BusinessAnnouncement, 2 },
                { NotificationType.DonationStatus, 3 },
                { NotificationType.ReceiptGenerated, 1 },
                { NotificationType.DeliveryReminder, 2 },
                { NotificationType.SystemAlert, 1 }
            };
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
            // Fake implementation always returns true for testing
            return true;
        }
		
		 // ── CRS-SYS-110 ──────────────────────────────────────────────────────


		 /// <summary>
		 /// Creator:            Edward McKeown
		 /// Created:            03/29/2026
		 /// Summary:            Records the call so tests can inspect CapturedApprovals.
		 ///                     CRS-SYS-110 — Notify Applicant of Application Decision.
		 /// Last Updated By:    Edward McKeown
		 /// Last Updated:       03/29/2026
		 /// What Was Changed:   Initial Creation.
		 /// </summary>
		 public bool NotifyApplicationApproved(string applicantUserID,
											   string organizationName)
		 {
			 CapturedApprovals.Add((applicantUserID, organizationName));
			 return true;
		 }

		 /// <summary>
		 /// Creator:            Edward McKeown
		 /// Created:            03/29/2026
		 /// Summary:            Records the call so tests can inspect CapturedDenials.
		 ///                     CRS-SYS-110 — Notify Applicant of Application Decision.
		 /// Last Updated By:    Edward McKeown
		 /// Last Updated:       03/29/2026
		 /// What Was Changed:   Initial Creation.
		 /// </summary>
		 public bool NotifyApplicationDenied(string applicantUserID,
											 string organizationName,
											 string reviewNotes = null)
		 {
			 CapturedDenials.Add((applicantUserID, organizationName, reviewNotes));
			 return true;
		 }

        

    }
}
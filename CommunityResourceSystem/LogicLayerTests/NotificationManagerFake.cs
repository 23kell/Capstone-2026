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
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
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
    }
}
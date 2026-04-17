using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Unit tests for DonationNotificationService (CRS-VT-48).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48
    /// </summary>
    [TestClass]
    public class DonationNotificationServiceTests
    {
        private NotificationAccessorFake _fakeNotificationAccessor;
        private DonationAccessorFake _fakeDonationAccessor;
        private UserAccessorFake _fakeUserAccessor;
        private DonationNotificationService _service;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Initializes test dependencies before each test.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _fakeNotificationAccessor = new NotificationAccessorFake();
            _fakeDonationAccessor = new DonationAccessorFake();
            _fakeUserAccessor = new UserAccessorFake();
            _service = new DonationNotificationService(_fakeNotificationAccessor, _fakeDonationAccessor, _fakeUserAccessor);
        }

        #region Donation Status Notification Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateDonationStatusNotification returns success for valid donation approval.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateDonationStatusNotification_ValidApproval_ReturnsSuccess()
        {
            // Arrange
            string donationID = "TEST-DON-001";
            string newStatus = "Approved";
            string oldStatus = "Pending";

            // Act
            var result = _service.CreateDonationStatusNotification(donationID, newStatus, oldStatus);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.NotificationID);
            Assert.IsTrue(result.RealTimeAlertSent);
            Assert.AreEqual(1, result.RowsAffected);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateDonationStatusNotification returns failure for invalid donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateDonationStatusNotification_InvalidDonationID_ReturnsFailure()
        {
            // Arrange
            string donationID = "";
            string newStatus = "Approved";
            string oldStatus = "Pending";

            // Act
            var result = _service.CreateDonationStatusNotification(donationID, newStatus, oldStatus);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.NotificationID);
            Assert.IsFalse(result.RealTimeAlertSent);
            Assert.AreEqual(0, result.RowsAffected);
            Assert.IsTrue(result.Message.Contains("Donation ID cannot be null or empty"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateDonationStatusNotification handles donation completion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateDonationStatusNotification_DonationCompletion_ReturnsSuccess()
        {
            // Arrange
            string donationID = "TEST-DON-002";
            string newStatus = "Completed";
            string oldStatus = "Approved";

            // Act
            var result = _service.CreateDonationStatusNotification(donationID, newStatus, oldStatus);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.NotificationID);
            Assert.IsTrue(result.RealTimeAlertSent);
            Assert.AreEqual(1, result.RowsAffected);
        }

        #endregion

        

        #region Notification Preferences Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that GetUserNotificationPreferences returns default preferences for new user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetUserNotificationPreferences_NewUser_ReturnsDefaultPreferences()
        {
            // Arrange
            string userID = "USER-001";

            // Act
            var preferences = _service.GetUserNotificationPreferences(userID);

            // Assert
            Assert.IsNotNull(preferences);
            Assert.AreEqual(userID, preferences.UserID);
            Assert.IsTrue(preferences.EnableRealTimeAlerts);
            Assert.IsTrue(preferences.EnableTransactionNotifications);
            Assert.IsTrue(preferences.EnableBusinessAnnouncements);
            Assert.AreEqual(NotificationPriority.Medium, preferences.MinimumAlertPriority);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that UpdateUserNotificationPreferences updates preferences successfully.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void UpdateUserNotificationPreferences_ValidPreferences_ReturnsTrue()
        {
            // Arrange
            var preferences = new NotificationPreferences
            {
                UserID = "USER-002",
                EnableRealTimeAlerts = false,
                EnableTransactionNotifications = true,
                EnableBusinessAnnouncements = false,
                MinimumAlertPriority = NotificationPriority.High,
                UpdatedBy = "TestUser"
            };

            // Act
            bool result = _service.UpdateUserNotificationPreferences(preferences);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that UpdateUserNotificationPreferences handles null preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void UpdateUserNotificationPreferences_NullPreferences_ReturnsFalse()
        {
            // Arrange
            NotificationPreferences preferences = null;

            // Act
            _service.UpdateUserNotificationPreferences(preferences);
        }

        #endregion

        #region Real-time Alert Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that ShouldSendRealTimeAlert returns true for enabled notifications.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ShouldSendRealTimeAlert_EnabledNotifications_ReturnsTrue()
        {
            // Arrange
            string userID = "USER-003";
            NotificationType notificationType = NotificationType.TransactionUpdate;
            NotificationPriority priority = NotificationPriority.Medium;

            // Act
            bool result = _service.ShouldSendRealTimeAlert(userID, notificationType, priority);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that ShouldSendRealTimeAlert returns false for disabled notifications.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ShouldSendRealTimeAlert_DisabledNotifications_ReturnsFalse()
        {
            // Arrange - Create a user with disabled real-time alerts
            var preferences = new NotificationPreferences
            {
                UserID = "USER-004",
                EnableRealTimeAlerts = false,
                EnableTransactionNotifications = true,
                EnableBusinessAnnouncements = true,
                MinimumAlertPriority = NotificationPriority.Medium,
                UpdatedBy = "TestUser"
            };
            _service.UpdateUserNotificationPreferences(preferences);

            string userID = "USER-004";
            NotificationType notificationType = NotificationType.TransactionUpdate;
            NotificationPriority priority = NotificationPriority.Medium;

            // Act
            bool result = _service.ShouldSendRealTimeAlert(userID, notificationType, priority);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that ShouldSendRealTimeAlert respects minimum priority settings.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ShouldSendRealAlert_LowPriorityBelowThreshold_ReturnsFalse()
        {
            // Arrange - Create a user with high minimum priority
            var preferences = new NotificationPreferences
            {
                UserID = "USER-005",
                EnableRealTimeAlerts = true,
                EnableTransactionNotifications = true,
                EnableBusinessAnnouncements = true,
                MinimumAlertPriority = NotificationPriority.High,
                UpdatedBy = "TestUser"
            };
            _service.UpdateUserNotificationPreferences(preferences);

            string userID = "USER-005";
            NotificationType notificationType = NotificationType.TransactionUpdate;
            NotificationPriority priority = NotificationPriority.Low; // Below threshold

            // Act
            bool result = _service.ShouldSendRealTimeAlert(userID, notificationType, priority);

            // Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region Donation Fulfillment Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateDonationFulfillmentNotification creates notification successfully.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateDonationFulfillmentNotification_ValidDonation_ReturnsSuccess()
        {
            // Arrange
            string donationID = "TEST-DON-003";

            // Act
            var result = _service.CreateDonationFulfillmentNotification(donationID);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.NotificationID);
            Assert.IsTrue(result.RealTimeAlertSent);
            Assert.AreEqual(1, result.RowsAffected);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateDonationFulfillmentNotification handles invalid donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateDonationFulfillmentNotification_InvalidDonationID_ReturnsFailure()
        {
            // Arrange
            string donationID = "";

            // Act
            var result = _service.CreateDonationFulfillmentNotification(donationID);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.NotificationID);
            Assert.IsFalse(result.RealTimeAlertSent);
            Assert.AreEqual(0, result.RowsAffected);
        }

        #endregion

        #region Notification Statistics Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that GetNotificationStatistics returns statistics for user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetNotificationStatistics_ValidUser_ReturnsStatistics()
        {
            // Arrange
            string userID = "USER-006";

            // Act
            var statistics = _service.GetNotificationStatistics(userID);

            // Assert
            Assert.IsNotNull(statistics);
            Assert.IsInstanceOfType<Dictionary<NotificationType, int>>(statistics);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that GetNotificationStatistics handles invalid user ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetNotificationStatistics_InvalidUserID_ThrowsException()
        {
            // Arrange
            string userID = "";

            // Act
            _service.GetNotificationStatistics(userID);

            // Assert - Expected exception
        }

        #endregion

        #region Unread Notifications Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that GetUnreadNotifications returns unread notifications for user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetUnreadNotifications_ValidUser_ReturnsNotifications()
        {
            // Arrange
            string userID = "USER-007";

            // Act
            var notifications = _service.GetUnreadNotifications(userID);

            // Assert
            Assert.IsNotNull(notifications);
            Assert.IsInstanceOfType<List<Notification>>(notifications);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that GetUnreadNotifications handles invalid user ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetUnreadNotifications_InvalidUserID_ThrowsException()
        {
            // Arrange
            string userID = "";

            // Act
            _service.GetUnreadNotifications(userID);

            // Assert - Expected exception
        }

        #endregion

        #region Receipt Notification Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateReceiptNotification creates notification successfully.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateReceiptNotification_ValidReceiptID_ReturnsSuccess()
        {
            // Arrange
            string receiptID = "REC-001";

            // Act
            var result = _service.CreateReceiptNotification(receiptID);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.NotificationID);
            Assert.AreEqual(1, result.RowsAffected);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Tests that CreateReceiptNotification handles invalid receipt ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void CreateReceiptNotification_InvalidReceiptID_ReturnsFailure()
        {
            // Arrange
            string receiptID = "";

            // Act
            var result = _service.CreateReceiptNotification(receiptID);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.NotificationID);
            Assert.AreEqual(0, result.RowsAffected);
            Assert.IsTrue(result.Message.Contains("Receipt ID cannot be null or empty"));
        }

        #endregion
    }
}

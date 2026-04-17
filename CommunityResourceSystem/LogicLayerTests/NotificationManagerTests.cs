using DataAccessFakes;
using LogicLayer;


namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Unit tests for NotificationManager (UC-EPK-00, UC-EPK-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/15/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    [TestClass]
    public class NotificationManagerTests
    {
        private NotificationAccessorFake _fakeAccessor;
        private NotificationManager _manager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Initializes test dependencies before each test.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _fakeAccessor = new NotificationAccessorFake();
            var fakeDonationNotificationService = new DonationNotificationServiceFake();
            _manager = new NotificationManager(_fakeAccessor, fakeDonationNotificationService);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCompletionNotification returns true for valid donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCompletionNotification_ValidDonationID_ReturnsTrue()
        {
            // Arrange
            _fakeAccessor.CompletionNotificationResult = "notif-comp-123";
            string donationID = "DONATION-001";

            // Act
            var result = _manager.CreateCompletionNotification(donationID);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(donationID, _fakeAccessor.LastCompletionDonationID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCompletionNotification throws exception for null donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCompletionNotification_NullDonationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.CreateCompletionNotification(null));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCompletionNotification throws exception for empty donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCompletionNotification_EmptyDonationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.CreateCompletionNotification(""));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCancellationNotification returns true for valid donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCancellationNotification_ValidDonationID_ReturnsTrue()
        {
            // Arrange
            _fakeAccessor.CancellationNotificationResult = "notif-cancel-123";
            string donationID = "DONATION-002";

            // Act
            var result = _manager.CreateCancellationNotification(donationID);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(donationID, _fakeAccessor.LastCancellationDonationID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCancellationNotification throws exception for null donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCancellationNotification_NullDonationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.CreateCancellationNotification(null));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that CreateCancellationNotification throws exception for empty donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void CreateCancellationNotification_EmptyDonationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.CreateCancellationNotification(""));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserNotifications returns notifications for valid user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUserNotifications_ValidUserID_ReturnsNotifications()
        {
            // Arrange
            string userID = "user-123";
            _fakeAccessor.CompletionNotificationResult = "notif-comp-123";
            _manager.CreateCompletionNotification("DONATION-001");

            // Act
            var notifications = _manager.GetUserNotifications(userID);

            // Assert
            Assert.IsNotNull(notifications);
            Assert.IsTrue(notifications.Count > 0);
            Assert.AreEqual(DataDomain.NotificationType.DonationStatus, notifications[0].Type);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserNotifications throws exception for null user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserNotifications throws exception for null user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUserNotifications_NullUserID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.GetUserNotifications(null));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserNotifications throws exception for empty user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUserNotifications_EmptyUserID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.GetUserNotifications(""));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that MarkNotificationAsRead returns true for valid notification ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void MarkNotificationAsRead_ValidNotificationID_ReturnsTrue()
        {
            // Arrange
            string notificationID = "notif-comp-123";
            _fakeAccessor.CompletionNotificationResult = notificationID;
            _manager.CreateCompletionNotification("DONATION-001");

            // Act
            var result = _manager.MarkNotificationAsRead(notificationID);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(_fakeAccessor.UpdatedNotifications[notificationID]);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that MarkNotificationAsRead throws exception for null notification ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void MarkNotificationAsRead_NullNotificationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.MarkNotificationAsRead(null));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that MarkNotificationAsRead throws exception for empty notification ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void MarkNotificationAsRead_EmptyNotificationID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.MarkNotificationAsRead(""));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUnreadNotificationCount returns count for user with unread notifications.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUnreadNotificationCount_UserWithUnreadNotifications_ReturnsCount()
        {
            // Arrange
            string userID = "user-123";
            _fakeAccessor.CompletionNotificationResult = "notif-comp-123";
            _fakeAccessor.CancellationNotificationResult = "notif-cancel-123";
            
            _manager.CreateCompletionNotification("DONATION-001");
            _manager.CreateCancellationNotification("DONATION-002");

            // Act
            var unreadCount = _manager.GetUnreadNotificationCount(userID);

            // Assert
            Assert.AreEqual(2, unreadCount);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUnreadNotificationCount returns zero for user with no notifications.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUnreadNotificationCount_UserWithNoNotifications_ReturnsZero()
        {
            // Arrange
            string userID = "user-456";

            // Act
            var unreadCount = _manager.GetUnreadNotificationCount(userID);

            // Assert
            Assert.AreEqual(0, unreadCount);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUnreadNotificationCount throws exception for null user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUnreadNotificationCount_NullUserID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.GetUnreadNotificationCount(null));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUnreadNotificationCount throws exception for empty user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void GetUnreadNotificationCount_EmptyUserID_ThrowsException()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ApplicationException>(() => _manager.GetUnreadNotificationCount(""));
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }
    }
}

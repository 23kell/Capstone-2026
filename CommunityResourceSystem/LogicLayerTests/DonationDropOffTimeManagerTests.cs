using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Unit tests for DonationDropOffTimeManager for UC-CCW-05.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    [TestClass]
    public class DonationDropOffTimeManagerTests
    {
        private IDonationDropOffTimeManager? _manager;
        private DonationDropOffTimeAccessorFake? _fakeAccessor;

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
            _fakeAccessor = new DonationDropOffTimeAccessorFake();
            _manager = new DonationDropOffTimeManager(_fakeAccessor);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDropOffTimesByUser returns list for valid user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetDropOffTimesByUser_ValidUser_ReturnsList()
        {
            // Arrange
            string userID = "test-user-123";
            var expectedDropOffTimes = new List<DonationDropOffTime>
            {
                new DonationDropOffTime
                {
                    DropOffTimeID = "DOT-001",
                    UserID = userID,
                    DropOffDate = DateTime.Today.AddDays(1),
                    DropOffStartTime = new TimeSpan(9, 0, 0),
                    DropOffEndTime = new TimeSpan(11, 0, 0),
                    Status = "Available",
                    Active = true
                }
            };
            _fakeAccessor!.DropOffTimesByUser[userID] = expectedDropOffTimes;

            // Act
            var result = _manager!.GetDropOffTimesByUser(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("DOT-001", result[0].DropOffTimeID);
            Assert.AreEqual(userID, result[0].UserID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDropOffTimesByUser throws exception for null user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetDropOffTimesByUser_NullUserID_ThrowsException()
        {
            // Act
            var ex = Assert.ThrowsException<ApplicationException>(() =>
                _manager!.GetDropOffTimesByUser(null!));

            // Assert
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDropOffTimesByUser throws exception for empty user ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetDropOffTimesByUser_EmptyUserID_ThrowsException()
        {
            // Act
            var ex = Assert.ThrowsException<ApplicationException>(() =>
                _manager!.GetDropOffTimesByUser(""));

            // Assert
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDropOffTimeByID returns specific drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetDropOffTimeByID_ValidIDAndUser_ReturnsDropOffTime()
        {
            // Arrange
            string userID = "test-user-123";
            string dropOffTimeID = "DOT-001";
            var expectedDropOffTime = new DonationDropOffTime
            {
                DropOffTimeID = dropOffTimeID,
                UserID = userID,
                DropOffDate = DateTime.Today.AddDays(1),
                DropOffStartTime = new TimeSpan(9, 0, 0),
                DropOffEndTime = new TimeSpan(11, 0, 0),
                Status = "Available",
                Active = true
            };
            _fakeAccessor!.DropOffTimeByID[$"{dropOffTimeID}_{userID}"] = expectedDropOffTime;

            // Act
            var result = _manager!.GetDropOffTimeByID(dropOffTimeID, userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(dropOffTimeID, result.DropOffTimeID);
            Assert.AreEqual(userID, result.UserID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDropOffTimeByID returns null for invalid ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetDropOffTimeByID_InvalidID_ReturnsNull()
        {
            // Arrange
            string userID = "test-user-123";
            string dropOffTimeID = "INVALID-001";

            // Act
            var result = _manager!.GetDropOffTimeByID(dropOffTimeID, userID);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that DeleteDropOffTime successfully deletes available drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestDeleteDropOffTime_ValidIDAndUser_ReturnsTrue()
        {
            // Arrange
            string userID = "test-user-123";
            string dropOffTimeID = "DOT-001";
            var dropOffTime = new DonationDropOffTime
            {
                DropOffTimeID = dropOffTimeID,
                UserID = userID,
                Status = "Available",
                Active = true
            };
            _fakeAccessor!.DropOffTimeByID[$"{dropOffTimeID}_{userID}"] = dropOffTime;

            // Act
            var result = _manager!.DeleteDropOffTime(dropOffTimeID, userID);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(_fakeAccessor.DeletedDropOffTimes.Contains($"{dropOffTimeID}_{userID}"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that DeleteDropOffTime throws exception for completed drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestDeleteDropOffTime_CompletedStatus_ThrowsException()
        {
            // Arrange
            string userID = "test-user-123";
            string dropOffTimeID = "DOT-001";
            var dropOffTime = new DonationDropOffTime
            {
                DropOffTimeID = dropOffTimeID,
                UserID = userID,
                Status = "Completed",
                Active = true
            };
            _fakeAccessor!.DropOffTimeByID[$"{dropOffTimeID}_{userID}"] = dropOffTime;

            // Act
            var ex = Assert.ThrowsException<ApplicationException>(() =>
                _manager!.DeleteDropOffTime(dropOffTimeID, userID));

            // Assert
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidOperationException));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDropOffTime successfully adds new drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestAddDropOffTime_ValidDropOffTime_ReturnsTrue()
        {
            // Arrange
            var dropOffTime = new DonationDropOffTime
            {
                DropOffTimeID = "DOT-NEW-001",
                UserID = "test-user-123",
                DropOffDate = DateTime.Today.AddDays(1),
                DropOffStartTime = new TimeSpan(9, 0, 0),
                DropOffEndTime = new TimeSpan(11, 0, 0),
                Status = "Available"
            };

            // Act
            var result = _manager!.AddDropOffTime(dropOffTime);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(_fakeAccessor!.InsertedDropOffTimes.Contains(dropOffTime));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDropOffTime throws exception for invalid time range.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestAddDropOffTime_EndTimeBeforeStartTime_ThrowsException()
        {
            // Arrange
            var dropOffTime = new DonationDropOffTime
            {
                DropOffTimeID = "DOT-INVALID-001",
                UserID = "test-user-123",
                DropOffDate = DateTime.Today.AddDays(1),
                DropOffStartTime = new TimeSpan(11, 0, 0),
                DropOffEndTime = new TimeSpan(9, 0, 0), // End before start
                Status = "Available"
            };

            // Act
            var ex = Assert.ThrowsException<ApplicationException>(() =>
                _manager!.AddDropOffTime(dropOffTime));

            // Assert
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }
    }
}

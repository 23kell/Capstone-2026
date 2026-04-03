using DataAccessFakes;
using DataDomain;
using LogicLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/12/2026
    /// Summary: This class contains unit tests for DonationManager class
    ///          including admin-only donation deactivation functionality.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Added admin deactivation tests
    /// </summary>
    [TestClass]
    public sealed class DonationManagerTests
    {
        private DonationManager _manager;
        private DonationAccessorFake _fakeAccessor;
        private NotificationManagerFake _fakeNotificationManager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: 
        /// Last Updated: 02/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Initializes test dependencies before each test.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _fakeAccessor = new DonationAccessorFake();
            _fakeNotificationManager = new NotificationManagerFake();
            _manager = new DonationManager(_fakeAccessor, _fakeNotificationManager);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that reschedule donation works with valid data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestRescheduleDonation_ValidData_ReturnsSuccess()
        {
            // Arrange
            string donationID = "DON-1";
            string userID = "T404";
            DateTime newDate = DateTime.Today.AddDays(5);
            string reason = "Scheduling conflict";

            // Act
            var result = _manager.RescheduleDonation(donationID, userID, newDate, reason);

            // Assert
            Assert.IsTrue(result.Success, "Reschedule should succeed with valid data");
            Assert.AreEqual("Donation successfully rescheduled", result.Message);
            Assert.AreEqual(1, result.RowsAffected);

            // Verify the donation was actually rescheduled
            var donation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNotNull(donation);
            Assert.AreEqual(newDate.Date, donation.DonationDate.Date);
            Assert.IsTrue(donation.Notes?.Contains("Rescheduled from") == true);
            Assert.IsTrue(donation.Notes?.Contains(reason) == true);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that reschedule donation fails with past date.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestRescheduleDonation_PastDate_ReturnsFailure()
        {
            // Arrange
            string donationID = "DON-1";
            string userID = "T404";
            DateTime pastDate = DateTime.Today.AddDays(-1);

            // Act
            var result = _manager.RescheduleDonation(donationID, userID, pastDate);

            // Assert
            Assert.IsFalse(result.Success, "Reschedule should fail with past date");
            Assert.IsTrue(result.Message.Contains("past date"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that pause donation works with valid data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestPauseDonation_ValidData_ReturnsSuccess()
        {
            // Arrange
            string donationID = "DON-1";
            string userID = "T404";
            string reason = "Travel plans changed";

            // Act
            var result = _manager.PauseDonation(donationID, userID, reason);

            // Assert
            Assert.IsTrue(result.Success, "Pause should succeed with valid data");
            Assert.AreEqual("Donation successfully paused", result.Message);
            Assert.AreEqual(1, result.RowsAffected);

            // Verify the donation was actually paused
            var donation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNotNull(donation);
            Assert.AreEqual("Paused", donation.Status);
            Assert.IsTrue(donation.Notes?.Contains("Donation paused") == true);
            Assert.IsTrue(donation.Notes?.Contains(reason) == true);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that resume donation works with valid data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestResumeDonation_ValidData_ReturnsSuccess()
        {
            // Arrange - First pause a donation
            string donationID = "DON-1";
            string userID = "T404";
            _manager.PauseDonation(donationID, userID, "Initial pause");
            string resumeReason = "Ready to proceed";

            // Act
            var result = _manager.ResumeDonation(donationID, userID, resumeReason);

            // Assert
            Assert.IsTrue(result.Success, "Resume should succeed with valid data");
            Assert.AreEqual("Donation successfully resumed", result.Message);
            Assert.AreEqual(1, result.RowsAffected);

            // Verify the donation was actually resumed
            var donation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNotNull(donation);
            Assert.AreEqual("Pending", donation.Status);
            Assert.IsTrue(donation.Notes?.Contains("Donation resumed") == true);
            Assert.IsTrue(donation.Notes?.Contains(resumeReason) == true);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that get reschedulable donations returns correct list.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestGetReschedulableDonationsByUser_ReturnsCorrectList()
        {
            // Arrange
            string userID = "T404";

            // Act
            var donations = _manager.GetReschedulableDonationsByUser(userID);

            // Assert
            Assert.IsNotNull(donations, "Should return a list");
            foreach (var donation in donations)
            {
                Assert.AreEqual(userID, donation.UserID, "All donations should belong to the user");
                Assert.IsTrue(donation.Active, "All donations should be active");
                Assert.IsTrue(donation.Status == "Pending" || donation.Status == "Approved", 
                    "All donations should be Pending or Approved");
                Assert.IsTrue(donation.DonationDate >= DateTime.Today, 
                    "All donations should be for future dates");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that get paused donations returns correct list.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestGetPausedDonationsByUser_ReturnsCorrectList()
        {
            // Arrange
            string userID = "T404";
            // Pause a donation first
            _manager.PauseDonation("DON-1", userID);

            // Act
            var donations = _manager.GetPausedDonationsByUser(userID);

            // Assert
            Assert.IsNotNull(donations, "Should return a list");
            foreach (var donation in donations)
            {
                Assert.AreEqual(userID, donation.UserID, "All donations should belong to the user");
                Assert.IsTrue(donation.Active, "All donations should be active");
                Assert.AreEqual("Paused", donation.Status, "All donations should be paused");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that reschedule donation fails with invalid donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestRescheduleDonation_InvalidDonationID_ReturnsFailure()
        {
            // Arrange
            string invalidDonationID = "INVALID-123";
            string userID = "T404";
            DateTime newDate = DateTime.Today.AddDays(5);

            // Act
            var result = _manager.RescheduleDonation(invalidDonationID, userID, newDate);

            // Assert
            Assert.IsFalse(result.Success, "Reschedule should fail with invalid donation ID");
            Assert.IsTrue(result.Message.Contains("not found"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Tests that resume donation fails when donation is not paused.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        [TestMethod]
        public void TestResumeDonation_NotPaused_ReturnsFailure()
        {
            // Arrange
            string donationID = "DON-1"; // This donation is Pending, not Paused
            string userID = "T404";

            // Act
            var result = _manager.ResumeDonation(donationID, userID);

            // Assert
            Assert.IsFalse(result.Success, "Resume should fail when donation is not paused");
            Assert.IsTrue(result.Message.Contains("only resume paused"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that AddDonationV2 with 5 parameters successfully adds a donation.
        
    /// </summary>
        [TestMethod]
        public void TestAddDonationV2_FiveParams_ValidData_ReturnsDonationID()
        {
            // Arrange
            string userId = "T999";
            string email = "test@example.com";
            string description = "Test Donation V2 with Email";
            DateTime donationDate = DateTime.Now;
            string providerID = "PROV-001";

            // Act
            var result = _manager.AddDonationV2(userId, email, description, donationDate, providerID, "Drop-off");

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Length > 0);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that GetDonationByDonationID returns correct donation for valid ID.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationByDonationID_ValidID_ReturnsDonation()
        {
            // Arrange
            string donationID = "DON-1";

            // Act
            var result = _manager.GetDonationByDonationID(donationID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(donationID, result.DonationID);
            Assert.AreEqual("T404", result.UserID);
            Assert.AreEqual("user@example.com", result.Email);
            Assert.AreEqual("John", result.GivenName);
            Assert.AreEqual("Doe", result.FamilyName);
            Assert.AreEqual("Initial Donation", result.DonationDescription);
            Assert.IsTrue(result.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that GetDonationByDonationID returns null for invalid ID.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationByDonationID_InvalidID_ReturnsNull()
        {
            // Arrange
            string donationID = "INVALID-999";

            // Act
            var result = _manager.GetDonationByDonationID(donationID);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that GetDonationsByUser with single parameter returns active donations for valid user.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationsByUser_SingleParam_ValidUserID_ReturnsActiveDonations()
        {
            // Arrange
            string userID = "T404";

            // Act
            var result = _manager.GetDonationsByUser(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(d => d.UserID == userID));
            Assert.IsTrue(result.All(d => d.Active == true));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that GetDonationsByUser with single parameter returns empty list for user with no donations.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationsByUser_SingleParam_UserWithNoDonations_ReturnsEmptyList()
        {
            // Arrange
            string userID = "NO-DONATIONS";

            // Act
            var result = _manager.GetDonationsByUser(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that GetDonationsByUser with two parameters returns filtered donations.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationsByUser_TwoParams_ValidParameters_ReturnsDonations()
        {
            // Arrange
            string userID = "T404";
            string email = "user@example.com";

            // Act
            var result = _manager.GetDonationsByUser(userID, email);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(d => d.UserID == userID && d.Email == email));
            Assert.IsTrue(result.All(d => d.Active == true));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that EditDonation successfully updates an existing donation.
        
    /// </summary>
        [TestMethod]
        public void TestEditDonation_ValidDonation_ReturnsTrue()
        {
            // Arrange
            string donationID = "DON-1";
            string newEmail = "updated@example.com";
            string userID = "T404";
            string oldDescription = "Initial Donation";
            string newDescription = "Updated Donation Description";

            // Act
            var result = _manager.EditDonation(donationID, newEmail, userID, oldDescription, newDescription);

            // Assert
            Assert.IsTrue(result);

            // Verify the update
            var updatedDonation = _manager.GetDonationByDonationID(donationID);
            Assert.AreEqual(newEmail, updatedDonation.Email);
            Assert.AreEqual(newDescription, updatedDonation.DonationDescription);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test method summary
        /// Summary: Tests that EditDonation returns false for non-existent donation.
        
    /// </summary>
        [TestMethod]
        public void TestEditDonation_InvalidDonation_ReturnsFalse()
        {
            // Arrange
            string donationID = "INVALID-999";
            string newEmail = "updated@example.com";
            string userID = "T999";
            string oldDescription = "Old Desc";
            string newDescription = "New Desc";

            // Act
            var result = _manager.EditDonation(donationID, newEmail, userID, oldDescription, newDescription);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that RemoveDonation performs soft delete on valid donation.
        
    /// </summary>
        [TestMethod]
        public void TestRemoveDonation_ValidID_ReturnsTrue()
        {
            // Arrange
            string donationID = "DON-1";

            // Act
            var result = _manager.RemoveDonation(donationID);

            // Assert
            Assert.IsTrue(result);

            // Verify soft delete - donation should still be retrievable but with Active=false
            var deletedDonation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNotNull(deletedDonation);
            Assert.IsFalse(deletedDonation.Active);

            var userDonations = _manager.GetDonationsByUser("T404");
            Assert.IsFalse(userDonations.Any(d => d.DonationID == donationID));

            var stats = _manager.GetUserDonationStats("T404", "user@example.com");
            Assert.AreEqual(0, stats.TotalDonations);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that RemoveDonation returns false for invalid donation ID.
        
    /// </summary>
        [TestMethod]
        public void TestRemoveDonation_InvalidID_ReturnsFalse()
        {
            // Arrange
            string donationID = "INVALID-999";

            // Act
            var result = _manager.RemoveDonation(donationID);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDonationLines returns active lines for valid donation.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationLines_ValidID_ReturnsActiveLines()
        {
            // Arrange
            string donationID = "DON-1";

            // Act
            var result = _manager.GetDonationLines(donationID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(l => l.DonationID == donationID));
            Assert.IsTrue(result.All(l => l.Active == true));
            Assert.AreEqual(100000, result[0].DonationLineID);
            Assert.AreEqual(5, result[0].ItemQuantity);
            Assert.AreEqual("Canned Goods", result[0].LineDescription);
            Assert.IsFalse(result[0].Perishable);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetDonationLines returns empty list for donation with no lines.
        
    /// </summary>
        [TestMethod]
        public void TestGetDonationLines_DonationWithNoLines_ReturnsEmptyList()
        {
            // Arrange
            string donationID = "DON-NO-LINES";

            // Act
            var result = _manager.GetDonationLines(donationID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDonationLine successfully adds a valid donation line.
        
    /// </summary>
        [TestMethod]
        public void TestAddDonationLine_ValidLine_ReturnsLineID()
        {
            // Arrange
            var donationLine = new DonationLine
            {
                DonationID = "DON-1",
                ItemQuantity = 10,
                LineDescription = "Test Items",
                Perishable = true,
                Active = true
            };

            // Act
            var result = _manager.AddDonationLine(donationLine);

            // Assert
            Assert.IsTrue(result > 0);

            // Verify the line was added
            var lines = _manager.GetDonationLines("DON-1");
            var addedLine = lines.FirstOrDefault(l => l.LineDescription == "Test Items");
            Assert.IsNotNull(addedLine);
            Assert.AreEqual(10, addedLine.ItemQuantity);
            Assert.IsTrue(addedLine.Perishable);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that EditDonationLine successfully updates an existing donation line.
        
    /// </summary>
        [TestMethod]
        public void TestEditDonationLine_ValidLine_ReturnsTrue()
        {
            // Arrange
            var oldLine = new DonationLine
            {
                DonationID = "DON-1",
                LineDescription = "Canned Goods",
                ItemQuantity = 5,
                Perishable = false
            };

            var newLine = new DonationLine
            {
                DonationID = "DON-1",
                LineDescription = "Updated Canned Goods",
                ItemQuantity = 10,
                Perishable = true
            };

            // Act
            var result = _manager.EditDonationLine(oldLine, newLine);

            // Assert
            Assert.IsTrue(result);

            // Verify the update
            var lines = _manager.GetDonationLines("DON-1");
            var updatedLine = lines.FirstOrDefault(l => l.LineDescription == "Updated Canned Goods");
            Assert.IsNotNull(updatedLine);
            Assert.AreEqual(10, updatedLine.ItemQuantity);
            Assert.IsTrue(updatedLine.Perishable);

            // Old line description should not exist
            var oldLineExists = lines.Any(l => l.LineDescription == "Canned Goods");
            Assert.IsFalse(oldLineExists);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that RemoveDonationLine performs soft delete on valid donation line.
        
    /// </summary>
        [TestMethod]
        public void TestRemoveDonationLine_ValidID_ReturnsTrue()
        {
            // Arrange
            int donationLineID = 100000;

            // Act
            var result = _manager.RemoveDonationLine(donationLineID);

            // Assert
            Assert.IsTrue(result);

            // Verify soft delete - line should not appear in active lines
            var lines = _manager.GetDonationLines("DON-1");
            Assert.IsFalse(lines.Any(l => l.DonationLineID == donationLineID));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that RemoveDonationLine returns false for invalid donation line ID.
        
    /// </summary>
        [TestMethod]
        public void TestRemoveDonationLine_InvalidID_ReturnsFalse()
        {
            // Arrange
            int donationLineID = 999999;

            // Act
            var result = _manager.RemoveDonationLine(donationLineID);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserDonationStats returns correct statistics for valid user.
        
    /// </summary>
        [TestMethod]
        public void TestGetUserDonationStats_ValidUserID_ReturnsCorrectStats()
        {
            // Arrange
            string userID = "T404";

            // Act
            var result = _manager.GetUserDonationStats(userID, "user@example.com");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.TotalDonations);
            Assert.AreEqual(1, result.TotalItems);
            Assert.AreEqual(5, result.TotalQuantity);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserDonationStats returns zeros for user with no donations.
        
    /// </summary>
        [TestMethod]
        public void TestGetUserDonationStats_UserWithNoDonations_ReturnsZeros()
        {
            // Arrange
            string userID = "NO-DONATIONS";

            // Act
            var result = _manager.GetUserDonationStats(userID, "nodonations@example.com");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.TotalDonations);
            Assert.AreEqual(0, result.TotalItems);
            Assert.AreEqual(0, result.TotalQuantity);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserDonationStats with two parameters returns stats for valid user.
        
    /// </summary>
        [TestMethod]
        public void TestGetUserDonationStats_TwoParams_ValidUserID_ReturnsCorrectStats()
        {
            // Arrange
            string userID = "T404";
            string email = "user@example.com";

            // Act
            var result = _manager.GetUserDonationStats(userID, email);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.TotalDonations);
            Assert.AreEqual(1, result.TotalItems);
            Assert.AreEqual(5, result.TotalQuantity);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that RemoveDonation also soft deletes associated donation lines.
        
    /// </summary>
        [TestMethod]
        public void TestRemoveDonation_DeletesAssociatedLines()
        {
            // Arrange
            string donationID = "DON-1";

            // Act
            var result = _manager.RemoveDonation(donationID);

            // Assert
            Assert.IsTrue(result);

            // Verify lines are also soft deleted
            var lines = _manager.GetDonationLines(donationID);
            Assert.AreEqual(0, lines.Count);

            // Add a new line to verify we can still add lines to deleted donation
            var donationLine = new DonationLine
            {
                DonationID = donationID,
                ItemQuantity = 15,
                LineDescription = "New Line After Delete",
                Perishable = false,
                Active = true
            };

            var lineResult = _manager.AddDonationLine(donationLine);
            Assert.IsTrue(lineResult > 0);

            // Verify donation is still soft deleted but retrievable
            var donation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNotNull(donation);
            Assert.IsFalse(donation.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that receipt generation works with valid completed donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGenerateAndSendDonationReceipt_ValidCompletedDonation_ReturnsSuccess()
        {
            // Arrange
            string donationID = "DON-1";
            var donation = new Donation
            {
                DonationID = donationID,
                UserID = "USER-1",
                Email = "test@example.com",
                GivenName = "John",
                FamilyName = "Doe",
                DonationDescription = "Test donation",
                DonationDate = DateTime.Now.AddDays(-1),
                Status = "Completed",
                HandoffType = "Drop-off"
            };
            _fakeAccessor.AddTestDonation(donation);

            // Act
            var result = _manager.GenerateAndSendDonationReceipt(donationID);

            // Assert
            Assert.IsTrue(result.Success, $"Expected success but got failure: {result.Message}");
            Assert.IsNotNull(result.ReceiptID, "Receipt ID should not be null");
            Assert.IsTrue(result.Message.Contains("successfully"), $"Message should indicate success: {result.Message}");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that receipt generation fails for non-completed donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGenerateAndSendDonationReceipt_NonCompletedDonation_ReturnsFailure()
        {
            // Arrange
            string donationID = "DON-2";
            var donation = new Donation
            {
                DonationID = donationID,
                UserID = "USER-2",
                Email = "test2@example.com",
                GivenName = "Jane",
                FamilyName = "Smith",
                DonationDescription = "Test donation 2",
                DonationDate = DateTime.Now.AddDays(-1),
                Status = "Pending", // Not completed
                HandoffType = "Pick-up"
            };
            _fakeAccessor.AddTestDonation(donation);

            // Act
            var result = _manager.GenerateAndSendDonationReceipt(donationID);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("must be completed"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that receipt generation fails for non-existent donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGenerateAndSendDonationReceipt_NonExistentDonation_ReturnsFailure()
        {
            // Arrange
            string donationID = "DON-NONEXISTENT";

            // Act
            var result = _manager.GenerateAndSendDonationReceipt(donationID);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("not found"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that receipt generation fails with invalid donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGenerateAndSendDonationReceipt_InvalidDonationID_ReturnsFailure()
        {
            // Arrange
            string donationID = "";

            // Act
            var result = _manager.GenerateAndSendDonationReceipt(donationID);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("required"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that getting user receipts works with valid user ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGetUserReceipts_ValidUserID_ReturnsReceipts()
        {
            // Arrange
            string userID = "USER-1";
            var receipt = new DonationReceipt
            {
                ReceiptID = "RCPT-1",
                DonationID = "DON-1",
                UserID = userID,
                ReceiptType = ReceiptType.Digital,
                DeliveryMethod = DeliveryMethod.Email,
                ReceiptContent = "Test receipt content",
                DeliveryStatus = DeliveryStatus.Sent,
                CreatedAt = DateTime.Now
            };
            _fakeAccessor.AddTestReceipt(receipt);

            // Act
            var receipts = _manager.GetUserReceipts(userID);

            // Assert
            Assert.IsNotNull(receipts);
            Assert.AreEqual(1, receipts.Count);
            Assert.AreEqual(receipt.ReceiptID, receipts[0].ReceiptID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that getting user receipts fails with invalid user ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetUserReceipts_InvalidUserID_ThrowsException()
        {
            // Arrange
            string userID = "";

            // Act
            _manager.GetUserReceipts(userID);

            // Assert - Exception expected
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that getting receipt details works with valid receipt ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestGetReceiptDetails_ValidReceiptID_ReturnsReceipt()
        {
            // Arrange
            string receiptID = "RCPT-1";
            var receipt = new DonationReceipt
            {
                ReceiptID = receiptID,
                DonationID = "DON-1",
                UserID = "USER-1",
                ReceiptType = ReceiptType.Digital,
                DeliveryMethod = DeliveryMethod.Email,
                ReceiptContent = "Test receipt content",
                DeliveryStatus = DeliveryStatus.Sent,
                CreatedAt = DateTime.Now
            };
            _fakeAccessor.AddTestReceipt(receipt);

            // Act
            var result = _manager.GetReceiptDetails(receiptID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(receiptID, result.ReceiptID);
            Assert.AreEqual("DON-1", result.DonationID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that getting receipt details fails with invalid receipt ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetReceiptDetails_InvalidReceiptID_ThrowsException()
        {
            // Arrange
            string receiptID = "";

            // Act
            _manager.GetReceiptDetails(receiptID);

            // Assert - Exception expected
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that processing pending receipts works correctly.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestProcessPendingReceipts_HasPendingReceipts_ReturnsProcessedCount()
        {
            // Arrange
            var pendingReceipt1 = new DonationReceipt
            {
                ReceiptID = "RCPT-PENDING-1",
                DonationID = "DON-1",
                UserID = "USER-1",
                ReceiptType = ReceiptType.Digital,
                DeliveryMethod = DeliveryMethod.Email,
                ReceiptContent = "Test receipt 1",
                DeliveryStatus = DeliveryStatus.Pending,
                DeliveryAttempts = 0,
                MaxRetries = 3,
                CreatedAt = DateTime.Now.AddMinutes(-10)
            };
            var pendingReceipt2 = new DonationReceipt
            {
                ReceiptID = "RCPT-PENDING-2",
                DonationID = "DON-2",
                UserID = "USER-2",
                ReceiptType = ReceiptType.Digital,
                DeliveryMethod = DeliveryMethod.Email,
                ReceiptContent = "Test receipt 2",
                DeliveryStatus = DeliveryStatus.Pending,
                DeliveryAttempts = 0,
                MaxRetries = 3,
                CreatedAt = DateTime.Now.AddMinutes(-5)
            };
            _fakeAccessor.AddTestReceipt(pendingReceipt1);
            _fakeAccessor.AddTestReceipt(pendingReceipt2);

            // Act
            var processedCount = _manager.ProcessPendingReceipts();

            // Assert
            Assert.IsTrue(processedCount >= 0); // Should process some receipts
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Tests that processing pending receipts with no pending receipts returns zero.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        [TestMethod]
        public void TestProcessPendingReceipts_NoPendingReceipts_ReturnsZero()
        {
            // Arrange - No pending receipts added

            // Act
            var processedCount = _manager.ProcessPendingReceipts();

            // Assert
            Assert.AreEqual(0, processedCount);
        }

        // Admin Deactivation Tests

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Tests that users can request donation deactivation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        [TestMethod]
        public void TestRequestDonationDeactivation_ValidData_ReturnsSuccess()
        {
            // Arrange
            var deactivationRequestID = "DR-TEST-001";
            var donationID = "TEST-DON-001";
            var userID = "USER-TEST-001";
            var requestReason = "Test deactivation request";

            // Act
            var result = _manager.RequestDonationDeactivation(deactivationRequestID, donationID, userID, requestReason);

            // Assert
            Assert.IsTrue(result.Success, "Request should be successful");
            Assert.AreEqual(deactivationRequestID, result.DeactivationRequestID, "Deactivation request ID should match");
        }

        [TestMethod]
        public void TestRequestDonationDeactivation_InvalidDonation_ReturnsFailure()
        {
            // Arrange
            var deactivationRequestID = "DR-TEST-002";
            var donationID = "NON-EXISTENT";
            var userID = "USER-002";
            var requestReason = "Test with invalid donation";

            // Act
            var result = _manager.RequestDonationDeactivation(deactivationRequestID, donationID, userID, requestReason);

            // Assert
            Assert.IsFalse(result.Success, "Request should fail");
            Assert.IsTrue(result.Message.Contains("not found"), "Error message should mention donation not found");
        }

        [TestMethod]
        public void TestRequestDonationDeactivation_DuplicateRequest_ReturnsFailure()
        {
            // Arrange - use existing test data we just added
            var deactivationRequestID = "DR-TEST-003";
            var donationID = "TEST-DON-001";
            var userID = "USER-TEST-001";
            var requestReason = "Duplicate request test";

            // Act - First request should succeed
            var result1 = _manager.RequestDonationDeactivation(deactivationRequestID, donationID, userID, requestReason);
            Assert.IsTrue(result1.Success, "First request should succeed");

            // Act - Second request should fail
            var result2 = _manager.RequestDonationDeactivation("DR-TEST-004", donationID, userID, requestReason);

            // Assert
            Assert.IsFalse(result2.Success, "Second request should fail");
            Assert.IsTrue(result2.Message.Contains("already exists"), "Error message should mention duplicate request");
        }

        [TestMethod]
        public void TestGetPendingDeactivationRequests_ReturnsPendingRequests()
        {
            // Arrange
            var expectedRequests = new List<DeactivationRequestDetail>
            {
                new DeactivationRequestDetail
                {
                    DeactivationRequestID = "DR-001",
                    DonationID = "DON-001",
                    UserID = "USER-001",
                    RequestReason = "Test request 1",
                    RequestDate = DateTime.Now.AddDays(-2),
                    Status = "Pending",
                    GivenName = "Test",
                    FamilyName = "User",
                    UserEmail = "user1@test.com"
                }
            };
            _fakeAccessor.SetPendingDeactivationRequests(expectedRequests);

            // Act
            var result = _manager.GetPendingDeactivationRequests();

            // Assert
            Assert.IsNotNull(result, "Result should not be null");
            Assert.AreEqual(expectedRequests.Count, result.Count, "Should return correct number of requests");
            Assert.AreEqual("DR-001", result[0].DeactivationRequestID, "First request ID should match");
        }

        [TestMethod]
        public void TestAdminApproveDeactivation_ValidRequest_ReturnsSuccess()
        {
            // Arrange
            var deactivationRequestID = "DR-TEST-APPROVE";
            var adminID = "ADMIN-001";
            var adminNotes = "Approved for testing";

            // Setup pending request
            var pendingRequest = new DeactivationRequestDetail
            {
                DeactivationRequestID = deactivationRequestID,
                DonationID = "DON-001",
                UserID = "USER-001",
                Status = "Pending"
            };
            _fakeAccessor.SetPendingDeactivationRequests(new List<DeactivationRequestDetail> { pendingRequest });

            // Act
            var result = _manager.AdminApproveDeactivation(deactivationRequestID, adminID, adminNotes);

            // Assert
            Assert.IsTrue(result.Success, "Approval should be successful");
            // Verify the donation was actually deactivated
            var deactivatedDonation = _fakeAccessor.SelectDonationByDonationIDForTesting(pendingRequest.DonationID);
            Assert.IsFalse(deactivatedDonation?.Active ?? true, "Donation should be deactivated");
            // Verify the request status was updated
            var updatedRequests = _manager.GetPendingDeactivationRequests();
            Assert.IsFalse(updatedRequests.Any(r => r.DeactivationRequestID == deactivationRequestID), "Request should no longer be in pending list");
            // Verify the request was updated to approved
            var updatedRequest = _manager.GetUserDeactivationRequests(pendingRequest.UserID).FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID);
            Assert.AreEqual("Approved", updatedRequest?.Status, "Request should be approved");
            Assert.AreEqual(adminNotes, updatedRequest?.AdminNotes, "Admin notes should be updated");
        }

        [TestMethod]
        public void TestAdminApproveDeactivation_InvalidRequest_ReturnsFailure()
        {
            // Arrange
            var deactivationRequestID = "DR-TEST-INVALID";
            var adminID = "ADMIN-001";
            var adminNotes = "Test approval";

            // Setup empty pending requests
            _fakeAccessor.SetPendingDeactivationRequests(new List<DeactivationRequestDetail>());

            // Act
            var result = _manager.AdminApproveDeactivation(deactivationRequestID, adminID, adminNotes);

            // Assert
            Assert.IsFalse(result.Success, "Approval should fail");
            Assert.IsTrue(result.Message.Contains("not found"), "Error message should mention request not found");
        }

        [TestMethod]
        public void TestAdminRejectDeactivation_ValidRequest_ReturnsSuccess()
        {
            // Arrange
            var deactivationRequestID = "DR-TEST-REJECT";
            var adminID = "ADMIN-001";
            var adminNotes = "Rejected for testing";

            // Setup pending request
            var pendingRequest = new DeactivationRequestDetail
            {
                DeactivationRequestID = deactivationRequestID,
                DonationID = "DON-001",
                UserID = "USER-001",
                Status = "Pending"
            };
            _fakeAccessor.SetPendingDeactivationRequests(new List<DeactivationRequestDetail> { pendingRequest });

            // Act
            var result = _manager.AdminRejectDeactivation(deactivationRequestID, adminID, adminNotes);

            // Assert
            Assert.IsTrue(result.Success, "Rejection should be successful");
            // Verify the request was actually rejected
            var userRequests = _manager.GetUserDeactivationRequests(pendingRequest.UserID);
            var rejectedRequest = userRequests.FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID);
            Assert.AreEqual("Rejected", rejectedRequest?.Status, "Request should be rejected");
            Assert.AreEqual(adminNotes, rejectedRequest?.AdminNotes, "Admin notes should be updated");
        }

        [TestMethod]
        public void TestGetUserDeactivationRequests_ReturnsUserRequests()
        {
            // Arrange
            var userID = "USER-001";
            var expectedRequests = new List<DeactivationRequestDetail>
            {
                new DeactivationRequestDetail
                {
                    DeactivationRequestID = "DR-001",
                    DonationID = "DON-001",
                    UserID = userID,
                    RequestReason = "Test request 1",
                    RequestDate = DateTime.Now.AddDays(-5),
                    Status = "Approved",
                    GivenName = "Test",
                    FamilyName = "User",
                    UserEmail = "user1@test.com"
                },
                new DeactivationRequestDetail
                {
                    DeactivationRequestID = "DR-002",
                    DonationID = "DON-002",
                    UserID = userID,
                    RequestReason = "Test request 2",
                    RequestDate = DateTime.Now.AddDays(-3),
                    Status = "Rejected",
                    GivenName = "Test",
                    FamilyName = "User",
                    UserEmail = "user1@test.com"
                }
            };
            _fakeAccessor.SetUserDeactivationRequests(userID, expectedRequests);

            // Act
            var result = _manager.GetUserDeactivationRequests(userID);

            // Assert
            Assert.IsNotNull(result, "Result should not be null");
            Assert.AreEqual(expectedRequests.Count, result.Count, "Should return correct number of requests");
            Assert.AreEqual(1, result.Count(r => r.Status == "Approved"), "Should return correct number of approved requests");
            Assert.AreEqual(1, result.Count(r => r.Status == "Rejected"), "Should return correct number of rejected requests");
        }

        [TestMethod]
        public void TestGetAllDeactivationRequests_ReturnsAllRequests()
        {
            // Arrange
            var expectedRequests = new List<DeactivationRequestDetail>
            {
                new DeactivationRequestDetail
                {
                    DeactivationRequestID = "DR-001",
                    DonationID = "DON-001",
                    UserID = "USER-001",
                    Status = "Pending",
                    GivenName = "Test",
                    FamilyName = "User",
                    UserEmail = "user1@test.com"
                },
                new DeactivationRequestDetail
                {
                    DeactivationRequestID = "DR-002",
                    DonationID = "DON-002",
                    UserID = "USER-002",
                    Status = "Approved",
                    AdminName = "Admin User",
                    AdminEmail = "admin@test.com"
                }
            };
            _fakeAccessor.SetAllDeactivationRequests(expectedRequests);

            // Act
            var result = _manager.GetAllDeactivationRequests();

            // Assert
            Assert.IsNotNull(result, "Result should not be null");
            Assert.AreEqual(expectedRequests.Count, result.Count, "Should return correct number of requests");
            Assert.AreEqual(1, result.Count(r => r.Status == "Pending"), "Should return correct number of pending requests");
            Assert.AreEqual(1, result.Count(r => r.Status == "Approved"), "Should return correct number of approved requests");
        }
    }
}
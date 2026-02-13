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
    /// Summary: This class contains unit tests for the DonationManager class
    ///          using the DonationAccessorFake implementation.
    /// </summary>
    [TestClass]
    public sealed class DonationManagerTests
    {
        private DonationManager _manager;
        private DonationAccessorFake _fakeAccessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Initializes test dependencies before each test.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _fakeAccessor = new DonationAccessorFake();
            _manager = new DonationManager(_fakeAccessor);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDonation successfully adds a valid donation.
        /// </summary>
        [TestMethod]
        public void TestAddDonation_ValidDonation_ReturnsDonationID()
        {
            // Arrange
            var donation = new Donation
            {
                DonationID = "DON-999",
                UserID = "T999",
                Email = "test@example.com",
                GivenName = "Test",
                FamilyName = "User",
                DonationDescription = "Test Donation Description",
                DonationDate = DateTime.Now,
                Active = true
            };

            // Act
            var result = _manager.AddDonation(donation);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("DON-999", result);

            // Verify the donation was actually added
            var retrievedDonation = _manager.GetDonationByDonationID("DON-999");
            Assert.IsNotNull(retrievedDonation);
            Assert.AreEqual("Test Donation Description", retrievedDonation.DonationDescription);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDonation throws ApplicationException when donation is null.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddDonation_NullDonation_ThrowsApplicationException()
        {
            // Arrange
            Donation donation = null;

            // Act
            _manager.AddDonation(donation);

            // Assert - ExpectedException handles the assertion
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that AddDonationV2 with 4 parameters successfully adds a donation.
        /// </summary>
        [TestMethod]
        public void TestAddDonationV2_FourParams_ValidData_ReturnsDonationID()
        {
            // Arrange
            string userId = "T999";
            string description = "Test Donation V2";
            DateTime donationDate = DateTime.Now;
            string providerID = "PROV-001";

            // Act
            var result = _manager.AddDonationV2(userId, description, donationDate, providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Length > 0);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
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
            var result = _manager.AddDonationV2(userId, email, description, donationDate, providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Length > 0);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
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

            // Verify soft delete - donation should not be returned in active queries
            var deletedDonation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNull(deletedDonation);

            var userDonations = _manager.GetDonationsByUser("T404");
            Assert.IsFalse(userDonations.Any(d => d.DonationID == donationID));

            var stats = _manager.GetUserDonationStats("T404");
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
            var result = _manager.GetUserDonationStats(userID);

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
            var result = _manager.GetUserDonationStats(userID);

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

            // Verify donation is still soft deleted
            var donation = _manager.GetDonationByDonationID(donationID);
            Assert.IsNull(donation);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that multiple soft deletes work correctly.
        /// </summary>
        [TestMethod]
        public void TestMultipleSoftDeletes_DonationsAndLines()
        {
            // Arrange
            string donationID1 = "DON-1";
            string donationID2 = "DON-2";

            // Add a second donation
            var donation2 = new Donation
            {
                DonationID = donationID2,
                UserID = "T404",
                Email = "user@example.com",
                GivenName = "John",
                FamilyName = "Doe",
                DonationDescription = "Second Donation",
                DonationDate = DateTime.Now,
                Active = true
            };
            _manager.AddDonation(donation2);

            // Add a line to second donation
            var donationLine2 = new DonationLine
            {
                DonationID = donationID2,
                ItemQuantity = 20,
                LineDescription = "Second Donation Items",
                Perishable = true,
                Active = true
            };
            _manager.AddDonationLine(donationLine2);

            // Act - Delete first donation
            var result1 = _manager.RemoveDonation(donationID1);

            // Assert
            Assert.IsTrue(result1);

            // Verify first donation and its lines are deleted
            var donation1Check = _manager.GetDonationByDonationID(donationID1);
            Assert.IsNull(donation1Check);

            var lines1Check = _manager.GetDonationLines(donationID1);
            Assert.AreEqual(0, lines1Check.Count);

            // Verify second donation and its lines are still active
            var donation2Check = _manager.GetDonationByDonationID(donationID2);
            Assert.IsNotNull(donation2Check);
            Assert.IsTrue(donation2Check.Active);

            var lines2Check = _manager.GetDonationLines(donationID2);
            Assert.AreEqual(1, lines2Check.Count);
            Assert.IsTrue(lines2Check[0].Active);
            Assert.AreEqual(20, lines2Check[0].ItemQuantity);

            // Verify user stats reflect only active donations
            var stats = _manager.GetUserDonationStats("T404");
            Assert.AreEqual(1, stats.TotalDonations);
            Assert.AreEqual(1, stats.TotalItems);
            Assert.AreEqual(20, stats.TotalQuantity);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: Unit tests for DonationRequestManager using
    ///          DonationRequestAccessorFake to verify all business logic
    ///          without hitting the database.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/26/2026
    /// What Was Changed: Added tests related to updating donation requests
    /// </summary>
    [TestClass]
    public class DonationRequestManagerTests
    {
        private DonationRequestManager _donationRequestManager;

        private readonly string _testUserID = "11111111-1111-1111-1111-111111111111";
        private readonly string _validStreet = "123 Main St";
        private readonly string _validCity = "Anytown";
        private readonly string _validState = "IA";
        private readonly string _validZip = "12345";

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Initializes a fresh DonationRequestManager with a
        ///          DonationRequestAccessorFake before each test runs.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _donationRequestManager = new DonationRequestManager(new DonationRequestAccessorFake());
        }

        // =============================================
        // InsertDonationRequest Tests
        // =============================================

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequest returns a valid
        ///          DonationRequestID greater than zero on valid inputs.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Added address parameters to InsertDonationRequest tests,
        ///                   added tests for SelectAllDonationRequests.
        /// </summary>
        [TestMethod]
        public void InsertDonationRequest_ValidInputs_ReturnsNewDonationRequestID()
        {
            int result = _donationRequestManager.InsertDonationRequest(
                _testUserID, _validStreet, _validCity, _validState, _validZip, "Pending", 1);
            Assert.IsTrue(result > 0);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequest throws ApplicationException
        ///          when userID is empty.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequest_EmptyUserID_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequest(
                "",
                _validStreet,
                _validCity,
                _validState,
                _validZip,
                "Pending",
                1);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequest throws ApplicationException
        ///          when statusID is empty.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequest_EmptyStatusID_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequest(
                _testUserID,
                _validStreet,
                _validCity,
                _validState,
                _validZip,
                "",
                1);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequest throws ApplicationException
        ///          when pickupDeliveryDetailsID is zero or negative.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequest_InvalidPickupDeliveryDetailsID_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequest(
                _testUserID,
                _validStreet,
                _validCity,
                _validState,
                _validZip,
                "Pending",
                0);
        }


        // =============================================
        // InsertDonationRequestLine Tests
        // =============================================

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequestLine returns 1 on success.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void InsertDonationRequestLine_ValidInputs_ReturnsOne()
        {
            int result = _donationRequestManager.InsertDonationRequestLine(
                10000, "Canned Soup", 4, false, "Pending");

            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequestLine throws ApplicationException
        ///          when itemID is empty.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequestLine_EmptyItemID_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequestLine(10000, "", 2, false, "Pending");
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequestLine throws ApplicationException
        ///          when quantity is less than 1.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequestLine_ZeroQuantity_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequestLine(
                10000, "Canned Soup", 0, false, "Pending");
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that InsertDonationRequestLine throws ApplicationException
        ///          when statusID is empty.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void InsertDonationRequestLine_EmptyStatusID_ThrowsApplicationException()
        {
            _donationRequestManager.InsertDonationRequestLine(10000, "Canned Soup", 2, false, "");
        }

        // =============================================
        // GetDonationRequestsByUser Tests
        // =============================================

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestsByUser returns a non-empty
        ///          list for a user who has requests in the fake.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetDonationRequestsByUser_ValidUser_ReturnsDonationRequests()
        {
            List<DonationRequest> results =
                _donationRequestManager.GetDonationRequestsByUser(_testUserID);

            Assert.IsTrue(results.Count == 1);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestsByUser returns an empty list
        ///          for a user who has no requests in the fake.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetDonationRequestsByUser_UnknownUser_ReturnsEmptyList()
        {
            List<DonationRequest> results =
                _donationRequestManager.GetDonationRequestsByUser(
                    "66666666-6666-6666-6666-666666666666");

            Assert.AreEqual(0, results.Count);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestsByUser throws ApplicationException
        ///          when userID is empty.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetDonationRequestsByUser_EmptyUserID_ThrowsApplicationException()
        {
            _donationRequestManager.GetDonationRequestsByUser("");
        }

        // =============================================
        // GetDonationRequestLinesByRequestID Tests
        // =============================================

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestLinesByRequestID returns the
        ///          correct number of lines for a request that has lines in the fake.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetDonationRequestLinesByRequestID_ValidID_ReturnsLines()
        {
            List<DonationRequestLine> results =
                _donationRequestManager.GetDonationRequestLinesByRequestID(10000);

            Assert.AreEqual(2, results.Count);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestLinesByRequestID returns an
        ///          empty list for a request that has no lines in the fake.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetDonationRequestLinesByRequestID_UnknownID_ReturnsEmptyList()
        {
            List<DonationRequestLine> results =
                _donationRequestManager.GetDonationRequestLinesByRequestID(99999);

            Assert.AreEqual(0, results.Count);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Tests that GetDonationRequestLinesByRequestID throws
        ///          ApplicationException when donationRequestID is zero or negative.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetDonationRequestLinesByRequestID_InvalidID_ThrowsApplicationException()
        {
            _donationRequestManager.GetDonationRequestLinesByRequestID(0);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Tests that SelectAllDonationRequests returns a non-null list
        /// containing all donation requests from the fake.
        /// Last Updated Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void SelectAllDonationRequests_ReturnsAllRequests()
        {
            List<DonationRequest> results = _donationRequestManager.GetAllDonationRequests();

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count > 0);
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Tests that SelectAllDonationRequests does not throw an exception
        /// when called (basic execution test).
        /// Last Updated Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void SelectAllDonationRequests_ExecutesWithoutException()
        {
            try
            {
                var results = _donationRequestManager.GetAllDonationRequests();
            }
            catch (Exception)
            {
                Assert.Fail("SelectAllDonationRequests threw an unexpected exception.");
            }
        }
		
		        [TestMethod]
        public void TestGetUserDonationRequestsRetrievesAllOfUsersDonationRequests()
        {
            // Arrange
            int expectedRequests = 2;
            int actualRequests = 0;
            // Act
            actualRequests = _donationRequestManager.GetUserDonationRequests("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb").Count;
            // Assert
            Assert.AreEqual(expectedRequests, actualRequests);
        }

        [TestMethod]
        public void TestGetUserDonationRequestsReturnsNothingWithInvalidUserID()
        {
            // Arrange
            int expectedRequests = 0;
            int actualRequests = 5;
            // Act
            actualRequests = _donationRequestManager.GetUserDonationRequests("BadUserID").Count;
            // Assert
            Assert.AreEqual(expectedRequests, actualRequests);
        }

        [TestMethod]
        public void TestGetDonationRequestByIDReturnsCorrectDonationRequest()
        {
            // Arrange
            DonationRequest expectedRequest = new DonationRequest
            {
                DonationRequestID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                StatusID = "Pending",
                RequestDate = new DateTime(2026, 03, 01),
                IsActive = true,
                PickupDeliveryDetailsID = 10000,
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                        new DonationRequestLine { ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
                    }
            };
            DonationRequest actualRequest = null;
            // Act
            actualRequest = _donationRequestManager.GetDonationRequestByID(10000);
            // Assert
            Assert.AreEqual(expectedRequest.DonationRequestID, actualRequest.DonationRequestID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestGetDonationRequestByIDThrowsExceptionWithInvalidDonationRequestID()
        {
            // Arrange
            // Act
            DonationRequest badRequest = _donationRequestManager.GetDonationRequestByID(0);
            // Assert
        }

        [TestMethod]
        public void TestCancelDonationRequestByIDDeactivatesDonationRequest()
        {
            // Arrange
            bool expected = true;
            bool actual;
            // Act
            actual = _donationRequestManager.CancelDonationRequestByID(10000);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestCancelDonationRequestByIDReturnsFalseWithInvalidDonationRequestID()
        {
            // Arrange
            bool expected = false;
            bool actual;
            // Act
            actual = _donationRequestManager.CancelDonationRequestByID(0);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UpdateDonationRequestDoesNothingIfNoMatchingDonationRequestIsFound()
        {
            // Arrange
            DonationRequest oldDonationRequest = new DonationRequest
            {
                DonationRequestID = 90909, // No donation request with this id
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                StatusID = "Pending",
                RequestDate = new DateTime(2026, 03, 01),
                IsActive = true,
                PickupDeliveryDetailsID = 10000,
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { DonationRequestID = 10000, ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                        new DonationRequestLine { DonationRequestID = 10001, ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
                    }
            };
            DonationRequest updatedDonationRequest = new DonationRequest
            {
                DonationRequestID = 90909,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "New Street Address",
                City = "Big City",
                State = "IA",
                ZipCode = "99999",
                StatusID = "Pending",
                RequestDate = new DateTime(2026, 12, 11),
                IsActive = true,
                PickupDeliveryDetailsID = 10000,
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { DonationRequestID = 10000, ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                        new DonationRequestLine { DonationRequestID = 10001, ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
                    }
            };
            bool expected = false;
            bool actual = true;
            // Act
            actual = _donationRequestManager.UpdateDonationRequest(updatedDonationRequest, oldDonationRequest);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UpdateDonationRequestWorksWithValidData()
        {
            // Arrange
            DonationRequest oldDonationRequest = new DonationRequest
            {
                DonationRequestID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                StatusID = "Pending",
                RequestDate = new DateTime(2026, 03, 01),
                IsActive = true,
                PickupDeliveryDetailsID = 10000,
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { DonationRequestID = 10000, ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                        new DonationRequestLine { DonationRequestID = 10001, ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
                    }
            };
            DonationRequest updatedDonationRequest = new DonationRequest
            {
                DonationRequestID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "New Street Address",
                City = "Big City",
                State = "IA",
                ZipCode = "99999",
                StatusID = "Pending",
                RequestDate = new DateTime(2026, 12, 11),
                IsActive = true,
                PickupDeliveryDetailsID = 10000,
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { DonationRequestID = 10000, ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                        new DonationRequestLine { DonationRequestID = 10001, ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
                    }
            };
            bool expected = true;
            bool actual = false;
            // Act
            actual = _donationRequestManager.UpdateDonationRequest(updatedDonationRequest, oldDonationRequest);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DeleteDonationRequestLineDeletesAllLines()
        {
            // Arrange
            List<DonationRequestLine> requestLines = new List<DonationRequestLine>
            {
                new DonationRequestLine { DonationRequestID = 10000, ItemID = "Dell Laptop", Quantity = 1, Perishable = false, StatusID = "Pending" },
                new DonationRequestLine { DonationRequestID = 10001, ItemID = "Plastic Cup", Quantity = 8, Perishable = false, StatusID = "Pending" }
            };
            bool expected = true;
            bool actual = false;
            // Act
            actual = _donationRequestManager.DeleteDonationRequestLines(requestLines);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void UpdatePickupDeliveryDetailDoesNothingIfNoPickupDeliveryDetailExistsWithMatchingID()
        {
            // Arrange
            PickupDeliveryDetail oldDetail = new PickupDeliveryDetail
            {
                PickupDeliveryDetailID = 90909,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                Status = "Pending",
                SpecialInstruction = "Instructions 1"
            };

            PickupDeliveryDetail updatedDetail = new PickupDeliveryDetail
            {
                PickupDeliveryDetailID = 90909,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                Status = "Pending",
                SpecialInstruction = "Instructions 1"
            };
            bool expected = false;
            bool actual = true;
            // Act
            actual = _donationRequestManager.UpdatePickupDeliveryDetail(updatedDetail, oldDetail);
            // Assert
            Assert.AreEqual(expected, actual);

        }

        [TestMethod]
        public void UpdatePickupDeliveryDetailSuccessfullyUpdatesWithValidData()
        {
            // Arrange
            PickupDeliveryDetail oldDetail = new PickupDeliveryDetail
            {
                PickupDeliveryDetailID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                Status = "Pending",
                SpecialInstruction = "Instructions 1"
            };

            PickupDeliveryDetail updatedDetail = new PickupDeliveryDetail
            {
                PickupDeliveryDetailID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "New Address",
                City = "Big City",
                State = "IA",
                ZipCode = "190291",
                Status = "Pending",
                SpecialInstruction = "Instructions 15"
            };
            bool expected = true;
            bool actual = false;
            // Act
            actual = _donationRequestManager.UpdatePickupDeliveryDetail(updatedDetail, oldDetail);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void GetPickupDeliveryDetailByIDReturnsCorrectPickupDeliveryDetail()
        {
            // Arrange
            int pickupDeliveryDetailID = 10000;
            PickupDeliveryDetail retrievedDetail = null;
            bool expected = true;
            bool actual = false;
            // Act
            retrievedDetail = _donationRequestManager.GetPickupDeliveryDetailByID(pickupDeliveryDetailID);
            actual = retrievedDetail.PickupDeliveryDetailID == pickupDeliveryDetailID;
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void GetPickupDeliveryDetailByIDReturnsNullIfIDIsInvalid()
        {
            // Arrange
            int invalidID = 12091309;
            PickupDeliveryDetail expectedDetail = null;
            PickupDeliveryDetail actualDetail;
            // Act
            actualDetail = _donationRequestManager.GetPickupDeliveryDetailByID(invalidID);
            // Assert
            Assert.AreEqual(expectedDetail, actualDetail);
        }
    }
}

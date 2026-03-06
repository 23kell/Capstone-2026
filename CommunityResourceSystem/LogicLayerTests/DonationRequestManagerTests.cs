using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: Test class for donation requests
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestClass]
    public sealed class DonationRequestManagerTests
    {
        IDonationRequestManager _manager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _manager = new DonationRequestManager(new DonationRequestAccessorFakes());
        }

        [TestMethod]
        public void TestGetUserDonationRequestsRetrievesAllOfUsersDonationRequests()
        {
            // Arrange
            int expectedRequests = 2;
            int actualRequests = 0;
            // Act
            actualRequests = _manager.GetUserDonationRequests("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb").Count;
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
            actualRequests = _manager.GetUserDonationRequests("BadUserID").Count;
            // Assert
            Assert.AreEqual(expectedRequests, actualRequests);
        }

        [TestMethod]
        public void TestGetDonationRequestByIDReturnsCorrectDonationRequest()
        {
            // Arrange
            DonationRequest expectedRequest = new DonationRequest
            {
                RequestID = 10000,
                UserID = "77777777-7777-7777-7777-777777777777",
                StreetAddress = "707 Grand Ave",
                City = "Des Moines",
                State = "IA",
                ZipCode = "50311",
                Status = "Pending",
                RequestDate = new DateTime(2026, 03, 01),
                Active = true,
                DeliveryDetail = new PickupDeliveryDetail
                {
                    PickupDeliveryDetailID = 10000,
                    UserID = "77777777-7777-7777-7777-777777777777",
                    Status = "Pending",
                    StreetAddress = "707 Grand Ave",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50311",
                    SpecialInstruction = "Ring doorbell"
                },
                RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Dell Laptop", Quantity = 1, Perishable = false, Status = "Pending" },
                        new DonationRequestLine { ItemID = "Plastic Cup", Quantity = 8, Perishable = false, Status = "Pending" }
                    }
            };
            DonationRequest actualRequest = null;
            // Act
            actualRequest = _manager.GetDonationRequestByID(10000);
            // Assert
            Assert.AreEqual(expectedRequest.RequestID, actualRequest.RequestID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestGetDonationRequestByIDThrowsExceptionWithInvalidDonationRequestID()
        {
            // Arrange
            // Act
            DonationRequest badRequest = _manager.GetDonationRequestByID(0);
            // Assert
        }

        [TestMethod]
        public void TestCancelDonationRequestByIDDeactivatesDonationRequest()
        {
            // Arrange
            bool expected = true;
            bool actual;
            // Act
            actual = _manager.CancelDonationRequestByID(10000);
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
            actual = _manager.CancelDonationRequestByID(0);
            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}

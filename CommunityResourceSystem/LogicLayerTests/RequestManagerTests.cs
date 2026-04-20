/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Unit tests for RequestManager
/// Last Updated By: Mouftaou Orou Dramani
/// Last Updated: 01/29/2026
/// What Was Changed: Initial Creation
/// Last Updated By: Celeste Brammer
/// Last Updated: 03/13/2026
/// What Was Changed: Added tests for the GetRequestsByVolunteerID and CancelRequestSignup methods
/// </summary>

using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 01/29/2026
    /// Summary: Unit tests for RequestManager. Verifies core Recipient Request behaviors:
    ///          cancel request, view requests, create request, and update request.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added create/update tests and expanded documentation.
    /// </summary>
    [TestClass]
    public class RequestManagerTests
    {
        private RequestManager _requestManager = null!;
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Initializes the RequestManager with a fake accessor before each test
        ///          so tests run without a database dependency.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Uses RequestAccessorFake.
        [TestInitialize]
        public void TestSetup()
        {
            _requestManager = new RequestManager(new RequestAccessorFake());
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling an existing active request returns true.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_ValidRequest_ReturnsTrue()
        {
            bool result = _requestManager.CancelRequest(100000, "No longer needed");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling a request that does not exist returns false.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_NonExistentRequest_ReturnsFalse()
        {
            bool result = _requestManager.CancelRequest(999999, "No longer needed");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling with an invalid request ID throws ArgumentException.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_InvalidId_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _requestManager.CancelRequest(-1, "Invalid ID"));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling with an empty reason throws ArgumentException.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_EmptyReason_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _requestManager.CancelRequest(100000, ""));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling with a null reason throws ArgumentException.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Uses null! to satisfy nullable warnings in test project.
        /// </summary>
        [TestMethod]
        public void CancelRequest_NullReason_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _requestManager.CancelRequest(100000, null!)); 
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies that cancelling with a reason longer than 1000 characters throws ArgumentException.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_TooLongReason_ThrowsArgumentException()
        {
            string longReason = new string('A', 1001);

            Assert.ThrowsException<ArgumentException>(() =>
                _requestManager.CancelRequest(100000, longReason));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: After cancelling an active request, verifies it appears in the user's cancelled list.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_ValidRequest_MakesRequestAppearInCancelledList()
        {
            string userId = "user001";

            bool cancelled = _requestManager.CancelRequest(100000, "No longer needed");
            var cancelledRequests = _requestManager.GetRequestsByUserAndStatus(userId, active: false);

            Assert.IsTrue(cancelled);
            Assert.IsTrue(cancelledRequests.Any(r => r.RequestID == 100000));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: After cancelling an active request, verifies it no longer appears in the user's active list.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void CancelRequest_ValidRequest_RemovesRequestFromActiveListForUser()
        {
            string userId = "user001";

            _requestManager.CancelRequest(100000, "No longer needed");
            var activeRequests = _requestManager.GetRequestsByUserAndStatus(userId, active: true);

            Assert.IsFalse(activeRequests.Any(r => r.RequestID == 100000));
        }

        // -------------------- VIEW MY REQUESTS TESTS --------------------

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies GetRequestsByUser returns a non-empty list for a valid user in fake data.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void GetRequestsByUser_ValidUser_ReturnsRequests()
        {
            var requests = _requestManager.GetRequestsByUser("user001");

            Assert.IsNotNull(requests);
            Assert.IsTrue(requests.Count > 0);
            Assert.IsTrue(requests.All(r => r.UserID == "user001"));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies GetRequestsByUser throws ArgumentException when userId is empty.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void GetRequestsByUser_InvalidUser_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _requestManager.GetRequestsByUser(""));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies GetRequestsByUserAndStatus(active=true) returns only active requests.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void GetRequestsByUserAndStatus_ActiveTrue_ReturnsOnlyActive()
        {
            var activeRequests = _requestManager.GetRequestsByUserAndStatus("user001", active: true);

            Assert.IsNotNull(activeRequests);
            Assert.IsTrue(activeRequests.All(r => r.Active));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Verifies GetRequestsByUserAndStatus(active=false) returns only cancelled requests.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        [TestMethod]
        public void GetRequestsByUserAndStatus_ActiveFalse_ReturnsOnlyCancelled()
        {
            var cancelledRequests = _requestManager.GetRequestsByUserAndStatus("user001", active: false);

            Assert.IsNotNull(cancelledRequests);
            Assert.IsTrue(cancelledRequests.All(r => !r.Active));
        }

        // -------------------- CREATE REQUEST TESTS --------------------
        // NOTE: If your CreateRequest returns bool instead of int, change the asserts accordingly.

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Verifies CreateRequest returns a new RequestID and the created request
        ///          appears in the user's request list.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation of create test.
        /// </summary>
        [TestMethod]
        public void CreateRequest_ValidRequest_ReturnsNewId()
        {
            var request = new Request
            {
                UserID = "user001",
                VolunteerID = 1000000,
                RequestTypeID = "Food",
                RequestDescription = "Unit test create request",
                StartDateTime = DateTime.Now.AddDays(1),
                StartAddress = "123 Test Start St",
                EndDateTime = DateTime.Now.AddDays(1).AddHours(1),
                EndAddress = "456 Test End Ave",
                Active = true,
                CreatedBy = 1
            };

            int newId = _requestManager.CreateRequest(request);

            Assert.IsTrue(newId > 0);

            var userRequests = _requestManager.GetRequestsByUser("user001");
            Assert.IsTrue(userRequests.Any(r => r.RequestID == newId));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Verifies CreateRequest throws ArgumentNullException when request is null.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation of create null test.
        /// </summary>
        [TestMethod]
        public void CreateRequest_NullRequest_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _requestManager.CreateRequest(null!));
        }

        // -------------------- UPDATE REQUEST TESTS --------------------

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Verifies UpdateRequest returns true for an existing active request and that
        ///          updated fields persist in the fake store.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Ensures required fields (addresses/times) are included to satisfy validation.
        /// </summary>
        [TestMethod]
        public void UpdateRequest_ExistingRequest_ReturnsTrue()
        {
            // Arrange
            var existing = _requestManager
                .GetRequestsByUser("user001")
                .First(r => r.RequestID == 100000);

            var updated = new Request
            {
                RequestID = existing.RequestID,
                UserID = existing.UserID,
                VolunteerID = existing.VolunteerID,
                RequestTypeID = existing.RequestTypeID,      
                RequestDescription = "Updated by unit test",
     
                StartDateTime = existing.StartDateTime,
                EndDateTime = existing.EndDateTime,
                
                StartAddress = "123 Test Start St, Cedar Rapids, IA",
                EndAddress = "456 Test End St, Cedar Rapids, IA",

                Active = existing.Active,
                CreatedBy = existing.CreatedBy,
                ModifiedBy = existing.ModifiedBy,
                DateCreated = existing.DateCreated,
                DateModified = DateTime.Now
            };

            // Act
            bool result = _requestManager.UpdateRequest(updated);

            // Assert
            Assert.IsTrue(result);

            var after = _requestManager
                .GetRequestsByUser(existing.UserID)
                .First(r => r.RequestID == existing.RequestID);

            Assert.AreEqual("Updated by unit test", after.RequestDescription);
            Assert.AreEqual(updated.StartAddress, after.StartAddress);
            Assert.AreEqual(updated.EndAddress, after.EndAddress);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Verifies UpdateRequest throws ArgumentNullException when request is null.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation of update null test.
        /// </summary>
        [TestMethod]
        public void UpdateRequest_NullRequest_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _requestManager.UpdateRequest(null!));
        }
        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Tests that GetRequestsByVolunteerID returns a list
        ///          of requests with the supplied volunteer id assigned
        ///          to them
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetRequestsByVolunteerIDReturnsCorrectList()
        {
            int volunteerId = 1000000;
            int expectedCount = 1;
            List<Request> actualList = _requestManager.GetRequestsByVolunteerID(volunteerId);
            Assert.AreEqual(expectedCount, actualList.Count);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Tests that GetRequestsByVolunteerID returns an empty
        ///          list when no requests match the supplied volunteer id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetRequestsByVolunteerIDReturnsEmptyListWithInvalidID()
        {
            int volunteerId = 0;
            int expectedCount = 0;
            List<Request> actualList = _requestManager.GetRequestsByVolunteerID(volunteerId);
            Assert.AreEqual(expectedCount, actualList.Count);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Tests that CancelRequestSignup returns true
        ///          when the request id matches a request in the data
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestCancelRequestSignupReturnsTrueWithValidRequestID()
        {
            int requestId = 100000;
            bool expected = true;
            bool actual = _requestManager.CancelRequestSignup(requestId);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Tests that CancelRequestSignup returns false
        ///          when the request id matches no requests in the data
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestCancelRequestSignupReturnsFalseWhenRequestIDNotFound()
        {
            int requestId = 0;
            bool expected = false;
            bool actual = _requestManager.CancelRequestSignup(requestId);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestSelectListOfActiveRequestsSucceeds()
        {
            int actualCount = 0;
            const int expectedCount = 1;

            actualCount = _requestManager.GetListOfActiveRequests().Count;

            Assert.AreEqual(expectedCount, actualCount);
        }
    }
}
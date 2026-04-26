using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: This class contains the unit tests for the request decision system.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    [TestClass]
    public sealed class RequestDecisionManagerTests
    {
        private IRequestDecisionManager _manager;
        private VolunteerRequestResponseAccessorFake _accessorFake;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Initializes fake dependencies before each unit test.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new VolunteerRequestResponseAccessorFake();
            _manager = new RequestDecisionManager(_accessorFake);
        }

        // ========================================
        // ACCEPT REQUEST TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: AcceptRequest returns true when a new accepted response is created successfully.
        /// </summary>
        [TestMethod]
        public void TestAcceptRequest_ReturnsTrueForNewAcceptedResponse()
        {
            // Arrange
            int requestID = 3000;
            int volunteerID = 2000;
            int modifiedBy = 2000;
            string notes = "I am available for this request.";

            // Act
            bool result = _manager.AcceptRequest(requestID, volunteerID, modifiedBy, notes);

            // Assert
            Assert.IsTrue(result);

            var response = _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);
            Assert.IsNotNull(response);
            Assert.AreEqual("Accepted", response.ResponseStatus);
            Assert.AreEqual(requestID, response.RequestID);
            Assert.AreEqual(volunteerID, response.VolunteerID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: AcceptRequest updates an existing response to Accepted.
        /// </summary>
        [TestMethod]
        public void TestAcceptRequest_UpdatesExistingResponseToAccepted()
        {
            // Arrange
            int requestID = 2048;
            int volunteerID = 1000000;
            int modifiedBy = 1000000;
            string notes = "My plans changed. I can accept this now.";

            // Act
            bool result = _manager.AcceptRequest(requestID, volunteerID, modifiedBy, notes);

            // Assert
            Assert.IsTrue(result);

            var response = _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);
            Assert.IsNotNull(response);
            Assert.AreEqual("Accepted", response.ResponseStatus);
            Assert.AreEqual(notes, response.Notes);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: AcceptRequest throws ValidationException for invalid request ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestAcceptRequest_ThrowsOnInvalidRequestID()
        {
            // Act
            _manager.AcceptRequest(0, 2000, 2000, "Test");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: AcceptRequest throws ValidationException for invalid volunteer ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestAcceptRequest_ThrowsOnInvalidVolunteerID()
        {
            // Act
            _manager.AcceptRequest(3000, 0, 2000, "Test");
        }

        // ========================================
        // DECLINE REQUEST TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: DeclineRequest returns true when a new declined response is created successfully.
        /// </summary>
        [TestMethod]
        public void TestDeclineRequest_ReturnsTrueForNewDeclinedResponse()
        {
            // Arrange
            int requestID = 4000;
            int volunteerID = 3000;
            string notes = "I am not available at that time.";

            // Act
            bool result = _manager.DeclineRequest(requestID, volunteerID, notes);

            // Assert
            Assert.IsTrue(result);

            var response = _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);
            Assert.IsNotNull(response);
            Assert.AreEqual("Declined", response.ResponseStatus);
            Assert.AreEqual(notes, response.Notes);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: DeclineRequest updates an existing response to Declined.
        /// </summary>
        [TestMethod]
        public void TestDeclineRequest_UpdatesExistingResponseToDeclined()
        {
            // Arrange
            int requestID = 2048;
            int volunteerID = 1000000;
            string notes = "Still unavailable.";

            // Act
            bool result = _manager.DeclineRequest(requestID, volunteerID, notes);

            // Assert
            Assert.IsTrue(result);

            var response = _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);
            Assert.IsNotNull(response);
            Assert.AreEqual("Declined", response.ResponseStatus);
            Assert.AreEqual(notes, response.Notes);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: DeclineRequest throws ValidationException for invalid request ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestDeclineRequest_ThrowsOnInvalidRequestID()
        {
            // Act
            _manager.DeclineRequest(-1, 3000, "Test");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: DeclineRequest throws ValidationException for invalid volunteer ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestDeclineRequest_ThrowsOnInvalidVolunteerID()
        {
            // Act
            _manager.DeclineRequest(4000, -10, "Test");
        }

        // ========================================
        // GET RESPONSE TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetVolunteerRequestResponseByRequestAndVolunteer returns an existing matching response.
        /// </summary>
        [TestMethod]
        public void TestGetVolunteerRequestResponseByRequestAndVolunteer_ReturnsMatchingResponse()
        {
            // Arrange
            int requestID = 2048;
            int volunteerID = 1000000;

            // Act
            VolunteerRequestResponse? result =
                _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(requestID, result.RequestID);
            Assert.AreEqual(volunteerID, result.VolunteerID);
            Assert.AreEqual("Declined", result.ResponseStatus);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetVolunteerRequestResponseByRequestAndVolunteer returns null when no response exists.
        /// </summary>
        [TestMethod]
        public void TestGetVolunteerRequestResponseByRequestAndVolunteer_ReturnsNullWhenNotFound()
        {
            // Arrange
            int requestID = 9999;
            int volunteerID = 8888;

            // Act
            VolunteerRequestResponse? result =
                _manager.GetVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetVolunteerRequestResponseByRequestAndVolunteer throws ValidationException for invalid request ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetVolunteerRequestResponseByRequestAndVolunteer_ThrowsOnInvalidRequestID()
        {
            // Act
            _manager.GetVolunteerRequestResponseByRequestAndVolunteer(0, 1000000);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetVolunteerRequestResponseByRequestAndVolunteer throws ValidationException for invalid volunteer ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetVolunteerRequestResponseByRequestAndVolunteer_ThrowsOnInvalidVolunteerID()
        {
            // Act
            _manager.GetVolunteerRequestResponseByRequestAndVolunteer(2048, 0);
        }
    }
}

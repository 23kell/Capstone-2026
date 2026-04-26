using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Tests for VolunteerManager
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    [TestClass]
    public class VolunteerManagerTests
    {
        IVolunteerManager _volunteerManager = null;
        [TestInitialize]
        public void TestSetup()
        {
            _volunteerManager = new VolunteerManager(new VolunteerAccessorFake());
        }

        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Tests that GetVolunteerByUserID returns volunteer data
        ///                     that matches the user id
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        [TestMethod]
        public void GetVolunteerByUserIDGetsCorrectVolunteerData()
        {
            string expectedUserId = "First";
            int expectedVolunteerId = 0;
            Volunteer actual = _volunteerManager.GetVolunteerByUserID(expectedUserId);

            Assert.AreEqual(expectedUserId, actual.UserID);
            Assert.AreEqual(expectedVolunteerId, actual.VolunteerID);

        }

        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Tests that GetVolunteerByUserID throws an exception
        ///                     when the user is not signed up as a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(AuthenticationException))]
        public void GetVolunteerByUserIDThrowsErrorWithInvalidUserID()
        {
            string expectedUserId = "NotVolunteer";
            Volunteer actual = _volunteerManager.GetVolunteerByUserID(expectedUserId);
        }

        /// <summary>
        /// Creator:			Cameron Bredberg
        /// Created:			3/28/2026
        /// Summary:			Tests that GetVolunteerByUserID throws an exception
        ///                     when the user is not an active volunteer
        /// Last Updated By:	Cameron Bredberg
        /// Last Updated:		3/28/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(AuthenticationException))]
        public void GetVolunteerByUserIDThrowsExceptionWithInactiveVolunteer()
        {
            _volunteerManager.GetVolunteerByUserID("NotActive");
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that AddVolunteerRequest returns true when valid
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void AddVolunteerRequestReturnsTrueOnSuccess()
        {
            Volunteer newVolunteer = new Volunteer() { UserID = "NewVolunteer", Active = true };
            bool result = _volunteerManager.AddVolunteerRequest(newVolunteer);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that GetAllVolunteerRequests returns all volunteers
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetAllVolunteerRequestsReturnsExpectedCount()
        {
            int expectedCount = 7;
            var result = _volunteerManager.GetAllVolunteerRequests();
            Assert.AreEqual(expectedCount, result.Count);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that EditVolunteerRequest returns true on success
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void EditVolunteerRequestReturnsTrueOnSuccess()
        {
            Volunteer oldV = _volunteerManager.GetAllVolunteerRequests()[0];
            Volunteer newV = new Volunteer() { VolunteerID = oldV.VolunteerID, UserID = "Updated" };
            bool result = _volunteerManager.EditVolunteerRequest(oldV, newV);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that DeactivateVolunteerRequest returns true on success
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void DeactivateVolunteerRequestReturnsTrueOnSuccess()
        {
            // arrange
            const int volunteerID = 103;

            // act
            bool result = _volunteerManager.DeactivateVolunteerRequest(volunteerID);

            // assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that ActivateVolunteerRequest returns true on success
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ActivateVolunteerRequestReturnsTrueOnSuccess()
        {
            // arrange
            const int volunteerID = 102;

            // act
            bool result = _volunteerManager.ActivateVolunteerRequest(volunteerID);

            // assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that AcceptVolunteerRequest updates status to Accepted
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void AcceptVolunteerRequestReturnsTrueOnSuccess()
        {
            int volunteerID = 101; // Pending
            bool result = _volunteerManager.AcceptVolunteerRequest(volunteerID);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Tests that DenyVolunteerRequest updates status to Denied
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void DenyVolunteerRequestReturnsTrueOnSuccess()
        {
            int volunteerID = 101; // Pending
            bool result = _volunteerManager.DenyVolunteerRequest(volunteerID);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Tests that GetAllGroups returns all groups
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetAllGroupsReturnsExpectedCount()
        {
            int expectedCount = 2;
            var result = _volunteerManager.GetAllGroups();
            Assert.AreEqual(expectedCount, result.Count);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Tests that GetAllStatuses returns all statuses
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetAllStatusesReturnsExpectedCount()
        {
            int expectedCount = 5;
            var result = _volunteerManager.GetAllStatuses();
            Assert.AreEqual(expectedCount, result.Count);
        }
    }
}

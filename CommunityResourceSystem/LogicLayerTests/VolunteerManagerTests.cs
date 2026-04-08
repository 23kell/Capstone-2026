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
    }
}

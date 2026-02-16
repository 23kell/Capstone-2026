using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayer;
using DataAccessFakes;
using Microsoft.IdentityModel.Tokens;
using System.Numerics;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: This class is for dealing with creating meetings.
    /// Last updated by: Cooper Wilson
    /// Last updated: 02/13/2026
    /// Changes: Added test methods updating and retrieving meetings
    /// </summary>
    [TestClass]
    public sealed class MeetingManagerTests
    {
        IMeetingManager _manager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _manager = new MeetingManager(new MeetingAccessorFakes());
        }

        [TestMethod]
        public void TestCreateMeetingSucceedsWithCorrectInput()
        {
            Meeting meeting = new Meeting()
            {
                MeetingID = 1,
                MeetingName = "Example2",
                MeetingType = "Example Type2",
                MeetingDescription = "Example Description2",
                MeetingAddress = "Example address2",
                MeetingFrequency = "Example frequency2",
                StartTime = new TimeOnly(14, 30),
                EndTime = new TimeOnly(23, 0),
                MeetingDay = "08/13/1998",
                MaxCapacity = 5,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true,
                SponsorID = 1,
                Notes = "Many example notes",
            };
            int result = 0;
            const int expectedResult = 1;

            result = _manager.AddMeeting(meeting);

            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestCreateMeetingFailsWithNoInput()
        {
            Meeting meeting = new Meeting();
            int result = 0;
            const int expectedResult = 1;

            result = _manager.AddMeeting(meeting);
        }



        [TestMethod]
        public void TestSelectAllMeetingTypesReturnsAllMeetings()
        {
            List<string> types;
            const bool expectedResult = true;
            bool actualResult = false;

            types = _manager.GetAllMeetingTypes();
            if (!types.IsNullOrEmpty())
            {
                actualResult = true;
            }

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        public void TestSelectAMeetingByIDSucceedsWithCorrectID()
        {
            int meetingID = 0;
            const int expectedMeetingID = 0;
            int actualMeetingID;

            actualMeetingID = _manager.GetAMeetingByID(meetingID).MeetingID;

            Assert.AreEqual(expectedMeetingID, actualMeetingID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestSelectMeetingByIDFailsIfProvidedIncorrectID()
        {
            int meetingID = 4;
            const int expectedMeetingID = 4;
            int actualMeetingID;

            actualMeetingID = _manager.GetAMeetingByID(meetingID).MeetingID;
        }

        [TestMethod]
        public void TestDeactivateMeetingByIDSucceeds()
        {
            int meetingID = 0; 
            const int expectedMeetingID = 0;
            int actualMeetingID;

            actualMeetingID = _manager.DeactivateMeetingByID(meetingID);

            Assert.AreEqual(expectedMeetingID, actualMeetingID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestDeactivateMeetingByIDFailsIfProvidedIncorrectID()
        {
            int meetingID = 4;
            const int expectedMeetingID = 4;
            int actualMeetingID;

            actualMeetingID = _manager.DeactivateMeetingByID(meetingID);

        }

        public void TestGetMeetingsByActiveGetsAllActiveMeetings()
        {
            // Arrange
            int expectedCount = 3;
            int actualCount = 0;
            // Act
            List<Meeting> meetings = _manager.GetMeetingsByActive();
            actualCount = meetings.Count;
            // Assert
            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod]
        public void TestGetMeetingsByActiveGetsAllInactiveMeetings()
        {
            // Arrange
            int expectedCount = 1;
            int actualCount = 0;
            bool inactive = false;
            // Act
            List<Meeting> meetings = _manager.GetMeetingsByActive(inactive);
            actualCount = meetings.Count;
            // Assert
            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod]
        public void TestUpdateMeetingUpdatesMeeting()
        {
            // Arrange
            string expectedResult = "UpdatedName";
            string actualResult = "";
            Meeting meetingToUpdate = _manager.GetMeetingsByActive().FirstOrDefault();
            Meeting updatedMeeting = _manager.GetMeetingsByActive().FirstOrDefault();
            updatedMeeting.MeetingName = expectedResult;
            // Act
            _manager.EditMeeting(meetingToUpdate, updatedMeeting);
            actualResult = _manager.GetMeetingsByActive().FirstOrDefault().MeetingName;
            // Assert
            Assert.AreEqual(expectedResult, actualResult);
        }
    }
}

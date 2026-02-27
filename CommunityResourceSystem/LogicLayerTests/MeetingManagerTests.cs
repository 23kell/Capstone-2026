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
    /// Last updated: 02/20/2026
    /// Changes: Added test methods for sorting meetings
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

        [TestMethod]
        public void TestSortMeetingsByDateAscendingSortsCorrectly()
        {
            // Arrange
            Meeting expectedFirstMeeting = _manager.GetAMeetingByID(0);
            Meeting actualFirstMeeting;
            Meeting expectedLastMeeting = _manager.GetAMeetingByID(200);
            Meeting actualLastMeeting;
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateAscending(_manager.GetMeetingsByActive());
            actualFirstMeeting = sortedMeetings.First();
            actualLastMeeting = sortedMeetings.Last();
            // Assert
            Assert.AreEqual(expectedFirstMeeting, actualFirstMeeting);
            Assert.AreEqual(expectedLastMeeting, actualLastMeeting);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSortMeetingsByDateAscendingThrowsExceptionIfPassedEmptyListOfMeetings()
        {
            // Arrange
            List<Meeting> emptyList = new List<Meeting>();
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateAscending(emptyList);
            // Assert
            // Nothing to do
        }

        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void TestSortMeetingsByDateAscendingThrowsExceptionIfMeetingDayIsNotParseableToDateTime()
        {
            // Arrange
            List<Meeting> meetings = _manager.GetMeetingsByActive();
            meetings.Add(new Meeting
            {
                MeetingID = 5,
                MeetingName = "Example15",
                MeetingType = "AL",
                MeetingDescription = "Example Description",
                MeetingAddress = "Example address",
                MeetingFrequency = "Example frequency",
                StartTime = new TimeOnly(12, 30),
                EndTime = new TimeOnly(13, 0),
                MeetingDay = "tuesday",
                MaxCapacity = 15,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true,
                SponsorID = 0,
                Notes = "None",
            });
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateAscending(meetings);
            // Assert
            // Nothing to do
        }

        [TestMethod]
        public void TestSortMeetingsByDateDescendingSortsCorrectly()
        {
            // Arrange
            Meeting expectedFirstMeeting = _manager.GetAMeetingByID(0);
            Meeting actualFirstMeeting;
            Meeting expectedLastMeeting = _manager.GetAMeetingByID(200);
            Meeting actualLastMeeting;
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateDescending(_manager.GetMeetingsByActive());
            actualFirstMeeting = sortedMeetings.Last();
            actualLastMeeting = sortedMeetings.First();
            // Assert
            Assert.AreEqual(expectedFirstMeeting, actualFirstMeeting);
            Assert.AreEqual(expectedLastMeeting, actualLastMeeting);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSortMeetingsByDateDescendingThrowsExceptionIfPassedEmptyListOfMeetings()
        {
            // Arrange
            List<Meeting> emptyList = new List<Meeting>();
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateDescending(emptyList);
            // Assert
            // Nothing to do
        }

        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void TestSortMeetingsByDateDescendingThrowsExceptionIfMeetingDayIsNotParseableToDateTime()
        {
            // Arrange
            List<Meeting> meetings = _manager.GetMeetingsByActive();
            meetings.Add(new Meeting
            {
                MeetingID = 5,
                MeetingName = "Example15",
                MeetingType = "AL",
                MeetingDescription = "Example Description",
                MeetingAddress = "Example address",
                MeetingFrequency = "Example frequency",
                StartTime = new TimeOnly(12, 30),
                EndTime = new TimeOnly(13, 0),
                MeetingDay = "tuesday",
                MaxCapacity = 15,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true,
                SponsorID = 0,
                Notes = "None",
            });
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByDateDescending(meetings);
            // Assert
            // Nothing to do
        }

        [TestMethod]
        public void TestSortMeetingsByTypeThenNameAToZSortsCorrectly()
        {
            // Arrange
            Meeting expectedFirstMeeting = _manager.GetAMeetingByID(0);
            Meeting actualFirstMeeting;
            Meeting expectedLastMeeting = _manager.GetAMeetingByID(400);
            Meeting actualLastMeeting;
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByTypeThenNameAToZ(_manager.GetMeetingsByActive(), "AA");
            actualFirstMeeting = sortedMeetings[0];
            actualLastMeeting = sortedMeetings[1];
            // Assert
            Assert.AreEqual(2, sortedMeetings.Count);
            Assert.AreEqual(expectedFirstMeeting, actualFirstMeeting);
            Assert.AreEqual(expectedLastMeeting, actualLastMeeting);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSortMeetingsByTypeThenNameAToZThrowsExceptionIfPassedEmptyListOfMeetings()
        {
            // Arrange
            List<Meeting> emptyList = new List<Meeting>();
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByTypeThenNameAToZ(emptyList, "AA");
            // Assert
            // Nothing to do
        }

        [TestMethod]
        public void TestSortMeetingsByTypeThenNameAToZReturnsEmptyListIfMeetingTypeIsntValid()
        {
            // Arrange
            List<Meeting> meetings = _manager.GetMeetingsByActive();
            int expectedCount = 0;
            int actualCount;
            // Act
            List<Meeting> sortedMeetings = _manager.SortMeetingsByTypeThenNameAToZ(meetings, "InvalidMeetingType");
            actualCount = sortedMeetings.Count;
            // Assert
            Assert.AreEqual(expectedCount, actualCount);
        }
    }
}

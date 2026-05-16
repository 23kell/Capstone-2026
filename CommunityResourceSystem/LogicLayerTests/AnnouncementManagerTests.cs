using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;


namespace LogicLayerTests
{
    [TestClass]
    public sealed class AnnouncementManagerTests
    {
        IAnnouncementManager _announcementManager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _announcementManager = new AnnouncementManager(new AnnouncementAccessorFake());
        }


        [TestMethod]
        public void TestAddAnnouncementReturnsOneOnSuccess()
        {
            // Arrange
            string announcementTitle = "Valid Test Announcement";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = "Online";

            DateTime beginDisplayAt = DateTime.Now;
            DateTime importantDateTime = DateTime.Now.AddDays(1);
            DateTime endDisplayAt = DateTime.Now.AddDays(2);

            string groupsName = "dddddddd-dddd-dddd-dddd-dddddddddddd"; // Fake groupsName


            // Act
            int result = _announcementManager.AddAnnouncement
                (
                    announcementTitle,
                    announcementDetails,
                    announcementType,
                    importance,
                    location,
                    beginDisplayAt,
                    endDisplayAt,
                    importantDateTime,
                    groupsName
                );

            // Assert
            Assert.AreEqual(1, result);
        }



        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentNullExceptionForMissingTitle()
        {
            // Arrange
            string announcementTitle = "";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = "Online";
            DateTime beginDisplayAt = new DateTime(2026, 2, 1);
            DateTime endDisplayAt = new DateTime(2026, 3, 1);
            DateTime importantDateTime = new DateTime(2026, 1, 1); // Invalid Date (Before BeginDisplayAt)
            string groupsName = "Online Attendees";


            // Act
            _announcementManager.AddAnnouncement
                (
                    announcementTitle,
                    announcementDetails,
                    announcementType,
                    importance,
                    location,
                    beginDisplayAt,
                    endDisplayAt,
                    importantDateTime,
                    groupsName
                );
        }


        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentNullExceptionForMissingLocation()
        {
            // Arrange
            string announcementTitle = "";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = "";
            DateTime beginDisplayAt = new DateTime(2026, 1, 1);
            DateTime importantDateTime = new DateTime(2026, 2, 1);
            DateTime endDisplayAt = new DateTime(2026, 1, 1);
            string groupsName = "Cedar Rapids Classes";


            // Act
            _announcementManager.AddAnnouncement
                (
                    announcementTitle,
                    announcementDetails,
                    announcementType,
                    importance,
                    location,
                    beginDisplayAt,
                    endDisplayAt,
                    importantDateTime,
                    groupsName
                );
        }


        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentOutOfRangeForEndBeforeBegin()
        {
            // Arrange
            string announcementTitle = "Test Title";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "Low";
            string location = "Room 1";
            DateTime beginDisplayAt = new DateTime(2026, 2, 2);
            DateTime endDisplayAt = new DateTime(2026, 1, 1); // Invalid Date (Before BeginDisplayAt)
            DateTime importantDateTime = new DateTime(2026, 1, 1); // Invalid Date (Before BeginDisplayAt)
            string groupsName = "Group 1"; // Fake groupsName

            // Act
            _announcementManager.AddAnnouncement(announcementTitle, announcementDetails, announcementType, importance, location, beginDisplayAt, endDisplayAt, importantDateTime, groupsName);

            // Assert
            // Nothing to do
        }

        // Test case for exceeding AnnouncementTitle limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentExceptionForExceedingAnnouncementTitleCharacterLimit()
        {
            // Arrange
            string announcementTitle = new string('E', 101); // 101 Es -> Should Throw Exception
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = "Online";
            DateTime beginDisplayAt = DateTime.Now;
            DateTime endDisplayAt = DateTime.Now.AddDays(1);
            DateTime importantDateTime = DateTime.Now;
            string groupsName = "Group 2";

            // Act
            _announcementManager.AddAnnouncement(
                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName
            );
        }

        // Test case for exceeding AnnouncementType limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentExceptionForExceedingAnnouncementTypeCharacterLimit()
        {
            // Arrange
            string announcementTitle = "Valid Test Title";
            string announcementDetails = "Test Details";
            string announcementType = new string('E', 51); // 51 Es -> Should Throw Exception
            string importance = "High";
            string location = "Online";
            DateTime beginDisplayAt = DateTime.Now;
            DateTime endDisplayAt = DateTime.Now.AddDays(1);
            DateTime importantDateTime = DateTime.Now;
            string groupsName = "Group 1";

            // Act
            _announcementManager.AddAnnouncement(
                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName
            );
        }

        // Test case for exceeding Importance limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentExceptionForExceedingImportanceLevelCharacterLimit()
        {
            // Arrange
            string announcementTitle = "Valid Test Title";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = new string('C', 21); // Exceeds 20 characters
            string location = "Online";
            DateTime beginDisplayAt = DateTime.Now;
            DateTime endDisplayAt = DateTime.Now.AddDays(1);
            DateTime importantDateTime = DateTime.Now;
            string groupsName = "Room 5";

            // Act
            _announcementManager.AddAnnouncement(
                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName
            );
        }

        // Test case for exceeding Location limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentExceptionForExceedingLocationCharacterLimit()
        {
            // Arrange
            string announcementTitle = "Valid Test Title";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = new string('E', 101); // 101 Es -> Should Throw Exception
            DateTime beginDisplayAt = DateTime.Now;
            DateTime endDisplayAt = DateTime.Now.AddDays(1);
            DateTime importantDateTime = DateTime.Now;
            string groupsName = "Group 1";

            // Act
            _announcementManager.AddAnnouncement(
                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName
            );
        }

        // Test case for exceeding groupsName limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddAnnouncementThrowsArgumentExceptionForExceedingGroupsNameCharacterLimit()
        {
            // Arrange
            string announcementTitle = "Valid Test Title";
            string announcementDetails = "Test Details";
            string announcementType = "General";
            string importance = "High";
            string location = "Online";
            DateTime beginDisplayAt = DateTime.Now;
            DateTime endDisplayAt = DateTime.Now.AddDays(1);
            DateTime importantDateTime = DateTime.Now;

            string groupsName = new string('E', 51); // 51 Es -> Should Throw Exception

            // Act
            _announcementManager.AddAnnouncement(
                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName
            );
        }


        [TestMethod]
        public void TestEditAnnouncementReturnsOneOnSuccess()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = "New Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newImportantDateTime = DateTime.Now.AddDays(1);
            DateTime newEndDisplayAt = DateTime.Now.AddDays(2);
            string newGroupsName = "Iowa City Groups";

            // Act
            int result = _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );

            // Assert
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentNullExceptionForMissingTitle()
        {
            // Arrange
            string announcementId = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

            string announcementTitle = "Faked Announcement 2";
            string announcementDetails = "Details of Faked Announcement 2";
            string announcementType = "General";
            string importance = "Medium";
            string location = "Iowa City, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "All Students";




            string newAnnouncementTitle = "";
            string newAnnouncementDetails = "Updated Details of Faked Announcement 2";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newImportantDateTime = DateTime.Now.AddDays(1);
            DateTime newEndDisplayAt = DateTime.Now.AddDays(2);
            string newGroupsName = "Iowa City Groups";

            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentNullExceptionForMissingLocation()
        {
            // Arrange
            string announcementId = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb";
            string announcementTitle = "Faked Announcement 3";
            string announcementDetails = "Details of Faked Announcement 3";
            string announcementType = "Update";
            string importance = "Low";
            string location = "Coralville, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Class 3";

            string newAnnouncementTitle = "New Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newImportantDateTime = DateTime.Now.AddDays(1);
            DateTime newEndDisplayAt = DateTime.Now.AddDays(2);
            string newGroupsName = "Iowa City Groups";

            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentOutOfRangeForEndBeforeBegin()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";
            string announcementTitle = "Test Title";
            string announcementDetails = "Updated Details";
            string announcementType = "General";
            string importance = "Low";
            string location = "Room 1";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "dddddddd-dddd-dddd-dddd-dddddddddddd";



            string newAnnouncementTitle = "New Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newbeginDisplayAt = DateTime.Now.AddDays(1);
            DateTime newendDisplayAt = DateTime.Now; // Invalid Date (Before BeginDisplayAt)
            DateTime newimportantDateTime = DateTime.Now.AddDays(1); // Invalid Date (Before BeginDisplayAt)
            string newGroupsName = "Iowa City Groups";

            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newbeginDisplayAt,
                newendDisplayAt,
                newimportantDateTime,
                newGroupsName

            );
        }


        // Test case for exceeding AnnouncementTitle limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForEmptyAnnouncementTitle()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = "";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = "Iowa City Groups";


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }




        // Test case for exceeding AnnouncementTitle limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForExceedingAnnouncementTitleCharacterLimit()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = new string('E', 101); // 101 Es -> Should Throw Exception
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = "Iowa City Groups";


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        // Test case for exceeding AnnouncementType limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForExceedingAnnouncementTypeCharacterLimit()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";


            string newAnnouncementTitle = "Valid Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = new string('E', 101); // 101 Es -> Should Throw Exception
            string newImportance = "High";
            string newLocation = "In-Person Only";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = "Iowa City Groups";


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }


        // Test case for exceeding Importance limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForExceedingImportanceCharacterLimit()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = "Valid Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = new string('E', 21); // 21 Es -> Should Throw Exception
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = "Iowa City Groups";


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        // Test case for exceeding Importance limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForExceedingLocationCharacterLimit()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = "Valid Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = new string('E', 101); // 101 Es -> Should Throw Exception
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = "Iowa City Groups";


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        // Test case for exceeding Importance limit
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditAnnouncementThrowsArgumentExceptionForExceedingGroupsNameCharacterLimit()
        {
            // Arrange
            string announcementId = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            string announcementTitle = "Faked Announcement 1";
            string announcementDetails = "Details of Faked Announcement 1";
            string announcementType = "Cancellation";
            string importance = "High";
            string location = "Cedar Rapids, IA";
            DateTime beginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0);
            DateTime endDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0);
            DateTime importantDateTime = new DateTime(2025, 1, 2, 11, 0, 0);
            string groupsName = "Iowa City Group 1";

            string newAnnouncementTitle = "Valid Test Title";
            string newAnnouncementDetails = "Updated Details";
            string newAnnouncementType = "Low";
            string newImportance = "High";
            string newLocation = "Online";
            DateTime newBeginDisplayAt = DateTime.Now;
            DateTime newEndDisplayAt = DateTime.Now.AddDays(1);
            DateTime newImportantDateTime = DateTime.Now;
            string newGroupsName = new string('E', 51); // 51 Es -> Should Throw Exception


            // Act
            _announcementManager.EditAnnouncement(
                announcementId,

                announcementTitle,
                announcementDetails,
                announcementType,
                importance,
                location,
                beginDisplayAt,
                endDisplayAt,
                importantDateTime,
                groupsName,

                newAnnouncementTitle,
                newAnnouncementDetails,
                newAnnouncementType,
                newImportance,
                newLocation,
                newBeginDisplayAt,
                newEndDisplayAt,
                newImportantDateTime,
                newGroupsName

            );
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/10/2026
        /// Summary: Test Method for selecting an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void SelectAnnouncementByIDReturnsAnnouncementWhenMatchingIDExists()
        {
            // Act
            var selectedAnnnouncement = _announcementManager.GetAnnouncementByID("bbbbbbbb-2222-bbbb-2222-bbbbbbbb2222");

            // Assert
            Assert.IsNotNull(selectedAnnnouncement, "Expected a non-null announcement when ID exists.");

            Assert.AreEqual("Faked Announcement 18", selectedAnnnouncement.AnnouncementTitle);
            Assert.AreEqual("Details of Faked Announcement 18", selectedAnnnouncement.AnnouncementDetails);
            Assert.AreEqual("Reminder", selectedAnnnouncement.AnnouncementType);
            Assert.AreEqual("Low", selectedAnnnouncement.Importance);
            Assert.AreEqual("Muscatine, IA", selectedAnnnouncement.Location);
            Assert.AreEqual(new DateTime(2025, 1, 1, 10, 0, 0), selectedAnnnouncement.BeginDisplayAt);
            Assert.AreEqual(new DateTime(2025, 1, 8, 22, 0, 0), selectedAnnnouncement.EndDisplayAt);
            Assert.AreEqual(new DateTime(2025, 1, 2, 11, 0, 0), selectedAnnnouncement.ImportantDateTime);
            Assert.AreEqual("Class 2", selectedAnnnouncement.GroupsName);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/10/2026
        /// Summary: Test Method for selecting an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void SelectAnnouncementByIDThrowsApplicationExceptionForEmptySet()
        {
            // Act
            _announcementManager.GetAnnouncementByID("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
        }
    }
}
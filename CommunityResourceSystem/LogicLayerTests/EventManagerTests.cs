using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DataAccessFakes;
using DataDomain;
using LogicLayer;

namespace LogicLayerTests
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/07/2026
    /// Summary: This class contains unit tests for the EventManager class.
    /// Last updated by:
    /// Last updated:
    /// Changes: EventManagerTests Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class EventManagerTests
    {
        private EventManager _event = null;
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method initializes test dependencies before any test is 
        ///          executed and Configures the EventManager with a fake event accessor.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _event = new EventManager(new EventAccessorFake());
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that AddEvent returns a valid EventID
        ///          when a valid event object is provided.
        /// Last updated by:
        /// Last updated:
        /// Changes:  TestCAddEventReturnsValidEventID Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCAddEventReturnsValidEventID()
        {
            // arrange
            Event newEvent = new Event()
            {
                UserID = "33333333-3333-3333-3333-333333333333",
                GroupID = 3,
                EventName = "Clothing Donation",
                Location = "Downtown Center",
                Description = "Clothing Donation Downtown Center",
                EventDateTime = DateTime.Now.AddDays(7),
                VolunteersRequested = 10,
                VolunteersNeeded = 5,
                IsActive = true,
                Notes = "Bring gloves"
            };

            int eventID = 0;

            // act
            eventID = _event.AddEvent(newEvent);

            // assert
            Assert.IsTrue(eventID > 0);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that AddEvent throws an ApplicationException
        ///          when invalid event data is provided.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestAddEventThrowsApplicationException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddEventThrowsApplicationException()
        {
            // arrange
            Event newEvent = new Event()
            {
                UserID = "44444444-4444-4444-4444-444444444444",
                GroupID = 4,
                EventName = "Valid Name",
                Location = "Some Location",
                EventDateTime = DateTime.Now.AddDays(1),
                VolunteersRequested = -5, 
                VolunteersNeeded = -2,
                IsActive = true
            };

            // act
            _event.AddEvent(newEvent);

            // assert
            // exception expected
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: Verifies that AddEvent throws an ArgumentNullException
        ///          when a null event object is provided.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestAddEventThrowsArgumentNullException Initial Creation.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestAddEventThrowsArgumentNullException()
        {
            // arrange
            Event newEvent = null;

            // act
            _event.AddEvent(newEvent);

            // assert
            // exception expected, no assertion needed
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that EditEvent returns true
        ///          when the event update is successful.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestUpdateEventReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestEditEventReturnsTrue()
        {
            // Arrange
            List<EventVM> allEvents = _event.GetAllEvents();
            EventVM existingEvent = allEvents.First(e => e.EventID == 100000);

            // Create an updated version of the event
            Event newEvent = new Event()
            {
                EventID = existingEvent.EventID,
                UserID = existingEvent.UserID,
                GroupID = existingEvent.GroupID,
                EventName = "Updated Food Drive",
                Location = "Updated Location",
                Description = "Updated Description",
                EventDateTime = DateTime.Now.AddDays(10),
                VolunteersRequested = 30,
                VolunteersNeeded = 15,
                IsActive = true,
                Notes = "Updated Notes",
                Image = existingEvent.Image
            };

            // Act
            bool result = _event.EditEvent(newEvent, existingEvent);

            // Assert
            Assert.IsTrue(result);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that EditEvent throws an ApplicationException
        ///          when either the new or old event is null.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestEditEventThrowsApplicationExceptionForNullEvents Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditEventThrowsApplicationExceptionForNullEvents()
        {
            // arrange
            Event oldEvent = null;
            Event newEvent = null;

            // act
            _event.EditEvent(newEvent, oldEvent);

            // assert
            // exception expected
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that EditEvent throws an ApplicationException
        ///          when either the new or old event has invalid data.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestEditEventThrowsApplicationExceptionForInvalidData Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditEventThrowsApplicationExceptionForInvalidData()
        {
            // arrange
            Event oldEvent = new Event()
            {
                EventID = 999999
            };

            Event newEvent = new Event()
            {
                EventName = "Invalid Event"
            };

            bool result = true;

            // act
            result = _event.EditEvent(newEvent, oldEvent);

            // assert
            // nothing, exception is expected
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that GetAllEvents returns
        ///          a list of events from the fake data store.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestGetAllEventsReturnsList Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllEventsReturnsList()
        {
            // arrange
            List<EventVM> events = null;

            // act
            events = _event.GetAllEvents();

            // assert
            Assert.IsNotNull(events);
            Assert.AreEqual(2, events.Count);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that GetActiveEvents returns
        ///          only active events.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestGetActiveEventsReturnsOnlyActive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetActiveEventsReturnsOnlyActive()
        {
            // arrange
            List<EventVM> activeEvents = null;

            // act
            activeEvents = _event.GetActiveEvents();

            // assert
            Assert.AreEqual(1, activeEvents.Count);
            Assert.IsTrue(activeEvents[0].IsActive);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that GetActiveEvents returns an empty 
        ///          list if no events are active.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestGetActiveEventsReturnsEmptyIfNoneActive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetActiveEventsReturnsEmptyIfNoneActive()
        {
            // arrange
            _event.DeactivateEvent(100000);

            List<EventVM> activeEvents = null;

            // act
            activeEvents = _event.GetActiveEvents();

            // assert
            Assert.IsNotNull(activeEvents);
            Assert.AreEqual(0, activeEvents.Count);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that DeactivateEvent returns true
        ///          when the event is successfully deactivated.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestDeactivateEventReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestDeactivateEventReturnsTrue()
        {
            // arrange
            bool result = false;

            // act
            result = _event.DeactivateEvent(100000);

            // assert
            Assert.IsTrue(result);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that DeactivateEvent returns false
        ///          when the event is already inactive.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestDeactivateEventAlreadyInactiveReturnsFalse Initial Creation.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(System.ApplicationException))]
        public void TestDeactivateEventAlreadyInactiveThrowExeption()
        {
            // arrange
            _event.DeactivateEvent(100001); // already inactive
            bool result = true;

            // act
            result = _event.DeactivateEvent(100001);

            // assert
            // nothing, exception is expected
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that ReactivateEvent returns true
        ///          when the event is successfully reactivated.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestReactivateEventReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestReactivateEventReturnsTrue()
        {
            // arrange
            _event.DeactivateEvent(100000);
            bool result = false;

            // act
            result = _event.ReactivateEvent(100000);

            // assert
            Assert.IsTrue(result);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/07/2026
        /// Summary: This method verifies that ReactivateEvent returns false
        ///          when the event is already active.
        /// Last updated by:
        /// Last updated:
        /// Changes: TestReactivateEventAlreadyActiveReturnsFalse Initial Creation.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(System.ApplicationException))]
        public void TestReactivateEventAlreadyActiveThrowException()
        {
            // arrange
            bool result = true;

            // act
            result = _event.ReactivateEvent(100000); // already active

            // assert
            // nothing, exception is expected
        }
    }
}

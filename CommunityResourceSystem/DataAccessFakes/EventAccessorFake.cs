using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This class creates fake data used for testing event-related 
    ///          functionality without connecting to the database.
    /// Last updated by:
    /// Last updated: 
    /// Changes: EventAccessorFake Initial Creation.
    /// </summary>
    public class EventAccessorFake : IEventAccessor
    {
        private List<EventVM> _events = new List<EventVM>();
        public EventAccessorFake()
        {
            _events.Add(new EventVM()
            {
                EventID = 100000,
                UserID = "11111111-1111-1111-1111-111111111111",
                GroupID = 1,
                GroupName = "Community Helpers",
                EventName = "Food Drive",
                Location = "Community Center",
                Description = "Community Center Food Drive",
                EventDateTime = DateTime.Now.AddDays(7),
                VolunteersRequested = 10,
                VolunteersNeeded = 5,
                IsActive = true,
                Notes = "Bring gloves"
            });

            _events.Add(new EventVM()
            {
                EventID = 100001,
                UserID = "22222222-2222-2222-2222-222222222222",
                GroupID = 2,
                GroupName = "City Volunteers",
                EventName = "Park Cleanup",
                Location = "City Park",
                EventDateTime = DateTime.Now.AddDays(3),
                VolunteersRequested = 15,
                VolunteersNeeded = 0,
                IsActive = false,
                Notes = "Cancelled"
            });
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method creates an event object from the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: InsertEvent Initial Creation.
        /// </summary>
        public int InsertEvent(Event newEvent)
        {
            int newEventId = 100000;

            if (_events.Count > 0)
            {
                newEventId = _events.Max(e => e.EventID) + 1;
            }
            newEvent.EventID = newEventId;

            _events.Add(new EventVM()
            {
                EventID = newEventId,
                UserID = newEvent.UserID,
                GroupID = newEvent.GroupID,
                EventName = newEvent.EventName,
                Location = newEvent.Location,
                EventDateTime = newEvent.EventDateTime,
                VolunteersRequested = newEvent.VolunteersRequested,
                VolunteersNeeded = newEvent.VolunteersNeeded,
                IsActive = newEvent.IsActive,
                Notes = newEvent.Notes,
                Image = newEvent.Image
            });

            return newEventId;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method updates current event data with new data from the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: UpdateEvent Initial Creation.
        /// </summary>
        public int UpdateEvent(Event newEvent, Event oldEvent)
        {
            int result = 0;

            if (oldEvent == null)
            {
                throw new ArgumentNullException(nameof(oldEvent));
            }

            if (newEvent == null)
            {
                throw new ArgumentNullException(nameof(newEvent));
            }

            if (oldEvent.EventID == newEvent.EventID)
            {
                // Find existing event in the list (match ALL old values)
                var existingEvent = _events.FirstOrDefault(e =>
                    e.EventID == oldEvent.EventID &&
                    e.GroupID == oldEvent.GroupID &&
                    e.Location == oldEvent.Location &&
                    e.EventDateTime == oldEvent.EventDateTime &&
                    e.VolunteersRequested == oldEvent.VolunteersRequested &&
                    e.VolunteersNeeded == oldEvent.VolunteersNeeded &&
                    e.EventName == oldEvent.EventName &&
                    e.Description == oldEvent.Description &&
                    e.IsActive == oldEvent.IsActive &&
                    e.Notes == oldEvent.Notes &&
                    (
                        (e.Image == null && oldEvent.Image == null) ||
                        (e.Image != null && oldEvent.Image != null &&
                         e.Image.SequenceEqual(oldEvent.Image))
                    )
                );

                if (existingEvent != null)
                {
                    existingEvent.GroupID = newEvent.GroupID;
                    existingEvent.Location = newEvent.Location;
                    existingEvent.EventDateTime = newEvent.EventDateTime;
                    existingEvent.VolunteersRequested = newEvent.VolunteersRequested;
                    existingEvent.VolunteersNeeded = newEvent.VolunteersNeeded;
                    existingEvent.EventName = newEvent.EventName;
                    existingEvent.Description = newEvent.Description;
                    existingEvent.IsActive = newEvent.IsActive;
                    existingEvent.Notes = newEvent.Notes;
                    existingEvent.Image = newEvent.Image;

                    result = 1;
                }
            }

            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves all events from the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectAllEvents Initial Creation.
        /// </summary>
        public List<EventVM> SelectAllEvents()
        {
            List<EventVM> events = new List<EventVM>();

            foreach (EventVM evt in _events)
            {
                events.Add(evt);
            }
            return events;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves only active events from the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectActiveEvents Initial Creation.
        /// </summary>
        public List<EventVM> SelectActiveEvents(bool IsActive = true)
        {
            List<EventVM> events = new List<EventVM>();

            foreach (EventVM evt in _events)
            {
                if (evt.IsActive == IsActive)
                {
                    events.Add(evt);
                }
            }
            return events;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method deactivates an event from the fake data
        ///          based on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        public int DeactivateEvent(int eventId)
        {
            int rows = 0;

            foreach (EventVM evt in _events)
            {
                if (evt.EventID == eventId && evt.IsActive)
                {
                    evt.IsActive = false;
                    rows = 1;
                    break;
                }
            }
            return rows;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method activates an event from the fake data
        ///          based on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        public int ReActivateEvent(int eventId)
        {
            int rows = 0;

            foreach (EventVM evt in _events)
            {
                if (evt.EventID == eventId && !evt.IsActive)
                {
                    evt.IsActive = true;
                    rows = 1;
                    break;
                }
            }
            return rows;
        }
    }
}

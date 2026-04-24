using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This class provides business logic for event creation,
    ///          and event update..
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/05/2026
    /// Changes: EventManager Initial Creation.
    /// </summary>
    public class EventManager : IEventManager
    {
        private IEventAccessor _eventAccessor;
        public EventManager()
        {
            _eventAccessor = new EventAccessor();
        }

        public EventManager(IEventAccessor eventAccessor)
        {
            _eventAccessor = eventAccessor;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method creates a new event object.
        /// Last updated by: Mohmed Ahmed 
        /// Last updated: 02/06/2026
        /// Changes: Make Discription required.
        /// </summary>
        public int AddEvent(Event newEvent)
        {
            if (newEvent == null)
                throw new ArgumentNullException(nameof(newEvent));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(newEvent.EventName))
                throw new ApplicationException("EventName cannot be empty.");

            if (string.IsNullOrWhiteSpace(newEvent.Location))
                throw new ApplicationException("Location cannot be empty.");

            if (string.IsNullOrWhiteSpace(newEvent.Description))
                throw new ApplicationException("Description cannot be empty.");

            if (newEvent.VolunteersRequested < 0 || newEvent.VolunteersNeeded < 0)
                throw new ApplicationException("Volunteer counts cannot be negative.");

            if (newEvent.EventDateTime < DateTime.Now.AddMinutes(-1))
                throw new ApplicationException("EventDateTime cannot be in the past.");

            int eventId = 0;

            try
            {
                eventId = _eventAccessor.InsertEvent(newEvent);

                if (eventId == 0)
                {
                    throw new ApplicationException("Insert failed, bad event data.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add event.", ex);
            }
            return eventId; 
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method updates a current event object data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: EditEvent Initial Creation.
        /// </summary>
        public bool EditEvent(Event newEvent, Event oldEvent)
        {
            bool result = false;

            try
            {
                result = (1 == _eventAccessor.UpdateEvent(newEvent, oldEvent));
                if (result == false)
                {
                    throw new ApplicationException(
                        "Update failed, bad data or data may already have been altered.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Event update failed.", ex);
            }
            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves all events.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetAllEvent Initial Creation.
        /// </summary>
        public List<EventVM> GetAllEvents()
        {
            try
            {
                return _eventAccessor.SelectAllEvents();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve events.", ex);
            }
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves only active events.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetActiveEvent Initial Creation.
        /// </summary>
        public List<EventVM> GetActiveEvents(bool IsActive = true)
        {
            try
            {
                return _eventAccessor.SelectActiveEvents(IsActive);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve active events.", ex);
            }
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method deactivates an active event object based 
        ///          on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        public bool DeactivateEvent(int eventId)
        {
            bool result = false;

            try
            {
                int rowsAffected = _eventAccessor.DeactivateEvent(eventId);
                result = (rowsAffected == 1);

                if (result == false)
                {
                    throw new ApplicationException(
                        "Event deactivation failed, event may not exist or already deactivated.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate event.", ex);
            }
            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method activates a deactivated event object based 
        ///          on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: ReactivateEvent Initial Creation.
        /// </summary>
        public bool ReactivateEvent(int eventId)
        {
            bool result = false;

            try
            {
                int rowsAffected = _eventAccessor.ReActivateEvent(eventId);
                result = (rowsAffected == 1);

                if (result == false)
                {
                    throw new ApplicationException(
                        "Event reactivation failed, event may not exist or already active.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate event.", ex);
            }
            return result;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This interface contains methods that define business logic operations
    ///          related to the event.
    /// Last updated by:
    /// Last updated: 
    /// Changes: IEventManager Initial Creation.
    /// </summary>
    public interface IEventManager
    {
        //<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method defines the creation of a new event.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AddEvent Initial Creation.
        /// </summary>
        int AddEvent(Event newEvent);
        //<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method defines the Updating of an event.
        /// Last updated by:
        /// Last updated: 
        /// Changes: EditEvent Initial Creation.
        /// </summary>
        bool EditEvent(Event newEvent, Event oldEvent);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the retrieval of all events objects.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetAllEvent Initial Creation.
        /// </summary>
        List <EventVM> GetAllEvents();
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the retrieval of only active events objects.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetActiveEvent Initial Creation.
        /// </summary>
        List <EventVM> GetActiveEvents(bool active = true);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the deactivation of an active event object based 
        ///          on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        bool DeactivateEvent(int eventId);
        //<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the Reactivation of deactived event object based 
        ///          on the provided ID.
        /// Last updated by:
        /// Last updated: 
        /// Changes: ReacrivateEvent Initial Creation.
        /// </summary>
        bool ReactivateEvent(int eventId);
    }
}

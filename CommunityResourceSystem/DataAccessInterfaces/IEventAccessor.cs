using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This interface contains methods for accessing event-related data.
    /// Last updated by:
    /// Last updated: 
    /// Changes: IEventAccessor Initial Creation.
    /// </summary>
    public interface IEventAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method defines the Creation of a new event object.
        /// Last updated by:
        /// Last updated: 
        /// Changes: InsertEvent Initial Creation.
        /// </summary>
        int InsertEvent(Event newEvent);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method defines the Updating of an event object.
        /// Last updated by:
        /// Last updated: 
        /// Changes: UpdateEvent Initial Creation.
        /// </summary>
        int UpdateEvent(Event newEvent, Event oldEvent);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the retrieving of all event objects.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectAllEvents Initial Creation.
        /// </summary>
        List<EventVM> SelectAllEvents();
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the retrieving of only active event objects.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectActiveEvents Initial Creation.
        /// </summary>
        List<EventVM> SelectActiveEvents(bool IsActive = true);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the deactivating of active event object.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        int DeactivateEvent(int eventId);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method defines the activating of deactived event object.
        /// Last updated by:
        /// Last updated: 
        /// Changes: ReActivateEvent Initial Creation.
        /// </summary>
        int ReActivateEvent(int eventId);
    }
}

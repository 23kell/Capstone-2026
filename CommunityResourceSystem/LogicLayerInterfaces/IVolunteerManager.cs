using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Manager interface for Volunteer data
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    public interface IVolunteerManager
    {
        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, throwing
        ///                     an ApplicationException if the user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        Volunteer GetVolunteerByUserID(string userID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Adds a Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool AddVolunteerRequest(Volunteer volunteer);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Gets the Volunteers
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Volunteer> GetAllVolunteerRequests();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Gets the Volunteers with View Models
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<VolunteerVM> GetAllVolunteerRequestVMs();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Edits the Volunteer Requests
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool EditVolunteerRequest(Volunteer oldVolunteer, Volunteer newVolunteer);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Deactivates the Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool DeactivateVolunteerRequest(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Reactivates the Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool ActivateVolunteerRequest(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Accepts the Volunteer Request
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool AcceptVolunteerRequest(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Denies the Volunteer Request
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        bool DenyVolunteerRequest(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Gets all the Groups
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Group> GetAllGroups();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			3/25/2026
        /// Summary:			Gets all the Statuses
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Status> GetAllStatuses();
    }
}

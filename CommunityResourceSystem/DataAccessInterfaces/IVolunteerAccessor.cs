using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Accessor interface for Volunteers
    /// Last Updated By:	Caspian Wilson
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Adding Extra Methods
    /// </summary>
    public interface IVolunteerAccessor
    {
        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, returning null
        ///                     if user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        Volunteer SelectVolunteerByUserID(string userId);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Inserts a Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        int InsertVolunteer(Volunteer volunteer);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Selects All Volunteers
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Volunteer> SelectAllVolunteers();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Selects All Volunteers with a View Model
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<VolunteerVM> SelectAllVolunteersVM();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Updates a Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        int UpdateVolunteer(Volunteer oldVolunteer, Volunteer newVolunteer);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Updates Volunteer Status
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        int UpdateVolunteerStatus(int volunteerID, string statusID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Deactivates a Volunteer
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        int DeactivateVolunteer(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Activates a Volunter
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        int ActivateVolunteer(int volunteerID);
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Selects All Groups
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Group> SelectAllGroups();
        /// <summary>
        /// Creator:			Caspian Wilson
        /// Created:			4/23/2026
        /// Summary:			Selects All Status
        /// Last Updated By:	Caspian Wilson
        /// Last Updated:		4/23/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        List<Status> SelectAllStatuses();
    }
}

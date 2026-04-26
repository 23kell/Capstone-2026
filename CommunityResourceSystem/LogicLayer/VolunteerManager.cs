using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Manager for Volunteer data
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    public class VolunteerManager : IVolunteerManager
    {
        IVolunteerAccessor _volunteerAccessor;
        IUserManager _userManager;

        public VolunteerManager()
        {
            _volunteerAccessor = new VolunteerAccessor();
            _userManager = new UserManager();
        }

        public VolunteerManager(IVolunteerAccessor volunteerAccessor)
        {
            _volunteerAccessor = volunteerAccessor;
            _userManager = new UserManager();
        }

        public VolunteerManager(IVolunteerAccessor volunteerAccessor, IUserManager userManager)
        {
            _volunteerAccessor = volunteerAccessor;
            _userManager = userManager;
        }


        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, throwing
        ///                     an ApplicationException if the user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        public Volunteer GetVolunteerByUserID(string userID)
        {
            Volunteer vt = null;

            try
            {
                vt = _volunteerAccessor.SelectVolunteerByUserID(userID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Unable to retrieve volunteer data", ex);
            }
            if (vt == null)
            {
                throw new AuthenticationException("User is not signed up as a volunteer");
            }

            return vt;
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Adds a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddVolunteerRequest(Volunteer volunteer)
        {
            try
            {
                return _volunteerAccessor.InsertVolunteer(volunteer) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Retrieves all volunteer requests
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Volunteer> GetAllVolunteerRequests()
        {
            try
            {
                return _volunteerAccessor.SelectAllVolunteers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve volunteer requests.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Retrieves all volunteer requests as ViewModels including User Emails
        /// </summary>
        public List<VolunteerVM> GetAllVolunteerRequestVMs()
        {
            try
            {
                var volunteers = _volunteerAccessor.SelectAllVolunteers();
                var users = _userManager.GetUsers();

                var vms = from v in volunteers
                          join u in users on v.UserID equals u.UserID
                          select new VolunteerVM
                          {
                              VolunteerID = v.VolunteerID,
                              UserID = v.UserID,
                              GroupID = v.GroupID,
                              Description = v.Description,
                              Active = v.Active,
                              StatusID = v.StatusID,
                              Website = v.Website,
                              WillingnessDescription = v.WillingnessDescription,
                              RequestsCompleted = v.RequestsCompleted,
                              RequestsInProgress = v.RequestsInProgress,
                              AvgRequestTime = v.AvgRequestTime,
                              SignedUp = v.SignedUp,
                              ReviewAvg = v.ReviewAvg,
                              VolunteerHourTrack = v.VolunteerHourTrack,
                              VolunteerHours = v.VolunteerHours,
                              Email = u.Email
                          };

                return vms.ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve volunteer request view models.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Edits a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditVolunteerRequest(Volunteer oldVolunteer, Volunteer newVolunteer)
        {
            try
            {
                return _volunteerAccessor.UpdateVolunteer(oldVolunteer, newVolunteer) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Deactivates a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateVolunteerRequest(int volunteerID)
        {
            try
            {
                return _volunteerAccessor.DeactivateVolunteer(volunteerID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not deactivate volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Activates a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ActivateVolunteerRequest(int volunteerID)
        {
            try
            {
                return _volunteerAccessor.ActivateVolunteer(volunteerID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not activate volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Accepts a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AcceptVolunteerRequest(int volunteerID)
        {
            try
            {
                return _volunteerAccessor.UpdateVolunteerStatus(volunteerID, "Approved") > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not accept volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Denies a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DenyVolunteerRequest(int volunteerID)
        {
            try
            {
                return _volunteerAccessor.UpdateVolunteerStatus(volunteerID, "Cancelled") > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not deny volunteer request.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Retrieves all groups
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Group> GetAllGroups()
        {
            try
            {
                return _volunteerAccessor.SelectAllGroups();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve groups.", ex);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Retrieves all statuses
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Status> GetAllStatuses()
        {
            try
            {
                return _volunteerAccessor.SelectAllStatuses();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve statuses.", ex);
            }
        }
    }
}

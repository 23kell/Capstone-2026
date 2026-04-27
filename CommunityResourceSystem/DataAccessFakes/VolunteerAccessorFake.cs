using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Accessor fake for Volunteers
    /// Last Updated By:	Cameron Bredberg
    /// Last Updated:		4/01/2026
    /// What Was Changed:	Added inactive volunteer, an active property,
    ///                     and a check if the volunteer is active
    ///                      before returning the volunteer
    /// </summary>
    public class VolunteerAccessorFake : IVolunteerAccessor
    {
        List<VolunteerVM> _volunteersVM;
        List<Group> _groups;
        List<Status> _statuses;
        List<Volunteer> _volunteers;

        public VolunteerAccessorFake()
        {
            _volunteers = new List<Volunteer>()
            {
                new Volunteer()
                {
                    VolunteerID = 0,
                    UserID = "First",
                    Active = true,
                },
                new Volunteer()
                {
                    VolunteerID = 1,
                    UserID = "Second",
                    Active = true,
                },
                new Volunteer()
                {
                    VolunteerID = 2,
                    UserID = "NotActive",
                    Active = false
                },
                new Volunteer() { VolunteerID = 100, UserID = "volunteer1@test.com", GroupID = 1, Description = "Experienced volunteer", Active = true, StatusID = "Approved", SignedUp = DateTime.Now.AddMonths(-2), RequestsCompleted = 5 },
                new Volunteer() { VolunteerID = 101, UserID = "volunteer2@test.com", GroupID = 2, Description = "New applicant", Active = true, StatusID = "Pending", SignedUp = DateTime.Now.AddDays(-10), RequestsCompleted = 0 },
                new Volunteer() { VolunteerID = 102, UserID = "volunteer3@test.com", GroupID = 1, Description = "Inactive volunteer", Active = false, StatusID = "Cancelled", SignedUp = DateTime.Now.AddMonths(-6), RequestsCompleted = 2 },
                new Volunteer() { VolunteerID = 103, UserID = "volunteer4@test.com", GroupID = 2, Description = "Busy volunteer", Active = true, StatusID = "InProgress", SignedUp = DateTime.Now.AddMonths(-1), RequestsCompleted = 10 }
            };

            _groups = new List<Group>()
            {
                new Group() { GroupID = 1, GroupName = "Admin Group", UserID = "admin@community.org" },
                new Group() { GroupID = 2, GroupName = "Volunteer Group", UserID = "coordinator@community.org" }
            };

            _statuses = new List<Status>()
            {
                new Status() { StatusID = "Pending", Description = "Awaiting review" },
                new Status() { StatusID = "InProgress", Description = "Application in progress" },
                new Status() { StatusID = "Approved", Description = "Request approved" },
                new Status() { StatusID = "Cancelled", Description = "Request rejected or cancelled" },
                new Status() { StatusID = "Completed", Description = "Request completed" }
            };
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Deactivates a volunteer in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateVolunteer(int volunteerID)
        {
            int result = 0;
            foreach (var v in _volunteers)
            {
                if (v.VolunteerID == volunteerID && v.Active)
                {
                    v.Active = false;
                    result = 1;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Activates a volunteer in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ActivateVolunteer(int volunteerID)
        {
            int result = 0;
            foreach (var v in _volunteers)
            {
                if (v.VolunteerID == volunteerID && !v.Active)
                {
                    v.Active = true;
                    result = 1;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Inserts a volunteer into the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertVolunteer(Volunteer volunteer)
        {
            int originalCount = _volunteers.Count;
            _volunteers.Add(volunteer);
            return _volunteers.Count - originalCount;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Returns all volunteers in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Volunteer> SelectAllVolunteers()
        {
            List<Volunteer> records = [.. _volunteers];
            return records;
        }

        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, returning null
        ///                     if user is not a volunteer
        /// Last Updated By:	Cameron Bredberg
        /// Last Updated:		3/28/2026
        /// What Was Changed:	Added check that the volunteer is active so it matches the stored procedure
        /// </summary>
        public Volunteer SelectVolunteerByUserID(string userId)
        {
            Volunteer vt = null;

            foreach (var volunteer in _volunteers)
            {
                if (volunteer.UserID == userId && volunteer.Active)
                {
                    vt = volunteer;
                    break;
                }
            }

            return vt;
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Updates a volunteer in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateVolunteer(Volunteer oldVolunteer, Volunteer newVolunteer)
        {
            int result = 0;
            for (int i = 0; i < _volunteers.Count; i++)
            {
                if (_volunteers[i].VolunteerID == oldVolunteer.VolunteerID)
                {
                    _volunteers[i] = newVolunteer;
                    result = 1;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026
        /// Summary: Updates a volunteer's status in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateVolunteerStatus(int volunteerID, string statusID)
        {
            int result = 0;
            foreach (var v in _volunteers)
            {
                if (v.VolunteerID == volunteerID)
                {
                    v.StatusID = statusID;
                    result = 1;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Returns all groups in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Group> SelectAllGroups()
        {
            List<Group> groups = [.. _groups];
            return groups;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Returns all statuses in the fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Status> SelectAllStatuses()
        {
            List<Status> status = [.. _statuses];
            return status;
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026
        /// Summary: Returns all volunteerVMs with a fake list
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<VolunteerVM> SelectAllVolunteersVM()
        {
            List<VolunteerVM> volunteerVM = [.. _volunteersVM];
            return volunteerVM;
        }

    }
}

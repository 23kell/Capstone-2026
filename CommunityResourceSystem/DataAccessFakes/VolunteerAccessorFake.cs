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
                }
            };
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
    }
}

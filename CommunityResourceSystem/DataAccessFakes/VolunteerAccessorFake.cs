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
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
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
                    UserID = "First"
                },
                new Volunteer()
                {
                    VolunteerID = 1,
                    UserID = "Second"
                }
            };
        }

        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, returning null
        ///                     if user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        public Volunteer SelectVolunteerByUserID(string userId)
        {
            Volunteer vt = null;

            foreach(var volunteer in _volunteers)
            {
                if(volunteer.UserID == userId)
                {
                    vt = volunteer;
                    break;
                }
            }

            return vt;
        }
    }
}

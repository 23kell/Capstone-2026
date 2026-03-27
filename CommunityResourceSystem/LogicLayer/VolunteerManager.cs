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
        public VolunteerManager()
        {
            _volunteerAccessor = new VolunteerAccessor();
        }

        public VolunteerManager(IVolunteerAccessor volunteerAccessor)
        {
            _volunteerAccessor = volunteerAccessor;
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
    }
}

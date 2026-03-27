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
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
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
    }
}

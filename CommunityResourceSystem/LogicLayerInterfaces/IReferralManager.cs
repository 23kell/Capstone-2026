using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Interface for the ReferralManager
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public interface IReferralManager
    {
        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Calls the accessor's method to add a Referral record
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">Referral object to add</param>
        /// <returns>The auto-incrementing id of the referral</returns>
        public int AddReferral(Referral referral);

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Calls the accessor's method to update a Referral record
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">Referral object to update to</param>
        /// <param name="id">The id of the referral to change</param>
        /// <returns>True if the update was successful, false otherwise</returns>
        public bool UpdateReferral(Referral referral, int id);
    }
}

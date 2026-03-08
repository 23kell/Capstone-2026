using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Interface for the ReferralAccessor
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public interface IReferralAccessor
    {
        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Creates an account by reading from a Referral object
        ///             and returns the id as an int
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object used to create a referral</param>
        /// <returns>The auto-incrementing id of the created referral</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int InsertReferral(Referral referral);

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Updates the chosen referral record based on the provided id value
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object that the chosen record will update to</param>
        /// <param name="id">The id of the record to update</param>
        /// <returns>The number of rows affected. Should typically be 1</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int UpdateReferral(Referral referral, int id);
    }
}

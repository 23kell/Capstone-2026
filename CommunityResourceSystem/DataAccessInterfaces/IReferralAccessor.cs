using DataDomain;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Interface for the ReferralAccessor
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added SelectReferralById and SelectReferralsByUser
    ///                   to support CRS-SYS-49 and CRS-SYS-56.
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

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves a single referral by its ReferralID.
        ///             Calls sp_select_referral_by_id.
        ///             Used by CRS-SYS-49 (View Referral Status and Details).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referralID">The ID of the referral to retrieve</param>
        /// <returns>The matching Referral, or null if not found</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public Referral SelectReferralById(int referralID);

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves all referrals created by a specific user.
        ///             Calls sp_select_referrals_by_user.
        ///             Used by CRS-SYS-56 (View All Assigned Referrals).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="userID">The UserID to retrieve referrals for</param>
        /// <returns>List of referrals for the user (empty list if none)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public List<Referral> SelectReferralsByUser(string userID);

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Retrieves every referral in the database, newest first.
        ///             Calls sp_select_all_referrals. Used by the "Source
        ///             Referral" linking dropdown on the Create Case form
        ///             (CRS-SYS-55). Status-based filtering is applied
        ///             client-side in the presentation layer so one call
        ///             covers the All / Active / Submitted filter views.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>List of all referrals (empty list if none)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public List<Referral> SelectAllReferrals();
    }
}
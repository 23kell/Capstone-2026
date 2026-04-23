using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Interface for the ReferralManager
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added GetReferralById (CRS-SYS-49) and
    ///                   GetReferralsByUser (CRS-SYS-56).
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

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves a single referral by its ReferralID.
        ///             Used by CRS-SYS-49 (View Referral Status and Details).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referralID">The ReferralID to retrieve</param>
        /// <returns>The matching Referral domain object</returns>
        /// <exception cref="System.ArgumentException">referralID is invalid</exception>
        /// <exception cref="System.InvalidOperationException">Referral not found</exception>
        public Referral GetReferralById(int referralID);

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves all referrals created by a specific user, newest first.
        ///             Used by CRS-SYS-56 (View All Assigned Referrals).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="userID">The UserID to retrieve referrals for</param>
        /// <returns>List of referrals (empty list if none)</returns>
        /// <exception cref="System.ArgumentException">userID is null or empty</exception>
        public List<Referral> GetReferralsByUser(string userID);

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Retrieves every referral in the database, newest first.
        ///             Used by CRS-SYS-55 to populate the "Source Referral"
        ///             linking dropdown on the Create Case form.
        ///             Status-based filtering (All / Active / Submitted-only)
        ///             is applied client-side in WPF and web so this single
        ///             call handles all three filter views.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>List of all referrals (empty list if none)</returns>
        public List<Referral> GetAllReferrals();
    }
}
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Handles the logic for dealing with Referral objects
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added GetReferralById (CRS-SYS-49) and
    ///                   GetReferralsByUser (CRS-SYS-56).
    /// </summary>
    public class ReferralManager : IReferralManager
    {
        IReferralAccessor _referralAccessor;

        public ReferralManager()
        {
            _referralAccessor = new ReferralAccessor();
        }

        public ReferralManager(IReferralAccessor referralAccessor)
        {
            _referralAccessor = referralAccessor;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Adds a new referral record.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public int AddReferral(Referral referral)
        {
            int id = 0;
            try
            {
                id = _referralAccessor.InsertReferral(referral);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error while creating referral", ex);
            }
            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Updates an existing referral record by ID.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public bool UpdateReferral(Referral referral, int id)
        {
            bool result = false;
            try
            {
                result = 1 == _referralAccessor.UpdateReferral(referral, id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error while updating referral", ex);
            }
            return result;
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves a single referral by its ReferralID.
        ///             Throws InvalidOperationException if no record is found.
        ///             Used by CRS-SYS-49 (View Referral Status and Details).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public Referral GetReferralById(int referralID)
        {
            if (referralID < 0)
                throw new ArgumentException(
                    "ReferralID must be a non-negative integer.",
                    nameof(referralID));

            Referral referral;
            try
            {
                referral = _referralAccessor.SelectReferralById(referralID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error retrieving referral details.", ex);
            }

            if (referral == null)
                throw new InvalidOperationException(
                    $"Referral with ID {referralID} was not found.");

            return referral;
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves all referrals for a given UserID, newest first.
        ///             Returns an empty list if the user has no referrals.
        ///             Used by CRS-SYS-56 (View All Assigned Referrals).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> GetReferralsByUser(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.",
                    nameof(userID));

            try
            {
                return _referralAccessor.SelectReferralsByUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error retrieving referrals for user.", ex);
            }
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Retrieves every referral in the database, newest first.
        ///             Returns an empty list if no referrals exist. Used by
        ///             CRS-SYS-55 to populate the "Source Referral" linking
        ///             dropdown on the Create Case form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> GetAllReferrals()
        {
            try
            {
                return _referralAccessor.SelectAllReferrals();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error retrieving referrals.", ex);
            }
        }
    }
}
using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Class for mocking a database connection for testing
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added SelectReferralById (CRS-SYS-49) and
    ///                   SelectReferralsByUser (CRS-SYS-56).
    /// </summary>
    public class ReferralAccessorFake : IReferralAccessor
    {
        public List<Referral> _referrals;

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Default constructor — seeds one referral for existing tests.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Added two more seed referrals to support
        ///                   SelectReferralsByUser tests (CRS-SYS-56).
        /// </summary>
        public ReferralAccessorFake()
        {
            _referrals = new List<Referral>();

            // Seed record 0 — existing test data (Celeste)
            _referrals.Add(new Referral()
            {
                ReferralID = 0,
                UserID = "11111111-1111-1111-1111-111111111111",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                Title = "Housing Assistance",
                Description = "Client needs emergency housing support.",
                Status = "Submitted",
                Priority = "High",
                ReferredGivenName = "Jane",
                ReferredFamilyName = "Smith",
                ReferredEmail = "jane.smith@example.com",
                ReferredPhone = "",
                PreferredContactMethod = "email",
                Considerations = "",
                IsVeteran = false,
                HasDisability = false,
                IsSenior = false
            });

            // Seed record 1 — same user, different referral (for list tests)
            _referrals.Add(new Referral()
            {
                ReferralID = 1,
                UserID = "11111111-1111-1111-1111-111111111111",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                Title = "Food Assistance",
                Description = "Client needs food pantry access.",
                Status = "Assigned",
                Priority = "Normal",
                ReferredGivenName = "Bob",
                ReferredFamilyName = "Jones",
                ReferredEmail = "",
                ReferredPhone = "3195550101",
                PreferredContactMethod = "phone",
                Considerations = "",
                IsVeteran = true,
                HasDisability = false,
                IsSenior = true
            });

            // Seed record 2 — different user (to confirm UserID filtering)
            _referrals.Add(new Referral()
            {
                ReferralID = 2,
                UserID = "22222222-2222-2222-2222-222222222222",
                ProviderID = "56565656-5656-5656-5656-565656565656",
                Title = "Legal Aid Request",
                Description = "Client needs free legal consultation.",
                Status = "In Progress",
                Priority = "Urgent",
                ReferredGivenName = "Alice",
                ReferredFamilyName = "Brown",
                ReferredEmail = "alice.brown@example.com",
                ReferredPhone = "",
                PreferredContactMethod = "email",
                Considerations = "Senior citizen with mobility issues.",
                IsVeteran = false,
                HasDisability = true,
                IsSenior = true
            });
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Mocks the db behavior for inserting a referral.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public int InsertReferral(Referral referral)
        {
            int id = _referrals.Count;
            referral.ReferralID = id;
            _referrals.Add(referral);
            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Mocks updating a referral by ID.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public int UpdateReferral(Referral referral, int id)
        {
            var existing = _referrals.FirstOrDefault(r => r.ReferralID == id);
            if (existing == null) return 0;

            existing.UserID = referral.UserID;
            existing.ProviderID = referral.ProviderID;
            existing.Title = referral.Title;
            existing.Description = referral.Description;
            existing.Priority = referral.Priority;
            existing.ReferredGivenName = referral.ReferredGivenName;
            existing.ReferredFamilyName = referral.ReferredFamilyName;
            existing.ReferredEmail = referral.ReferredEmail;
            existing.ReferredPhone = referral.ReferredPhone;
            existing.PreferredContactMethod = referral.PreferredContactMethod;
            existing.Considerations = referral.Considerations;
            existing.IsVeteran = referral.IsVeteran;
            existing.HasDisability = referral.HasDisability;
            existing.IsSenior = referral.IsSenior;
            return 1;
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Mocks retrieving a single referral by ReferralID.
        ///             Returns null if not found (mirrors real accessor behaviour).
        ///             Used by CRS-SYS-49 tests.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public Referral SelectReferralById(int referralID)
        {
            return _referrals.FirstOrDefault(r => r.ReferralID == referralID);
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Mocks retrieving all referrals for a given UserID,
        ///             newest first (descending ReferralID).
        ///             Used by CRS-SYS-56 tests.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> SelectReferralsByUser(string userID)
        {
            return _referrals
                .Where(r => r.UserID == userID)
                .OrderByDescending(r => r.ReferralID)
                .ToList();
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Mocks retrieving every referral in the database,
        ///             newest first. Used by CRS-SYS-55 tests for the
        ///             Source Referral linking dropdown on Create Case.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> SelectAllReferrals()
        {
            return _referrals
                .OrderByDescending(r => r.ReferralID)
                .ToList();
        }
    }
}
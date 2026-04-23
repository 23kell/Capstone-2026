using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Unit tests for ReferralManager.GetReferralById and
    ///          GetReferralsByUser backing:
    ///          CRS-SYS-49: View Referral Status and Details (Recipient)
    ///          CRS-SYS-54: Access History of All Referrals Made (Recipient)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Re-attributed the GetReferralsByUser test group from
    ///                   CRS-SYS-56 (Employee: View All Assigned Referrals)
    ///                   to CRS-SYS-54 (Recipient: Access History of All
    ///                   Referrals Made). The method under test filters by
    ///                   submitting UserID, so the test semantics are
    ///                   Recipient-actor history. Test assertions, arrange/
    ///                   act logic, and method signatures unchanged.
    /// </summary>
    [TestClass]
    public sealed class ReferralDetailManagerTests
    {
        private IReferralManager _manager;
        private ReferralAccessorFake _accessorFake;

        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new ReferralAccessorFake();
            _manager = new ReferralManager(_accessorFake);
        }

        // ========================================
        // CRS-SYS-49: VIEW REFERRAL STATUS & DETAIL (Recipient)
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralById returns the correct referral for a valid ID.
        ///          Maps to CRS-SYS-49 Normal Flow step 7.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetReferralById_ReturnsCorrectReferral()
        {
            // Arrange
            int targetID = 0;

            // Act
            var result = _manager.GetReferralById(targetID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(targetID, result.ReferralID);
            Assert.AreEqual("Housing Assistance", result.Title);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralById returns referral with all fields populated.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetReferralById_ReturnsAllFields()
        {
            // Act
            var result = _manager.GetReferralById(0);

            // Assert — spot-check key fields from the data dictionary
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.UserID));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.ProviderID));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.Title));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.Status));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.Priority));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.ReferredGivenName));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.ReferredFamilyName));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralById throws InvalidOperationException for
        ///          a non-existent ID.
        ///          Maps to CRS-SYS-49 Alternative Flow: referral not available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestGetReferralById_ThrowsOnNonExistentId()
        {
            _manager.GetReferralById(9999);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralById throws ArgumentException for a negative ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetReferralById_ThrowsOnNegativeId()
        {
            _manager.GetReferralById(-1);
        }

        // ========================================
        // CRS-SYS-54: ACCESS HISTORY OF ALL REFERRALS MADE (Recipient)
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralsByUser returns referrals for a valid UserID.
        ///          Maps to CRS-SYS-54 Normal Flow: a civilian sees a
        ///          chronological history of every referral they submitted.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed test header from CRS-SYS-56
        ///                   (Employee) to CRS-SYS-54 (Recipient). Test
        ///                   arrange/act/assert unchanged.
        /// </summary>
        [TestMethod]
        public void TestGetReferralsByUser_ReturnsReferralsForValidUser()
        {
            // Arrange — user 1 has 2 referrals in the fake
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetReferralsByUser(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count,
                "User 1 should have exactly 2 referrals in fake data");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralsByUser only returns referrals belonging to
        ///          the requested user — not other users' referrals.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed from CRS-SYS-56 to CRS-SYS-54.
        /// </summary>
        [TestMethod]
        public void TestGetReferralsByUser_ReturnsOnlyRequestedUsersReferrals()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetReferralsByUser(userID);

            // Assert
            Assert.IsTrue(result.All(r => r.UserID == userID),
                "All returned referrals must belong to the requested user");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralsByUser returns referrals in descending order
        ///          (newest first) to match the SP's ORDER BY ReferralID DESC.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed from CRS-SYS-56 to CRS-SYS-54.
        /// </summary>
        [TestMethod]
        public void TestGetReferralsByUser_ReturnsNewestFirst()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetReferralsByUser(userID);

            // Assert — IDs should be descending
            for (int i = 0; i < result.Count - 1; i++)
                Assert.IsTrue(result[i].ReferralID >= result[i + 1].ReferralID,
                    "Referrals should be ordered newest first");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralsByUser returns empty list for a user with no referrals.
        ///          Maps to CRS-SYS-54 Alternative Flow: no history yet.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed from CRS-SYS-56 to CRS-SYS-54.
        /// </summary>
        [TestMethod]
        public void TestGetReferralsByUser_ReturnsEmptyListForUserWithNoReferrals()
        {
            // Arrange — this UserID has no referrals in the fake
            string userID = "99999999-9999-9999-9999-999999999999";

            // Act
            var result = _manager.GetReferralsByUser(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetReferralsByUser throws ArgumentException for null UserID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed from CRS-SYS-56 to CRS-SYS-54.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetReferralsByUser_ThrowsOnNullUserId()
        {
            _manager.GetReferralsByUser(null);
        }
    }
}

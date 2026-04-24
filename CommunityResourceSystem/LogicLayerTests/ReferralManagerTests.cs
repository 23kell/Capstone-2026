using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Contains tests for the ReferralManager
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    [TestClass]
    public sealed class ReferralManagerTests
    {
        private IReferralManager _referralManager;

        [TestInitialize]
        public void TestSetup()
        {
            _referralManager = new ReferralManager(new ReferralAccessorFake());
        }

        [TestMethod]
        public void TestAddReferralReturnsCorrectID()
        {
            Referral input = new Referral();
            int expected = new ReferralAccessorFake()._referrals.Count;
            int actual = _referralManager.AddReferral(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestUpdateReferralReturnsTrueWhenGivenValidID()
        {
            Referral input = new Referral();
            int id = new ReferralAccessorFake()._referrals.Count - 1;
            bool expected = true;
            bool actual = _referralManager.UpdateReferral(input, id);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestUpdateReferralReturnsFalseWhenGivenInvalidID()
        {
            Referral input = new Referral();
            int id = -1;
            bool expected = false;
            bool actual = _referralManager.UpdateReferral(input, id);
            Assert.AreEqual(expected, actual);
        }/// <summary>
         /// Creator:    Edward McKeown
         /// Created:    04/19/2026
         /// Summary:    Verifies GetAllReferrals returns every referral seeded
         ///             in the ReferralAccessorFake, used by CRS-SYS-55 to
         ///             populate the Source Referral linking dropdown on
         ///             Create Case.
         /// Last Updated By: Edward McKeown
         /// Last Updated: 04/19/2026
         /// What Was Changed: Initial creation
         /// </summary>
        [TestMethod]
        public void TestGetAllReferralsReturnsAllSeededReferrals()
        {
            int expected = new ReferralAccessorFake()._referrals.Count;
            List<Referral> actual = _referralManager.GetAllReferrals();
            Assert.AreEqual(expected, actual.Count);
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Verifies GetAllReferrals orders results by ReferralID
        ///             descending (newest first), matching the production
        ///             stored procedure's ORDER BY clause.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetAllReferralsReturnsNewestFirst()
        {
            List<Referral> actual = _referralManager.GetAllReferrals();
            if (actual.Count < 2) return; // not enough data to test ordering

            for (int i = 0; i < actual.Count - 1; i++)
            {
                Assert.IsTrue(
                    actual[i].ReferralID >= actual[i + 1].ReferralID,
                    $"Expected descending ReferralID order at position {i}.");
            }
        }
    }
}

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
        }
    }
}

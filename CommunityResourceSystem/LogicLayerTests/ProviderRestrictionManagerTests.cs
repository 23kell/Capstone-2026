using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    [TestClass]
    public sealed class ProviderRestrictionManagerTests
    {
        IProviderRestrictionManager _providerRestrictionManager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _providerRestrictionManager = new ProviderRestrictionManager(new ProviderRestrictionAccessorFake());
        }

        [TestMethod]
        public void GetAllProviderRestrictionsByActiveReturnsAllProviderRestrictions()
        {
            List<ProviderRestrictionVM> providerRestrictions = null;

            providerRestrictions = _providerRestrictionManager.GetAllProviderRestrictionsByActive("1", true);

            Assert.IsNotNull(providerRestrictions);
        }

        [TestMethod]
        public void GetAProviderRestrictionByIDReturnsCorrectProviderRestriction()
        {
            int actualID = 0;
            const int expectedID = 1;
            const int restrictionID = 1;

            actualID = _providerRestrictionManager.GetAProviderRestrictionByID(restrictionID).RestrictionID;

            Assert.AreEqual(expectedID, actualID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetAProviderRestrictionByIDTHrowsExceptionIfRecordDoesNotExist()
        {
            int actualID = 0;
            const int expectedID = 1;
            const int restrictionID = 4;

            actualID = _providerRestrictionManager.GetAProviderRestrictionByID(restrictionID).RestrictionID;
        }

        [TestMethod]
        public void GetAListOfProviderRestrictionsByUserIDReturnsList()
        {
            string UserID = "1";
            const int expectedCount = 1;
            int actualCount = 0;

            actualCount = _providerRestrictionManager.GetAllProviderRestrictionsByUserID(UserID).Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod]
        public void CreateProviderRestrictionSucceedsWithAllFields()
        {
            int actualID = 0;
            const int expectedID = 3;
            ProviderRestriction newRestriction = new ProviderRestriction()
            {
                RestrictionID = 3,
                ProviderID = "1",
                UserID = "1",
                AdditionalNotes = "None",
                RestrictionDuration = DateTime.Today,
                RestrictionReason = "None",
                RestrictionType = "None",

            };

            actualID = _providerRestrictionManager.AddProviderRestriction(newRestriction);

            Assert.AreEqual(expectedID, actualID);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateProviderFailsWithNullUserID()
        {
            int actualID = 0;
            const int expectedID = 3;
            ProviderRestriction newRestriction = new ProviderRestriction();

            actualID = _providerRestrictionManager.AddProviderRestriction(newRestriction);
        }

        [TestMethod]
        public void GetRestrictionTypesSuceeds()
        {
            int actualCount = 0;
            const int expectedCount = 2;

            actualCount = _providerRestrictionManager.GetProviderRestrictionTypes().Count;

            Assert.AreEqual(expectedCount,actualCount);
        }

        [TestMethod]
        public void ModifyRestrictionSuceedsWithAllCorrectFields()
        {
            int actualCount = 0;
            const int expectedCount = 1;
            ProviderRestriction newRestriction = new ProviderRestriction() {
                RestrictionID = 1,
                RestrictionType = "Complete",
                RestrictionReason = "None",
                RestrictionDuration = DateTime.Now,
                AdditionalNotes = "None"
            };

            actualCount = _providerRestrictionManager.ModifyProviderRestriction(newRestriction);

            Assert.AreEqual(expectedCount,actualCount);
        }

        [TestMethod]
        [ExpectedException (typeof(ApplicationException))]
        public void ModifyRestrictionThrowsExceptionIfNoRestrictionExists()
        {
            int actualCount = 0;
            const int expectedCount = 1;
            ProviderRestriction newRestriction = new ProviderRestriction()
            {
                RestrictionID = 10,
                RestrictionType = "Complete",
                RestrictionReason = "None",
                RestrictionDuration = DateTime.Now,
                AdditionalNotes = "None"
            };

            actualCount = _providerRestrictionManager.ModifyProviderRestriction(newRestriction);
        }

        [TestMethod]
        public void DeactivateProviderRestrictionSucceedsWithCorrectID()
        {
            bool actualResult = false;
            const int restrictionID = 1;

            actualResult = _providerRestrictionManager.DeactivateProviderRestriction(restrictionID);

            Assert.IsTrue(actualResult);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void DeactivateProviderRestrictionThrowsIfNoRecordExists()
        {
            bool actualResult = false;
            const int restrictionID = 10;

            actualResult = _providerRestrictionManager.DeactivateProviderRestriction(restrictionID);

        }

        [TestMethod]
        public void GetFilteredListOfRestrictionsReturnsFilteredList()
        {
            int actualCount = 0;
            const int expectedCount = 1;
            string filter = "None";

            actualCount = _providerRestrictionManager.GetFilteredListOfProviderRestrictionVMs(null, filter, null, null, null).Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod]
        public void GetListOfExpiredRestrictionsSucceeds()
        {
            int actualCount = 0;
            int expectedCount = 1;

            actualCount = _providerRestrictionManager.GetExpiredProviderRestrictions().Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod]
        public void ReactivateProviderRestrictionSucceedsWithCorrectID()
        {
            bool actualResult = false;
            const int restrictionID = 1;

            actualResult = _providerRestrictionManager.ReactivateProviderRestriction(restrictionID);

            Assert.IsTrue(actualResult);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void ReactivateProviderRestrictionThrowsIfNoRecordExists()
        {
            bool actualResult = false;
            const int restrictionID = 10;

            actualResult = _providerRestrictionManager.ReactivateProviderRestriction(restrictionID);

        }
    }
}

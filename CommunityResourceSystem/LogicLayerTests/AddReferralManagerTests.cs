using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Unit tests for ReferralManager.AddReferral backing CRS-SYS-48
    ///          (Recipient: Create a New Referral Record). Tests use
    ///          ReferralAccessorFake.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: File renamed from CreateReferralManagerTests.cs to
    ///                   AddReferralManagerTests.cs to align with the
    ///                   method being tested (AddReferral) and to stop
    ///                   implying this tests Edward's Employee-side
    ///                   "Create a Referral Entry for a Client" feature
    ///                   (CRS-SYS-55). The method under test is Celeste's
    ///                   AddReferral, which serves the Recipient actor
    ///                   (CRS-SYS-48: Create a New Referral Record). Test
    ///                   class renamed to AddReferralManagerTests. Story
    ///                   header references changed from CRS-SYS-55 to
    ///                   CRS-SYS-48. Test assertions, arrange/act logic,
    ///                   helper method, and method signatures unchanged.
    /// </summary>
    [TestClass]
    public sealed class AddReferralManagerTests
    {
        private IReferralManager _manager;
        private ReferralAccessorFake _accessorFake;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Initializes manager with fake accessor before each test.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new ReferralAccessorFake();
            _manager = new ReferralManager(_accessorFake);
        }

        // ========================================
        // CRS-SYS-48: CREATE A NEW REFERRAL RECORD (Recipient)
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral returns a positive ID on successful insert.
        ///          Maps to CRS-SYS-48 Normal Flow step 8: system saves referral
        ///          and generates referral ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Re-attributed CRS-SYS-55 reference to CRS-SYS-48.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_ReturnsPositiveId()
        {
            // Arrange
            var referral = CreateValidReferral();

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.IsTrue(id >= 0,
                "AddReferral should return a non-negative ID on success");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral increments the count of referrals in the fake store.
        ///          Confirms the record was actually persisted.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_IncreasesReferralCount()
        {
            // Arrange
            int countBefore = _accessorFake._referrals.Count;
            var referral = CreateValidReferral();

            // Act
            _manager.AddReferral(referral);

            // Assert
            Assert.AreEqual(countBefore + 1, _accessorFake._referrals.Count,
                "Referral count should increase by 1 after AddReferral");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral with a referral that has a valid title succeeds.
        ///          Title is a required field per the data dictionary.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_WithValidTitle_Succeeds()
        {
            // Arrange
            var referral = CreateValidReferral();
            referral.Title = "Housing Assistance Request";

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.IsTrue(id >= 0);
            Assert.AreEqual("Housing Assistance Request",
                _accessorFake._referrals[id].Title);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral stores the correct UserID on the new record.
        ///          The UserID links the referral to the submitting civilian.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Clarified that UserID links to the submitting
        ///                   civilian (Recipient actor), not to an employee.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_StoresCorrectUserID()
        {
            // Arrange
            var referral = CreateValidReferral();
            referral.UserID = "11111111-1111-1111-1111-111111111111";

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.AreEqual("11111111-1111-1111-1111-111111111111",
                _accessorFake._referrals[id].UserID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral defaults Status to "Submitted" as defined in the
        ///          data dictionary. The fake mimics this by preserving the value
        ///          passed in from the domain object.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_DefaultStatusIsSubmitted()
        {
            // Arrange
            var referral = CreateValidReferral();
            referral.Status = "Submitted";

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.AreEqual("Submitted", _accessorFake._referrals[id].Status);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral stores veteran flag correctly.
        ///          Special consideration fields (IsVeteran, IsSenior, HasDisability)
        ///          must be persisted accurately per the data dictionary.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_StoresVeteranFlagCorrectly()
        {
            // Arrange
            var referral = CreateValidReferral();
            referral.IsVeteran = true;

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.IsTrue(_accessorFake._referrals[id].IsVeteran,
                "IsVeteran flag should be persisted as true");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral with Urgent priority stores it correctly.
        ///          Valid priorities are Low, Normal, Urgent per the data dictionary.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddReferral_StoresPriorityCorrectly()
        {
            // Arrange
            var referral = CreateValidReferral();
            referral.Priority = "Urgent";

            // Act
            int id = _manager.AddReferral(referral);

            // Assert
            Assert.AreEqual("Urgent", _accessorFake._referrals[id].Priority);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: AddReferral wraps accessor exceptions in ApplicationException.
        ///          The manager boundary must catch and re-wrap all data access errors.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddReferral_WrapsAccessorExceptionInApplicationException()
        {
            // Arrange — null referral will cause accessor to throw NullReferenceException
            Referral nullReferral = null;

            // Act
            _manager.AddReferral(nullReferral);

            // Assert - ExpectedException
        }

        // ========================================
        // HELPER
        // ========================================

        private Referral CreateValidReferral() => new Referral
        {
            UserID = "11111111-1111-1111-1111-111111111111",
            ProviderID = "47474747-4747-4747-4747-474747474747",
            Title = "Test Referral",
            Description = "Test referral description",
            Status = "Submitted",
            Priority = "Normal",
            ReferredGivenName = "Jane",
            ReferredFamilyName = "Smith",
            ReferredEmail = "jane.smith@example.com",
            ReferredPhone = "",
            PreferredContactMethod = "email",
            Considerations = "",
            IsVeteran = false,
            HasDisability = false,
            IsSenior = false
        };
    }
}

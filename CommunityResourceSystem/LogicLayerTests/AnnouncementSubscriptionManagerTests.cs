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
    /// Summary: Unit tests for AnnouncementSubscriptionManager.
    ///          CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class AnnouncementSubscriptionManagerTests
    {
        private IAnnouncementSubscriptionManager _manager;
        private AnnouncementSubscriptionAccessorFake _fake;

        private const string User1 = "11111111-1111-1111-1111-111111111111";
        private const string User2 = "22222222-2222-2222-2222-222222222222";
        private const string NewUser = "99999999-9999-9999-9999-999999999999";

        [TestInitialize]
        public void TestSetup()
        {
            _fake = new AnnouncementSubscriptionAccessorFake();
            _manager = new AnnouncementSubscriptionManager(_fake);
        }

        // ── Subscribe ─────────────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribe returns true on successful new subscription.
        ///          Maps to CRS-SR-42 Normal Flow step 3.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestSubscribe_ReturnsTrue_OnSuccess()
        {
            // Act
            bool result = _manager.Subscribe(NewUser, "Kirkwood Campus");

            // Assert
            Assert.IsTrue(result, "Subscribe should return true on success");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribe persists the new subscription to the store.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestSubscribe_IncreasesSubscriptionCount()
        {
            // Arrange
            int before = _manager.GetSubscriptionsByUser(User1).Count;

            // Act
            _manager.Subscribe(User1, "Bobs Class");

            // Assert
            int after = _manager.GetSubscriptionsByUser(User1).Count;
            Assert.AreEqual(before + 1, after,
                "Subscription count should increase by 1");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribe throws ArgumentException for null UserID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSubscribe_ThrowsOnNullUserID()
        {
            _manager.Subscribe(null, "All Students");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribe throws ArgumentException for null GroupsName.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestSubscribe_ThrowsOnNullAddresses()
        {
            _manager.Subscribe(User1, null);
        }

        // ── Unsubscribe ───────────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Unsubscribe returns true when subscription exists.
        ///          Maps to CRS-SR-42 Alternative Flow: recipient changes preferences.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestUnsubscribe_ReturnsTrue_OnSuccess()
        {
            // Act
            bool result = _manager.Unsubscribe(User1, "Iowa City Group 1");

            // Assert
            Assert.IsTrue(result, "Unsubscribe should return true when subscription found");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Unsubscribe removes the subscription from the active list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestUnsubscribe_RemovesFromActiveList()
        {
            // Arrange — User1 is subscribed to Iowa City Group 1
            int before = _manager.GetSubscriptionsByUser(User1).Count;

            // Act
            _manager.Unsubscribe(User1, "Iowa City Group 1");

            // Assert
            int after = _manager.GetSubscriptionsByUser(User1).Count;
            Assert.AreEqual(before - 1, after,
                "Active subscription count should decrease by 1 after unsubscribe");
        }

        // ── GetSubscriptionsByUser ────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetSubscriptionsByUser returns correct subscriptions for User1.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSubscriptionsByUser_ReturnsCorrectCount()
        {
            // Arrange — User1 has 2 active subscriptions in fake
            int expected = 2;

            // Act
            var result = _manager.GetSubscriptionsByUser(User1);

            // Assert
            Assert.AreEqual(expected, result.Count,
                "User1 should have 2 active subscriptions in fake data");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetSubscriptionsByUser returns empty list for user with none.
        ///          Maps to CRS-SR-42 Normal Flow step 2: no existing preferences.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSubscriptionsByUser_ReturnsEmptyForNewUser()
        {
            // Act
            var result = _manager.GetSubscriptionsByUser(NewUser);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count,
                "New user should have no subscriptions");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetSubscriptionsByUser throws ArgumentException for null UserID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetSubscriptionsByUser_ThrowsOnNullUserID()
        {
            _manager.GetSubscriptionsByUser(null);
        }

        // ── GetAvailableGroups ────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAvailableGroups returns a non-empty list.
        ///          Used to populate the group selection on the subscription page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAvailableGroups_ReturnsNonEmptyList()
        {
            // Act
            var result = _manager.GetAvailableGroups();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0,
                "Should return available announcement groups");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAvailableGroups returns groups in alphabetical order.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAvailableGroups_ReturnsAlphabeticalOrder()
        {
            // Act
            var result = _manager.GetAvailableGroups();

            // Assert
            for (int i = 0; i < result.Count - 1; i++)
                Assert.IsTrue(
                    string.Compare(result[i], result[i + 1],
                        StringComparison.OrdinalIgnoreCase) <= 0,
                    "Groups should be in alphabetical order");
        }
    }
}
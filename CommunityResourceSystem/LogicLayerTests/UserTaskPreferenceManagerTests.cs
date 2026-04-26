using System;
using System.Collections.Generic;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Unit tests for UserTaskPreferenceManager covering GetPreferences,
    ///          SavePreferences, and GetTasksByPreferences.
    ///          Implements CRS-VT-86 (Set Preferred Types of Tasks).
    ///          All tests use UserTaskPreferenceAccessorFake to avoid database dependencies.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public class UserTaskPreferenceManagerTests
    {
        private UserTaskPreferenceManager _manager = null!;

        [TestInitialize]
        public void Setup()
        {
            _manager = new UserTaskPreferenceManager(new UserTaskPreferenceAccessorFake());
        }

        // ── GetPreferences ──────────────────────────────────────────────────

        [TestMethod]
        public void GetPreferences_ReturnsExistingPreferences()
        {
            List<UserTaskPreference> prefs = _manager.GetPreferences("volunteer1");

            // Fake seeds one preference for "volunteer1".
            Assert.AreEqual(1, prefs.Count);
            Assert.AreEqual("Food Distribution", prefs[0].TaskType);
        }

        [TestMethod]
        public void GetPreferences_ReturnsEmptyForUserWithNoPreferences()
        {
            List<UserTaskPreference> prefs = _manager.GetPreferences("unknownUser");

            Assert.AreEqual(0, prefs.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetPreferences_ThrowsOnEmptyUserID()
        {
            _manager.GetPreferences("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetPreferences_ThrowsOnWhiteSpaceUserID()
        {
            _manager.GetPreferences("   ");
        }

        // ── SavePreferences ─────────────────────────────────────────────────

        [TestMethod]
        public void SavePreferences_ReturnsTrueOnValidInput()
        {
            bool result = _manager.SavePreferences("volunteer1", new List<string> { "Administrative" });

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void SavePreferences_ReplacesExistingPreferences()
        {
            _manager.SavePreferences("volunteer1", new List<string> { "Administrative", "Cleanup" });

            List<UserTaskPreference> prefs = _manager.GetPreferences("volunteer1");

            Assert.AreEqual(2, prefs.Count);
            Assert.IsFalse(prefs.Exists(p => p.TaskType == "Food Distribution"),
                "Old preference should have been removed by replace strategy.");
        }

        [TestMethod]
        public void SavePreferences_ClearsPreferencesWhenEmptyListPassed()
        {
            _manager.SavePreferences("volunteer1", new List<string>());

            List<UserTaskPreference> prefs = _manager.GetPreferences("volunteer1");

            Assert.AreEqual(0, prefs.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SavePreferences_ThrowsOnEmptyUserID()
        {
            _manager.SavePreferences("", new List<string> { "Administrative" });
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SavePreferences_ThrowsOnNullList()
        {
            _manager.SavePreferences("volunteer1", null!);
        }

        // ── GetTasksByPreferences ───────────────────────────────────────────

        [TestMethod]
        public void GetTasksByPreferences_ReturnsTasksMatchingUserPreferences()
        {
            // volunteer1 has "Food Distribution" seeded in the fake.
            List<VolunteerOpportunity> tasks = _manager.GetTasksByPreferences("volunteer1");

            Assert.IsTrue(tasks.Count > 0);
            foreach (var task in tasks)
                Assert.AreEqual("Food Distribution", task.TaskType);
        }

        [TestMethod]
        public void GetTasksByPreferences_ReturnsEmptyWhenUserHasNoPreferences()
        {
            List<VolunteerOpportunity> tasks = _manager.GetTasksByPreferences("noPrefsUser");

            Assert.AreEqual(0, tasks.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetTasksByPreferences_ThrowsOnEmptyUserID()
        {
            _manager.GetTasksByPreferences("");
        }
    }
}

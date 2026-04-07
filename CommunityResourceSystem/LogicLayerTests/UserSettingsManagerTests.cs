// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Unit tests for UserSettingsManager (CRS-SYS-103).
//                 Uses UserSettingsAccessorFake — no database required.
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataAccessFakes;
using DataDomain;
using LogicLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: MSTest unit tests covering GetOrCreateUserSettings and SaveUserSettings.
    ///          All tests use the in-memory fake accessor.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public class UserSettingsManagerTests
    {
        private UserSettingsManager _manager;
        private UserSettingsAccessorFake _fake;

        [TestInitialize]
        public void Setup()
        {
            _fake = new UserSettingsAccessorFake();
            _manager = new UserSettingsManager(_fake);
        }

        // ── GetOrCreateUserSettings ───────────────────────────────────────────

        [TestMethod]
        public void GetOrCreate_ExistingUser_ReturnsStoredSettings()
        {
            var result = _manager.GetOrCreateUserSettings("test-user-001");
            Assert.IsNotNull(result);
            Assert.AreEqual("test-user-001", result.UserID);
            Assert.AreEqual("light", result.Theme);
        }

        [TestMethod]
        public void GetOrCreate_NewUser_ReturnsDefaults()
        {
            var result = _manager.GetOrCreateUserSettings("brand-new-user");
            Assert.IsNotNull(result);
            Assert.AreEqual("brand-new-user", result.UserID);
            Assert.AreEqual("light", result.Theme);
            Assert.AreEqual("medium", result.FontSize);
            Assert.IsTrue(result.MessagesOptIn);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetOrCreate_EmptyUserID_ThrowsArgumentException()
        {
            _manager.GetOrCreateUserSettings(string.Empty);
        }

        // ── SaveUserSettings ──────────────────────────────────────────────────

        [TestMethod]
        public void Save_NewUser_InsertsAndReturnsTrue()
        {
            var settings = new UserSettings
            {
                UserID = "new-save-user",
                MessagesOptIn = false,
                Theme = "dark",
                FontSize = "large"
            };
            bool result = _manager.SaveUserSettings(settings);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Save_ExistingUser_UpdatesAndReturnsTrue()
        {
            var settings = new UserSettings
            {
                UserID = "test-user-001",
                MessagesOptIn = false,
                Theme = "dark",
                FontSize = "small"
            };
            bool result = _manager.SaveUserSettings(settings);
            Assert.IsTrue(result);

            var reloaded = _manager.GetOrCreateUserSettings("test-user-001");
            Assert.AreEqual("dark", reloaded.Theme);
            Assert.AreEqual("small", reloaded.FontSize);
            Assert.IsFalse(reloaded.MessagesOptIn);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Save_InvalidTheme_ThrowsArgumentException()
        {
            _manager.SaveUserSettings(new UserSettings
            {
                UserID = "test-user-001",
                MessagesOptIn = true,
                Theme = "rainbow",   // invalid
                FontSize = "medium"
            });
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Save_InvalidFontSize_ThrowsArgumentException()
        {
            _manager.SaveUserSettings(new UserSettings
            {
                UserID = "test-user-001",
                MessagesOptIn = true,
                Theme = "light",
                FontSize = "giant"   // invalid
            });
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Save_NullSettings_ThrowsArgumentNullException()
        {
            _manager.SaveUserSettings(null);
        }
    }
}
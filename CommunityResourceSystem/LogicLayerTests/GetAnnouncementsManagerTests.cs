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
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Unit tests for AnnouncementManager.GetAnnouncements
    ///                     and AnnouncementManager.GetRecentAnnouncements.
    ///                     Sits alongside AnnouncementManagerTests.cs; does not
    ///                     modify it. Uses AnnouncementAccessorFake.
    ///                     CRS-SP-63 — View announcement list
    ///                     CRS-SP-64 — Sidebar recent announcements.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class GetAnnouncementsManagerTests
    {
        private IAnnouncementManager _announcementManager;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Wires up a fresh manager + fake before each test.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _announcementManager = new AnnouncementManager(new AnnouncementAccessorFake());
        }

        // Helper: inserts a currently-active announcement so active-only tests
        // have something to find. The fake's seeded rows are all 2025-01-01,
        // so they're outside the active display window when tests run.
        private void InsertCurrentlyActiveAnnouncement(
            string title = "Currently Active",
            int daysFromNowBegin = -1,
            int daysFromNowEnd = 7)
        {
            _announcementManager.AddAnnouncement(
                title,
                "Currently-active details.",
                "General",
                "High",
                "Cedar Rapids, IA",
                DateTime.Now.AddDays(daysFromNowBegin),
                DateTime.Now.AddDays(daysFromNowEnd),
                DateTime.Now.AddDays(1),
                "Test Group"
            );
        }

        // =====================================================================
        // GetAnnouncements(activeOnly: false) — returns everything
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            activeOnly=false should return every seeded row.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAnnouncements_ActiveOnlyFalse_ReturnsAllSeededRows()
        {
            var results = _announcementManager.GetAnnouncements(activeOnly: false);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count >= 3,
                "Fake seeds at least three announcements; GetAnnouncements should return all.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Results should be ordered most recent first
        ///                     (BeginDisplayAt DESC). Verified by adding a
        ///                     newer announcement and confirming it lands at
        ///                     index 0.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAnnouncements_OrderedByBeginDisplayAtDescending()
        {
            InsertCurrentlyActiveAnnouncement(title: "Newest Announcement");

            var results = _announcementManager.GetAnnouncements(activeOnly: false);

            Assert.IsTrue(results.Count >= 2);
            Assert.AreEqual("Newest Announcement", results[0].AnnouncementTitle,
                "The just-added announcement has the most recent BeginDisplayAt " +
                "and should sort to the top.");
        }

        // =====================================================================
        // GetAnnouncements(activeOnly: true) — only rows inside the window
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            activeOnly=true should exclude rows whose
        ///                     BeginDisplayAt is in the future OR whose
        ///                     EndDisplayAt is in the past. The fake's
        ///                     seeded rows are all dated 2025 so they're
        ///                     outside the window when tests run.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAnnouncements_ActiveOnlyTrue_OnlyReturnsRowsInsideDisplayWindow()
        {
            InsertCurrentlyActiveAnnouncement(title: "Currently Active");

            var results = _announcementManager.GetAnnouncements(activeOnly: true);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count >= 1,
                "The freshly-added active row must be returned by activeOnly=true.");

            foreach (var a in results)
            {
                bool beginOk = !a.BeginDisplayAt.HasValue ||
                               a.BeginDisplayAt.Value <= DateTime.Now;
                bool endOk = !a.EndDisplayAt.HasValue ||
                             a.EndDisplayAt.Value >= DateTime.Now;
                Assert.IsTrue(beginOk && endOk,
                    $"Row '{a.AnnouncementTitle}' outside window should not appear.");
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Announcements beginning in the future should
        ///                     be excluded from activeOnly=true.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAnnouncements_ActiveOnlyTrue_ExcludesFutureStart()
        {
            // Future-start: begins tomorrow, ends next week.
            InsertCurrentlyActiveAnnouncement(
                title: "Future Announcement",
                daysFromNowBegin: 1,
                daysFromNowEnd: 7);

            var results = _announcementManager.GetAnnouncements(activeOnly: true);

            Assert.IsFalse(
                results.Any(a => a.AnnouncementTitle == "Future Announcement"),
                "A future-start announcement should not appear in active-only results.");
        }

        // =====================================================================
        // GetRecentAnnouncements(take) — sidebar helper
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GetRecentAnnouncements(3) should return no more
        ///                     than three active rows.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetRecentAnnouncements_TakeThree_ReturnsAtMostThree()
        {
            // Add several active rows so there's something to truncate.
            InsertCurrentlyActiveAnnouncement("Active 1");
            InsertCurrentlyActiveAnnouncement("Active 2");
            InsertCurrentlyActiveAnnouncement("Active 3");
            InsertCurrentlyActiveAnnouncement("Active 4");
            InsertCurrentlyActiveAnnouncement("Active 5");

            var results = _announcementManager.GetRecentAnnouncements(3);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count <= 3,
                "GetRecentAnnouncements(3) must never return more than 3 rows.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            When fewer active rows exist than `take`, all of
        ///                     them should come back (no nulls, no padding).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetRecentAnnouncements_WhenFewerThanTake_ReturnsAllActive()
        {
            InsertCurrentlyActiveAnnouncement("Only Active One");

            var results = _announcementManager.GetRecentAnnouncements(10);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count >= 1,
                "At least the one freshly-added active row should be returned.");
            Assert.IsTrue(results.All(r => r != null));
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Values of take less than 1 should be clamped to 1
        ///                     rather than throwing.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetRecentAnnouncements_TakeZero_ClampsToOne()
        {
            InsertCurrentlyActiveAnnouncement("Only Active");

            var results = _announcementManager.GetRecentAnnouncements(0);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count <= 1,
                "take=0 is clamped to 1, so at most one row comes back.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Negative take values should be clamped to 1.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetRecentAnnouncements_NegativeTake_ClampsToOne()
        {
            InsertCurrentlyActiveAnnouncement("Only Active");

            var results = _announcementManager.GetRecentAnnouncements(-5);

            Assert.IsNotNull(results);
            Assert.IsTrue(results.Count <= 1);
        }
    }
}

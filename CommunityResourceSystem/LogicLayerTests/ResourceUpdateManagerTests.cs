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
    /// Summary: Unit tests for ResourceUpdateManager.
    ///          CRS-SP-45: View All Resource Updates
    ///          CRS-SP-46: Filter Resource Updates by Date or Type
    ///          CRS-SP-47: View Detailed Resource Update Information
    ///          Uses ResourceUpdateAccessorFake seeded with 10 records.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class ResourceUpdateManagerTests
    {
        private IResourceUpdateManager _manager;
        private ResourceUpdateAccessorFake _fake;

        [TestInitialize]
        public void TestSetup()
        {
            _fake = new ResourceUpdateAccessorFake();
            _manager = new ResourceUpdateManager(_fake);
        }

        // ── CRS-SP-45: Get All Active Resource Updates ────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAllActiveResourceUpdates returns a non-empty list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllActiveResourceUpdates_ReturnsNonEmptyList()
        {
            var result = _manager.GetAllActiveResourceUpdates();
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAllActiveResourceUpdates returns 10 records from fake.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllActiveResourceUpdates_ReturnsExpectedCount()
        {
            var result = _manager.GetAllActiveResourceUpdates();
            Assert.AreEqual(10, result.Count,
                "Fake seeds 10 active resource updates");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAllActiveResourceUpdates returns updates ordered newest first.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllActiveResourceUpdates_ReturnedNewestFirst()
        {
            var result = _manager.GetAllActiveResourceUpdates();
            for (int i = 0; i < result.Count - 1; i++)
                Assert.IsTrue(result[i].CreatedAt >= result[i + 1].CreatedAt,
                    "Updates should be ordered newest first");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetAllActiveResourceUpdates returns updates with required fields.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllActiveResourceUpdates_RequiredFieldsPopulated()
        {
            var result = _manager.GetAllActiveResourceUpdates();
            Assert.IsTrue(result.All(u =>
                !string.IsNullOrWhiteSpace(u.UpdateTitle) &&
                !string.IsNullOrWhiteSpace(u.ServiceName) &&
                !string.IsNullOrWhiteSpace(u.UpdateType)),
                "All updates should have Title, ServiceName, and UpdateType");
        }

        // ── CRS-SP-46: Filter Resource Updates ───────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter by UpdateType returns only matching records.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdatesByFilter_ByType_ReturnsMatchingOnly()
        {
            var result = _manager.GetResourceUpdatesByFilter(
                "General Update", null, null);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(u => u.UpdateType == "General Update"),
                "All results should be General Update type");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter by type returns correct count — fake has 4 General Updates.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdatesByFilter_ByGeneralUpdate_ReturnsFour()
        {
            var result = _manager.GetResourceUpdatesByFilter(
                "General Update", null, null);
            Assert.AreEqual(4, result.Count,
                "Fake has 4 General Update records");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter by Cancellation type returns 1 record.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdatesByFilter_ByCancellation_ReturnsOne()
        {
            var result = _manager.GetResourceUpdatesByFilter(
                "Cancellation", null, null);
            Assert.AreEqual(1, result.Count,
                "Fake has 1 Cancellation record");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter with null type and null dates returns all active records.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdatesByFilter_NoFilters_ReturnsAll()
        {
            var result = _manager.GetResourceUpdatesByFilter(null, null, null);
            Assert.AreEqual(10, result.Count,
                "No filters applied should return all 10 active records");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter throws ArgumentException when dateFrom is after dateTo.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetResourceUpdatesByFilter_DateFromAfterDateTo_Throws()
        {
            _manager.GetResourceUpdatesByFilter(
                null,
                DateTime.Now,
                DateTime.Now.AddDays(-1));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Filter by date range returns only updates within that range.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdatesByFilter_ByDateRange_ReturnsCorrectSubset()
        {
            var from = DateTime.Now.AddDays(-6);
            var to = DateTime.Now;
            var result = _manager.GetResourceUpdatesByFilter(null, from, to);
            Assert.IsTrue(result.All(u => u.CreatedAt >= from && u.CreatedAt <= to),
                "All results should fall within the date range");
        }

        // ── CRS-SP-47: Get Resource Update By ID ─────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetResourceUpdateByID returns the correct record by ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdateByID_ValidID_ReturnsCorrectRecord()
        {
            var result = _manager.GetResourceUpdateByID(99100);
            Assert.IsNotNull(result);
            Assert.AreEqual(99100, result.ResourceUpdateID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetResourceUpdateByID returns record with contact fields populated.
        ///          CRS-SP-47 detail view shows provider contact info.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetResourceUpdateByID_ValidID_HasContactFields()
        {
            var result = _manager.GetResourceUpdateByID(99100);
            Assert.IsNotNull(result.WebsiteLink,
                "Detail record should include WebsiteLink");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetResourceUpdateByID throws ApplicationException for unknown ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestGetResourceUpdateByID_InvalidID_ThrowsApplicationException()
        {
            _manager.GetResourceUpdateByID(1);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GetResourceUpdateByID throws ArgumentException for ID less than 1.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetResourceUpdateByID_ZeroID_ThrowsArgumentException()
        {
            _manager.GetResourceUpdateByID(0);
        }

        // ── CRS-SP-44: Create Resource Updates ───────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate returns a positive new ID on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCreateResourceUpdate_ValidData_ReturnsPositiveID()
        {
            int newID = _manager.CreateResourceUpdate(
                99100, "New Update Title", "Body text here.", "General Update");
            Assert.IsTrue(newID > 0, "Should return a positive new ID");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate persists the new record to the store.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCreateResourceUpdate_ValidData_RecordIsRetrievable()
        {
            int newID = _manager.CreateResourceUpdate(
                99100, "Retrievable Update", "Body text.", "New Service");
            var result = _manager.GetResourceUpdateByID(newID);
            Assert.IsNotNull(result);
            Assert.AreEqual("Retrievable Update", result.UpdateTitle);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate throws ArgumentException for empty title.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateResourceUpdate_EmptyTitle_ThrowsArgumentException()
        {
            _manager.CreateResourceUpdate(99100, "", "Body text.", "General Update");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate throws ArgumentException for empty body.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateResourceUpdate_EmptyBody_ThrowsArgumentException()
        {
            _manager.CreateResourceUpdate(99100, "Valid Title", "", "General Update");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate throws ArgumentException for invalid ServiceListID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateResourceUpdate_InvalidServiceListID_Throws()
        {
            _manager.CreateResourceUpdate(0, "Valid Title", "Body.", "General Update");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: CreateResourceUpdate throws ArgumentException for title over 200 chars.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateResourceUpdate_TitleTooLong_ThrowsArgumentException()
        {
            _manager.CreateResourceUpdate(
                99100, new string('A', 201), "Body.", "General Update");
        }

        // ── CRS-SP-48: Modify Resource Updates ───────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ModifyResourceUpdate returns true on successful update.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestModifyResourceUpdate_ValidData_ReturnsTrue()
        {
            bool result = _manager.ModifyResourceUpdate(
                99100, "Updated Title", "Updated body.", "Program Change");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ModifyResourceUpdate persists changes to the store.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestModifyResourceUpdate_ValidData_ChangesArePersisted()
        {
            _manager.ModifyResourceUpdate(
                99100, "Changed Title", "Changed body.", "Cancellation");
            var result = _manager.GetResourceUpdateByID(99100);
            Assert.AreEqual("Changed Title", result.UpdateTitle);
            Assert.AreEqual("Cancellation", result.UpdateType);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ModifyResourceUpdate throws ArgumentException for empty title.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestModifyResourceUpdate_EmptyTitle_ThrowsArgumentException()
        {
            _manager.ModifyResourceUpdate(99100, "", "Body.", "General Update");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ModifyResourceUpdate throws ArgumentException for ID less than 1.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestModifyResourceUpdate_ZeroID_ThrowsArgumentException()
        {
            _manager.ModifyResourceUpdate(0, "Title", "Body.", "General Update");
        }

        // ── CRS-SP-49: Remove Resource Updates ───────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: RemoveResourceUpdate returns true when record exists and is active.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestRemoveResourceUpdate_ActiveRecord_ReturnsTrue()
        {
            bool result = _manager.RemoveResourceUpdate(99100);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: RemoveResourceUpdate removes the record from the active list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestRemoveResourceUpdate_ActiveRecord_RemovedFromActiveList()
        {
            int countBefore = _manager.GetAllActiveResourceUpdates().Count;
            _manager.RemoveResourceUpdate(99100);
            int countAfter = _manager.GetAllActiveResourceUpdates().Count;
            Assert.AreEqual(countBefore - 1, countAfter,
                "Active count should decrease by 1 after deactivation");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: RemoveResourceUpdate throws ArgumentException for ID less than 1.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestRemoveResourceUpdate_ZeroID_ThrowsArgumentException()
        {
            _manager.RemoveResourceUpdate(0);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: RemoveResourceUpdate returns false for an already-deactivated record.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestRemoveResourceUpdate_AlreadyInactive_ReturnsFalse()
        {
            _manager.RemoveResourceUpdate(99100); // first deactivation
            bool result = _manager.RemoveResourceUpdate(99100); // second attempt
            Assert.IsFalse(result,
                "Should return false when record is already deactivated");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ReactivateResourceUpdate returns true for a deactivated record.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestReactivateResourceUpdate_DeactivatedRecord_ReturnsTrue()
        {
            _manager.RemoveResourceUpdate(99100);  // deactivate first
            bool result = _manager.ReactivateResourceUpdate(99100);
            Assert.IsTrue(result, "Should return true when reactivating a deactivated record");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: ReactivateResourceUpdate restores record to active list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestReactivateResourceUpdate_DeactivatedRecord_AppearsInActiveList()
        {
            _manager.RemoveResourceUpdate(99100);
            _manager.ReactivateResourceUpdate(99100);
            var result = _manager.GetAllActiveResourceUpdates();
            Assert.IsTrue(result.Any(u => u.ResourceUpdateID == 99100),
                "Reactivated record should appear in active list");
        }
    }
}
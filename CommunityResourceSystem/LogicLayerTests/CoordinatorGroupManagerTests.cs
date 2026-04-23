using System;
using System.Collections.Generic;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Unit tests for CoordinatorGroupManager using
    ///          CoordinatorGroupAccessorFake to verify business logic for
    ///          CRS-VT-74 (Create), CRS-VT-75 (Edit), CRS-VT-76 (Deactivate).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added tests for DeactivateGroup, ReactivateGroup,
    ///                   GetAllGroups, and updated GetGroupsByUser to verify
    ///                   that deactivated groups are excluded.
    /// </summary>
    [TestClass]
    public class CoordinatorGroupManagerTests
    {
        private CoordinatorGroupManager _manager;
        private readonly string _testUserID = "11111111-1111-1111-1111-111111111111";

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Initialises a fresh CoordinatorGroupManager with a
        ///          CoordinatorGroupAccessorFake before each test.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _manager = new CoordinatorGroupManager(new CoordinatorGroupAccessorFake());
        }

        // =====================================================================
        // CRS-VT-74  —  CreateGroup
        // =====================================================================

        [TestMethod]
        public void CreateGroup_ValidInputs_ReturnsPositiveGroupID()
        {
            int result = _manager.CreateGroup(_testUserID, "Cedar Rapids Helpers");
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateGroup_EmptyUserID_ThrowsApplicationException()
        {
            _manager.CreateGroup("", "Valid Name");
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateGroup_EmptyGroupName_ThrowsApplicationException()
        {
            _manager.CreateGroup(_testUserID, "");
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateGroup_WhitespaceGroupName_ThrowsApplicationException()
        {
            _manager.CreateGroup(_testUserID, "   ");
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateGroup_GroupNameTooLong_ThrowsApplicationException()
        {
            _manager.CreateGroup(_testUserID, new string('A', 51));
        }

        // =====================================================================
        // CRS-VT-75  —  EditGroup
        // =====================================================================

        [TestMethod]
        public void EditGroup_ValidInputs_ReturnsTrue()
        {
            bool result = _manager.EditGroup(100000, "Updated Volunteers", "Downtown Volunteers");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void EditGroup_WrongOldName_ReturnsFalse()
        {
            bool result = _manager.EditGroup(100000, "Updated Name", "Wrong Old Name");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void EditGroup_NonExistentGroupID_ReturnsFalse()
        {
            bool result = _manager.EditGroup(99999, "Any Name", "Downtown Volunteers");
            Assert.IsFalse(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void EditGroup_EmptyNewName_ThrowsApplicationException()
        {
            _manager.EditGroup(100000, "", "Downtown Volunteers");
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void EditGroup_NewNameTooLong_ThrowsApplicationException()
        {
            _manager.EditGroup(100000, new string('B', 51), "Downtown Volunteers");
        }

        // =====================================================================
        // CRS-VT-76  —  DeactivateGroup / ReactivateGroup
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: DeactivateGroup returns true for an existing active group.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void DeactivateGroup_ExistingGroup_ReturnsTrue()
        {
            bool result = _manager.DeactivateGroup(100000);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: DeactivateGroup returns false for a GroupID that does not exist.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void DeactivateGroup_NonExistentGroup_ReturnsFalse()
        {
            bool result = _manager.DeactivateGroup(99999);
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: After DeactivateGroup, GetGroupsByUser no longer returns
        ///          the deactivated group for that coordinator.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void DeactivateGroup_DeactivatedGroupExcludedFromCoordinatorView()
        {
            // GroupID 100000 belongs to _testUserID — 2 active groups before
            _manager.DeactivateGroup(100000);

            List<CoordinatorGroup> groups = _manager.GetGroupsByUser(_testUserID);

            // Should now only return GroupID 100002 (the other active group)
            Assert.AreEqual(1, groups.Count);
            Assert.AreEqual(100002, groups[0].GroupID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: ReactivateGroup returns true for a deactivated group.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ReactivateGroup_DeactivatedGroup_ReturnsTrue()
        {
            _manager.DeactivateGroup(100000);
            bool result = _manager.ReactivateGroup(100000);
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: After ReactivateGroup, GetGroupsByUser includes the
        ///          reactivated group again.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ReactivateGroup_ReactivatedGroupAppearsInCoordinatorView()
        {
            _manager.DeactivateGroup(100000);
            _manager.ReactivateGroup(100000);

            List<CoordinatorGroup> groups = _manager.GetGroupsByUser(_testUserID);
            Assert.AreEqual(2, groups.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: ReactivateGroup returns false for a GroupID that does not exist.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void ReactivateGroup_NonExistentGroup_ReturnsFalse()
        {
            bool result = _manager.ReactivateGroup(99999);
            Assert.IsFalse(result);
        }

        // =====================================================================
        // GetGroupsByUser / GetGroupByID / GetAllGroups
        // =====================================================================

        [TestMethod]
        public void GetGroupsByUser_ValidUserWithTwoGroups_ReturnsTwoGroups()
        {
            List<CoordinatorGroup> result = _manager.GetGroupsByUser(_testUserID);
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void GetGroupsByUser_UserWithNoGroups_ReturnsEmptyList()
        {
            List<CoordinatorGroup> result =
                _manager.GetGroupsByUser("99999999-9999-9999-9999-999999999999");
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetGroupByID_ExistingID_ReturnsCorrectGroup()
        {
            CoordinatorGroup result = _manager.GetGroupByID(100001);
            Assert.IsNotNull(result);
            Assert.AreEqual("Riverside Cleanup Crew", result.GroupName);
        }

        [TestMethod]
        public void GetGroupByID_NonExistentID_ReturnsNull()
        {
            CoordinatorGroup result = _manager.GetGroupByID(99999);
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: GetAllGroups returns all groups including deactivated ones.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetAllGroups_ReturnsAllGroupsIncludingDeactivated()
        {
            _manager.DeactivateGroup(100000);

            List<CoordinatorGroup> all = _manager.GetAllGroups();

            // Should still return all 3 seeded groups
            Assert.AreEqual(3, all.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: GetAllGroups returns active groups before inactive ones.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void GetAllGroups_ActiveGroupsListedBeforeInactive()
        {
            _manager.DeactivateGroup(100000);

            List<CoordinatorGroup> all = _manager.GetAllGroups();

            // First two should be active, last should be the deactivated one
            Assert.IsTrue(all[0].IsActive);
            Assert.IsTrue(all[1].IsActive);
            Assert.IsFalse(all[2].IsActive);
        }
    }
}

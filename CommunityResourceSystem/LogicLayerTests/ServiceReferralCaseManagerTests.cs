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
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Unit tests for ServiceReferralCaseManager covering
    ///                   the full Employee-actor case management feature set:
    ///
    ///                       CRS-SYS-55: Create a Referral Entry for a Client
    ///                       CRS-SYS-56: View All Assigned Referrals and Details
    ///                       CRS-SYS-57: Update Referral Records with Progress Notes
    ///                       CRS-SYS-58: Delete/Close a Referral Case
    ///                       CRS-SYS-59: Assign Referrals to Services/Departments
    ///                       CRS-SYS-60: Track Referral History of Each Client
    ///                       CRS-SYS-61: Generate Reports on Referrals
    ///
    ///                   Uses ServiceReferralCaseAccessorFake with five seed
    ///                   cases (see the fake for seed details) and one seed
    ///                   progress note. Fake-level constants (StaffA, StaffB,
    ///                   ClientX, ClientY, ManagerM) are used throughout to
    ///                   keep assertions readable.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    [TestClass]
    public sealed class ServiceReferralCaseManagerTests
    {
        private IServiceReferralCaseManager _manager;
        private ServiceReferralCaseAccessorFake _accessorFake;

        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new ServiceReferralCaseAccessorFake();
            _manager = new ServiceReferralCaseManager(_accessorFake);
        }

        // =====================================================================
        // CRS-SYS-55 — CreateCase
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase returns a non-negative ID on success.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCreateCase_ReturnsNonNegativeId()
        {
            var theCase = CreateValidCase();
            int id = _manager.CreateCase(theCase);
            Assert.IsTrue(id >= 0, "CreateCase should return a non-negative ID");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase increases the case count by one.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCreateCase_IncreasesCaseCount()
        {
            int before = _accessorFake._cases.Count;
            _manager.CreateCase(CreateValidCase());
            Assert.AreEqual(before + 1, _accessorFake._cases.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase with no AssignedEmployeeID leaves the
        ///                   new case in status 'Open'.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCreateCase_UnassignedIsOpen()
        {
            var theCase = CreateValidCase();
            theCase.AssignedEmployeeID = null;

            int id = _manager.CreateCase(theCase);

            Assert.AreEqual("Open", _accessorFake._cases[id].Status);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase with an AssignedEmployeeID auto-promotes
        ///                   status to 'InProgress'.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCreateCase_AssignedOnCreationIsInProgress()
        {
            var theCase = CreateValidCase();
            theCase.AssignedEmployeeID = ServiceReferralCaseAccessorFake.StaffA;

            int id = _manager.CreateCase(theCase);

            Assert.AreEqual("InProgress", _accessorFake._cases[id].Status);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase throws ArgumentNullException when
        ///                   passed null.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestCreateCase_ThrowsOnNullCase()
        {
            _manager.CreateCase(null);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase throws ArgumentException when
        ///                   ClientUserID is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateCase_ThrowsOnMissingClientUserId()
        {
            var theCase = CreateValidCase();
            theCase.ClientUserID = "";
            _manager.CreateCase(theCase);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase throws ArgumentException when
        ///                   CreatedByEmployeeID is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateCase_ThrowsOnMissingCreatedByEmployeeId()
        {
            var theCase = CreateValidCase();
            theCase.CreatedByEmployeeID = null;
            _manager.CreateCase(theCase);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CreateCase throws ArgumentException when
        ///                   CaseTitle is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateCase_ThrowsOnMissingTitle()
        {
            var theCase = CreateValidCase();
            theCase.CaseTitle = "   ";
            _manager.CreateCase(theCase);
        }

        // =====================================================================
        // CRS-SYS-57 — UpdateCase (field edits)
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          UpdateCase returns true on a valid open-case edit.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestUpdateCase_ReturnsTrueOnValidEdit()
        {
            // Case 0 is InProgress in seed data
            var existing = _manager.GetCaseById(0);
            existing.CaseTitle = "Updated Title";

            bool result = _manager.UpdateCase(existing);

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          UpdateCase persists changes via the accessor.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestUpdateCase_PersistsTitleChange()
        {
            var existing = _manager.GetCaseById(0);
            existing.CaseTitle = "Brand New Title";

            _manager.UpdateCase(existing);

            Assert.AreEqual("Brand New Title", _accessorFake._cases[0].CaseTitle);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          UpdateCase throws InvalidOperationException when
        ///                   attempting to update a closed case. (Case 4 in
        ///                   the fake is pre-seeded as Closed.)
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestUpdateCase_ThrowsWhenCaseIsClosed()
        {
            var closed = _manager.GetCaseById(4);
            closed.CaseTitle = "Trying to edit a closed case";
            _manager.UpdateCase(closed);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          UpdateCase throws InvalidOperationException for
        ///                   a non-existent CaseID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestUpdateCase_ThrowsOnNonExistentCase()
        {
            var bogus = CreateValidCase();
            bogus.CaseID = 9999;
            _manager.UpdateCase(bogus);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          UpdateCase throws ArgumentNullException for null input.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateCase_ThrowsOnNullInput()
        {
            _manager.UpdateCase(null);
        }

        // =====================================================================
        // CRS-SYS-59 — AssignCase
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AssignCase returns true when assigning to a
        ///                   new employee.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestAssignCase_ReturnsTrueOnValidAssignment()
        {
            // Case 3 is unassigned
            bool result = _manager.AssignCase(
                3,
                ServiceReferralCaseAccessorFake.StaffA,
                null, null);

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AssignCase on an unassigned 'Open' case promotes
        ///                   status to 'InProgress'. Maps to CRS-SYS-59
        ///                   Normal Flow: once a case is assigned, it becomes
        ///                   actively worked.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestAssignCase_PromotesOpenCaseToInProgress()
        {
            // Case 3 in the fake is Status='Open', AssignedEmployeeID=null
            Assert.AreEqual("Open", _accessorFake._cases[3].Status,
                "Precondition: case 3 should be Open");

            _manager.AssignCase(
                3,
                ServiceReferralCaseAccessorFake.StaffA,
                null, null);

            Assert.AreEqual("InProgress", _accessorFake._cases[3].Status);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AssignCase can reassign an already-assigned case
        ///                   from one employee to another.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestAssignCase_CanReassignToDifferentEmployee()
        {
            // Case 0 is currently assigned to Staff A
            _manager.AssignCase(
                0,
                ServiceReferralCaseAccessorFake.StaffB,
                null, null);

            Assert.AreEqual(ServiceReferralCaseAccessorFake.StaffB,
                _accessorFake._cases[0].AssignedEmployeeID);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AssignCase throws ArgumentException for a
        ///                   negative case ID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestAssignCase_ThrowsOnNegativeCaseId()
        {
            _manager.AssignCase(
                -1,
                ServiceReferralCaseAccessorFake.StaffA,
                null, null);
        }

        // =====================================================================
        // CRS-SYS-58 — CloseCase
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CloseCase returns true when closing an open case
        ///                   with valid reason + employee ID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCloseCase_ReturnsTrueOnValidClosure()
        {
            bool result = _manager.CloseCase(
                0,
                "Client received placement.",
                ServiceReferralCaseAccessorFake.StaffA);

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CloseCase records ClosedDate, ClosureReason,
        ///                   and ClosedByEmployeeID, and sets Status='Closed'.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCloseCase_SetsClosureFields()
        {
            _manager.CloseCase(
                0,
                "Resolved.",
                ServiceReferralCaseAccessorFake.StaffA);

            var closed = _accessorFake._cases[0];
            Assert.AreEqual("Closed", closed.Status);
            Assert.AreEqual("Resolved.", closed.ClosureReason);
            Assert.AreEqual(ServiceReferralCaseAccessorFake.StaffA,
                closed.ClosedByEmployeeID);
            Assert.IsTrue(closed.ClosedDate.HasValue);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CloseCase returns false when called on a case
        ///                   that is already Closed (idempotency).
        ///                   Maps to CRS-SYS-58 Alternative Flow:
        ///                   re-closing an already-closed case is a no-op.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestCloseCase_IdempotentOnAlreadyClosedCase()
        {
            // Case 4 is pre-seeded as Closed
            bool result = _manager.CloseCase(
                4,
                "Trying again.",
                ServiceReferralCaseAccessorFake.StaffA);

            Assert.IsFalse(result,
                "Closing an already-closed case should return false");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CloseCase throws ArgumentException when closure
        ///                   reason is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCloseCase_ThrowsOnEmptyReason()
        {
            _manager.CloseCase(
                0, "", ServiceReferralCaseAccessorFake.StaffA);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          CloseCase throws ArgumentException when
        ///                   ClosedByEmployeeID is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCloseCase_ThrowsOnMissingClosedByEmployeeId()
        {
            _manager.CloseCase(0, "Some reason", null);
        }

        // =====================================================================
        // CRS-SYS-56 — GetCaseById
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseById returns the correct case for a valid ID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCaseById_ReturnsCorrectCase()
        {
            var result = _manager.GetCaseById(0);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.CaseID);
            Assert.AreEqual("Emergency Housing Placement", result.CaseTitle);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseById throws InvalidOperationException for
        ///                   a non-existent case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestGetCaseById_ThrowsOnNonExistentId()
        {
            _manager.GetCaseById(9999);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseById throws ArgumentException for a
        ///                   negative ID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetCaseById_ThrowsOnNegativeId()
        {
            _manager.GetCaseById(-1);
        }

        // =====================================================================
        // CRS-SYS-56 — GetCasesByAssignedEmployee
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByAssignedEmployee returns all non-closed
        ///                   cases assigned to the given employee. Staff A
        ///                   has 2 open-ish (InProgress) cases in the seed
        ///                   data plus 1 closed case — includeClosed=false
        ///                   should return only 2.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByAssignedEmployee_ReturnsOnlyOpenWhenIncludeClosedFalse()
        {
            var result = _manager.GetCasesByAssignedEmployee(
                ServiceReferralCaseAccessorFake.StaffA, includeClosed: false);

            Assert.AreEqual(2, result.Count,
                "Staff A has 2 non-closed cases in the fake seed");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByAssignedEmployee includes closed cases
        ///                   when includeClosed=true.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByAssignedEmployee_IncludesClosedWhenRequested()
        {
            var result = _manager.GetCasesByAssignedEmployee(
                ServiceReferralCaseAccessorFake.StaffA, includeClosed: true);

            Assert.AreEqual(3, result.Count,
                "Staff A has 3 cases total (2 InProgress + 1 Closed)");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByAssignedEmployee filters strictly by
        ///                   AssignedEmployeeID — does not return cases
        ///                   assigned to other employees.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByAssignedEmployee_FiltersByAssignedEmployee()
        {
            var result = _manager.GetCasesByAssignedEmployee(
                ServiceReferralCaseAccessorFake.StaffA, includeClosed: true);

            Assert.IsTrue(result.All(c => c.AssignedEmployeeID ==
                ServiceReferralCaseAccessorFake.StaffA),
                "Every returned case must be assigned to Staff A");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByAssignedEmployee returns an empty list
        ///                   for an employee with no assigned cases.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByAssignedEmployee_ReturnsEmptyForUnknownEmployee()
        {
            var result = _manager.GetCasesByAssignedEmployee(
                "unknown-employee-id", includeClosed: true);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByAssignedEmployee throws ArgumentException
        ///                   on null employeeID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetCasesByAssignedEmployee_ThrowsOnNullEmployeeId()
        {
            _manager.GetCasesByAssignedEmployee(null, includeClosed: false);
        }

        // =====================================================================
        // CRS-SYS-60 — GetCasesByClient (client history)
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByClient returns every case for the
        ///                   client including closed ones (history is
        ///                   always inclusive). Client X has 3 cases in
        ///                   the fake: cases 0, 2, and the closed case 4.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByClient_ReturnsAllCasesIncludingClosed()
        {
            var result = _manager.GetCasesByClient(
                ServiceReferralCaseAccessorFake.ClientX);

            Assert.AreEqual(3, result.Count,
                "Client X has 3 cases in seed data");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByClient returns records sorted newest
        ///                   first by OpenedDate.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByClient_ReturnsNewestFirst()
        {
            var result = _manager.GetCasesByClient(
                ServiceReferralCaseAccessorFake.ClientX);

            for (int i = 0; i < result.Count - 1; i++)
                Assert.IsTrue(result[i].OpenedDate >= result[i + 1].OpenedDate,
                    "Client history should be ordered newest first");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByClient returns empty list for a client
        ///                   with no case history.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCasesByClient_ReturnsEmptyForUnknownClient()
        {
            var result = _manager.GetCasesByClient("unknown-client-id");

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCasesByClient throws ArgumentException for
        ///                   null/empty clientUserID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetCasesByClient_ThrowsOnEmptyClientId()
        {
            _manager.GetCasesByClient("");
        }

        // =====================================================================
        // CRS-SYS-56 supervisor — GetAllCases
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetAllCases returns every case regardless of
        ///                   assignment when includeClosed=true.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllCases_ReturnsAllCasesWhenIncludeClosedTrue()
        {
            var result = _manager.GetAllCases(includeClosed: true);

            Assert.AreEqual(5, result.Count,
                "Seed data contains 5 cases total");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetAllCases excludes Closed cases when
        ///                   includeClosed=false.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllCases_ExcludesClosedWhenIncludeClosedFalse()
        {
            var result = _manager.GetAllCases(includeClosed: false);

            Assert.AreEqual(4, result.Count,
                "Seed data has 5 cases with 1 Closed — 4 remain when excluded");
            Assert.IsTrue(result.All(c => c.Status != "Closed"));
        }

        // =====================================================================
        // CRS-SYS-61 — GetCaseReport
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseReport returns grouped count rows covering
        ///                   every (ReferralType, Status, Priority) combination
        ///                   present in the data.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCaseReport_ReturnsGroupedRows()
        {
            var report = _manager.GetCaseReport(null, null);

            // Five seed cases fall into 5 distinct (Type,Status,Priority) groups
            Assert.AreEqual(5, report.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseReport row counts sum to the total
        ///                   number of cases in the window.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCaseReport_TotalsMatchCaseCount()
        {
            var report = _manager.GetCaseReport(null, null);
            int total = report.Sum(r => r.CaseCount);

            Assert.AreEqual(_accessorFake._cases.Count, total);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseReport respects start/end date filters.
        ///                   Seed cases opened April 2026 should be excluded
        ///                   when endDate is March 31, 2026 — leaving only
        ///                   the one March case (Case 4).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetCaseReport_FiltersByDate()
        {
            var report = _manager.GetCaseReport(
                startDate: null,
                endDate: new DateTime(2026, 3, 31));

            int total = report.Sum(r => r.CaseCount);
            Assert.AreEqual(1, total,
                "Only Case 4 (opened March 1, 2026) falls in this window");
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetCaseReport throws ArgumentException when
        ///                   endDate is before startDate.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetCaseReport_ThrowsOnInvertedDateRange()
        {
            _manager.GetCaseReport(
                startDate: new DateTime(2026, 4, 20),
                endDate: new DateTime(2026, 4, 10));
        }

        // =====================================================================
        // CRS-SYS-57 — AddCaseNote + GetNotesByCase
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AddCaseNote returns a non-negative NoteID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestAddCaseNote_ReturnsNonNegativeNoteId()
        {
            int id = _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 0,
                AuthorEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
                NoteText = "Follow-up call scheduled."
            });

            Assert.IsTrue(id >= 0);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AddCaseNote increases the note store count.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestAddCaseNote_IncreasesNoteCount()
        {
            int before = _accessorFake._notes.Count;
            _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 0,
                AuthorEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
                NoteText = "Progress update."
            });

            Assert.AreEqual(before + 1, _accessorFake._notes.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AddCaseNote throws ArgumentException when
        ///                   NoteText is empty.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestAddCaseNote_ThrowsOnEmptyNoteText()
        {
            _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 0,
                AuthorEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
                NoteText = "   "
            });
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AddCaseNote throws ArgumentException when
        ///                   AuthorEmployeeID is missing.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestAddCaseNote_ThrowsOnMissingAuthor()
        {
            _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 0,
                AuthorEmployeeID = null,
                NoteText = "Note without author."
            });
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          AddCaseNote throws ArgumentNullException when
        ///                   passed null.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestAddCaseNote_ThrowsOnNullNote()
        {
            _manager.AddCaseNote(null);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetNotesByCase returns seeded note on case 0.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetNotesByCase_ReturnsSeededNote()
        {
            var notes = _manager.GetNotesByCase(0);

            Assert.AreEqual(1, notes.Count);
            Assert.AreEqual("Contacted partner shelter; placement pending.",
                notes[0].NoteText);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetNotesByCase returns empty list for a case
        ///                   with no notes yet.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetNotesByCase_ReturnsEmptyForCaseWithoutNotes()
        {
            var notes = _manager.GetNotesByCase(2);

            Assert.IsNotNull(notes);
            Assert.AreEqual(0, notes.Count);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetNotesByCase returns notes in descending
        ///                   chronological order.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        public void TestGetNotesByCase_ReturnsNewestFirst()
        {
            // Add two fresh notes on case 1, then check ordering
            _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 1,
                AuthorEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
                NoteText = "Older note",
                CreatedDate = new DateTime(2026, 4, 10)
            });
            _manager.AddCaseNote(new ServiceReferralCaseNote
            {
                CaseID = 1,
                AuthorEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
                NoteText = "Newer note",
                CreatedDate = new DateTime(2026, 4, 15)
            });

            var notes = _manager.GetNotesByCase(1);

            Assert.AreEqual(2, notes.Count);
            Assert.AreEqual("Newer note", notes[0].NoteText);
            Assert.AreEqual("Older note", notes[1].NoteText);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          GetNotesByCase throws ArgumentException on
        ///                   negative caseID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetNotesByCase_ThrowsOnNegativeCaseId()
        {
            _manager.GetNotesByCase(-1);
        }

        // =====================================================================
        // HELPER
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Produces a valid ServiceReferralCase with all
        ///                   required fields populated. Tests mutate
        ///                   individual fields before calling the manager.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private ServiceReferralCase CreateValidCase() => new ServiceReferralCase
        {
            ClientUserID = ServiceReferralCaseAccessorFake.ClientX,
            CreatedByEmployeeID = ServiceReferralCaseAccessorFake.StaffA,
            AssignedEmployeeID = null,
            AssignedServiceProviderID = null,
            AssignedServiceListID = null,
            CaseTitle = "Test Case",
            CaseDescription = "Test description.",
            ReferralType = "General",
            Priority = "Normal",
            SourceRecipientReferralID = null
        };
    }
}

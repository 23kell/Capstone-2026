using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          In-memory fake implementation of
    ///                   IServiceReferralCaseAccessor for LogicLayerTests.
    ///                   Seeds a small set of cases and notes exercising
    ///                   every branch needed by
    ///                   ServiceReferralCaseManagerTests:
    ///
    ///                     - Open cases assigned to Staff A
    ///                     - Open case assigned to Staff B
    ///                     - Unassigned (Open) case
    ///                     - Closed case (for history / exclude-closed tests)
    ///                     - One case with an attached progress note
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseAccessorFake : IServiceReferralCaseAccessor
    {
        public List<ServiceReferralCase> _cases;
        public List<ServiceReferralCaseNote> _notes;

        // Common test IDs
        public const string StaffA = "33333333-3333-3333-3333-333333333333";
        public const string StaffB = "44444444-4444-4444-4444-444444444444";
        public const string ClientX = "55555555-5555-5555-5555-555555555555";
        public const string ClientY = "66666666-6666-6666-6666-666666666666";
        public const string ManagerM = "77777777-7777-7777-7777-777777777777";

        public ServiceReferralCaseAccessorFake()
        {
            _cases = new List<ServiceReferralCase>();
            _notes = new List<ServiceReferralCaseNote>();

            // Case 0 — assigned to Staff A, InProgress
            _cases.Add(new ServiceReferralCase
            {
                CaseID = 0,
                ClientUserID = ClientX,
                CreatedByEmployeeID = StaffA,
                AssignedEmployeeID = StaffA,
                AssignedServiceProviderID = "47474747-4747-4747-4747-474747474747",
                AssignedServiceListID = null,
                CaseTitle = "Emergency Housing Placement",
                CaseDescription = "Client displaced by domestic issue.",
                ReferralType = "Housing",
                Priority = "Urgent",
                Status = "InProgress",
                OpenedDate = new DateTime(2026, 4, 10),
                ClosedDate = null,
                ClosureReason = null,
                ClosedByEmployeeID = null,
                SourceRecipientReferralID = null
            });

            // Case 1 — assigned to Staff A, InProgress, linked to civilian referral
            _cases.Add(new ServiceReferralCase
            {
                CaseID = 1,
                ClientUserID = ClientY,
                CreatedByEmployeeID = StaffA,
                AssignedEmployeeID = StaffA,
                AssignedServiceProviderID = null,
                AssignedServiceListID = 10,
                CaseTitle = "Food Assistance Coordination",
                CaseDescription = "Promoted from civilian referral #1.",
                ReferralType = "Food",
                Priority = "Normal",
                Status = "InProgress",
                OpenedDate = new DateTime(2026, 4, 12),
                ClosedDate = null,
                ClosureReason = null,
                ClosedByEmployeeID = null,
                SourceRecipientReferralID = 1
            });

            // Case 2 — assigned to Staff B
            _cases.Add(new ServiceReferralCase
            {
                CaseID = 2,
                ClientUserID = ClientX,
                CreatedByEmployeeID = StaffB,
                AssignedEmployeeID = StaffB,
                AssignedServiceProviderID = null,
                AssignedServiceListID = null,
                CaseTitle = "Legal Referral",
                CaseDescription = "Client needs pro bono counsel.",
                ReferralType = "Legal",
                Priority = "Normal",
                Status = "InProgress",
                OpenedDate = new DateTime(2026, 4, 14),
                ClosedDate = null,
                ClosureReason = null,
                ClosedByEmployeeID = null,
                SourceRecipientReferralID = null
            });

            // Case 3 — unassigned (Open)
            _cases.Add(new ServiceReferralCase
            {
                CaseID = 3,
                ClientUserID = ClientY,
                CreatedByEmployeeID = ManagerM,
                AssignedEmployeeID = null,
                AssignedServiceProviderID = null,
                AssignedServiceListID = null,
                CaseTitle = "Pending Triage",
                CaseDescription = "Awaiting intake review.",
                ReferralType = "General",
                Priority = "Normal",
                Status = "Open",
                OpenedDate = new DateTime(2026, 4, 15),
                ClosedDate = null,
                ClosureReason = null,
                ClosedByEmployeeID = null,
                SourceRecipientReferralID = null
            });

            // Case 4 — closed, assigned to Staff A (for history / exclude-closed)
            _cases.Add(new ServiceReferralCase
            {
                CaseID = 4,
                ClientUserID = ClientX,
                CreatedByEmployeeID = StaffA,
                AssignedEmployeeID = StaffA,
                AssignedServiceProviderID = "47474747-4747-4747-4747-474747474747",
                AssignedServiceListID = null,
                CaseTitle = "Previous Utility Assistance",
                CaseDescription = "Closed — client received assistance.",
                ReferralType = "Utilities",
                Priority = "Normal",
                Status = "Closed",
                OpenedDate = new DateTime(2026, 3, 1),
                ClosedDate = new DateTime(2026, 3, 20),
                ClosureReason = "Client received full assistance.",
                ClosedByEmployeeID = StaffA,
                SourceRecipientReferralID = null
            });

            // Seed one progress note on case 0
            _notes.Add(new ServiceReferralCaseNote
            {
                NoteID = 0,
                CaseID = 0,
                AuthorEmployeeID = StaffA,
                NoteText = "Contacted partner shelter; placement pending.",
                CreatedDate = new DateTime(2026, 4, 11)
            });
        }

        // =====================================================================
        // Insert / Update / Assign / Close
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks inserting a new case. Sets CaseID to the
        ///                   next available, replicates the SP's Status
        ///                   auto-promotion (Open if no employee assigned,
        ///                   InProgress if assigned), and sets OpenedDate=now.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int InsertServiceReferralCase(ServiceReferralCase theCase)
        {
            int id = _cases.Count;
            theCase.CaseID = id;
            theCase.Status = string.IsNullOrEmpty(theCase.AssignedEmployeeID)
                ? "Open" : "InProgress";
            if (theCase.OpenedDate == default)
                theCase.OpenedDate = DateTime.Now;
            _cases.Add(theCase);
            return id;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks updating editable fields of a case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int UpdateServiceReferralCase(ServiceReferralCase theCase)
        {
            var existing = _cases.FirstOrDefault(c => c.CaseID == theCase.CaseID);
            if (existing == null) return 0;

            existing.CaseTitle = theCase.CaseTitle;
            existing.CaseDescription = theCase.CaseDescription;
            existing.ReferralType = theCase.ReferralType;
            existing.Priority = theCase.Priority;
            existing.Status = theCase.Status;
            return 1;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks reassigning a case. Replicates the SP's
        ///                   Open → InProgress promotion on employee assign.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int AssignServiceReferralCase(
            int caseID,
            string assignedEmployeeID,
            string assignedServiceProviderID,
            int? assignedServiceListID)
        {
            var existing = _cases.FirstOrDefault(c => c.CaseID == caseID);
            if (existing == null) return 0;

            existing.AssignedEmployeeID = assignedEmployeeID;
            existing.AssignedServiceProviderID = assignedServiceProviderID;
            existing.AssignedServiceListID = assignedServiceListID;

            if (existing.Status == "Open" &&
                !string.IsNullOrEmpty(assignedEmployeeID))
            {
                existing.Status = "InProgress";
            }
            return 1;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks closing a case. Returns 0 if already closed
        ///                   to mirror the real SP's idempotency.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int CloseServiceReferralCase(
            int caseID, string closureReason, string closedByEmployeeID)
        {
            var existing = _cases.FirstOrDefault(c => c.CaseID == caseID);
            if (existing == null) return 0;
            if (existing.Status == "Closed") return 0;

            existing.Status = "Closed";
            existing.ClosedDate = DateTime.Now;
            existing.ClosureReason = closureReason;
            existing.ClosedByEmployeeID = closedByEmployeeID;
            return 1;
        }

        // =====================================================================
        // Select methods
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks retrieving a single case by ID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public ServiceReferralCase SelectServiceReferralCaseById(int caseID)
        {
            return _cases.FirstOrDefault(c => c.CaseID == caseID);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks the caseload-by-assigned-employee query.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectCasesByAssignedEmployee(
            string employeeID, bool includeClosed)
        {
            return _cases
                .Where(c => c.AssignedEmployeeID == employeeID &&
                            (includeClosed || c.Status != "Closed"))
                .OrderByDescending(c => c.OpenedDate)
                .ToList();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks the client-history query — always includes
        ///                   closed cases, newest first.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectCasesByClient(string clientUserID)
        {
            return _cases
                .Where(c => c.ClientUserID == clientUserID)
                .OrderByDescending(c => c.OpenedDate)
                .ToList();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks the all-cases supervisor view.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectAllServiceReferralCases(bool includeClosed)
        {
            return _cases
                .Where(c => includeClosed || c.Status != "Closed")
                .OrderByDescending(c => c.OpenedDate)
                .ToList();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks the CRS-SYS-61 grouped-count report.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseReportRow> SelectServiceReferralCaseReport(
            DateTime? startDate, DateTime? endDate)
        {
            return _cases
                .Where(c => (!startDate.HasValue || c.OpenedDate >= startDate.Value) &&
                            (!endDate.HasValue || c.OpenedDate <= endDate.Value))
                .GroupBy(c => new { c.ReferralType, c.Status, c.Priority })
                .Select(g => new ServiceReferralCaseReportRow
                {
                    ReferralType = g.Key.ReferralType,
                    Status = g.Key.Status,
                    Priority = g.Key.Priority,
                    CaseCount = g.Count()
                })
                .OrderBy(r => r.ReferralType)
                .ThenBy(r => r.Status)
                .ThenBy(r => r.Priority)
                .ToList();
        }

        // =====================================================================
        // Progress notes
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks inserting a progress note.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int InsertServiceReferralCaseNote(ServiceReferralCaseNote note)
        {
            int id = _notes.Count;
            note.NoteID = id;
            if (note.CreatedDate == default)
                note.CreatedDate = DateTime.Now;
            _notes.Add(note);
            return id;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Mocks retrieving all progress notes for a case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseNote> SelectNotesByCase(int caseID)
        {
            return _notes
                .Where(n => n.CaseID == caseID)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }
    }
}

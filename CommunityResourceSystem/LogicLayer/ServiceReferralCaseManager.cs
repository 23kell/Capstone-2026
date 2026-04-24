using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Logic-layer manager for ServiceReferralCase operations.
    ///                   Validates inputs, wraps accessor errors in
    ///                   ApplicationException, and enforces business rules for
    ///                   the Employee-actor case management feature
    ///                   (CRS-SYS-55 through CRS-SYS-61).
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseManager : IServiceReferralCaseManager
    {
        private readonly IServiceReferralCaseAccessor _caseAccessor;

        public ServiceReferralCaseManager()
        {
            _caseAccessor = new ServiceReferralCaseAccessor();
        }

        public ServiceReferralCaseManager(IServiceReferralCaseAccessor caseAccessor)
        {
            _caseAccessor = caseAccessor;
        }

        // =====================================================================
        // CRS-SYS-55 — Create
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Validates and inserts a new case. Required fields:
        ///                   ClientUserID, CreatedByEmployeeID, CaseTitle.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int CreateCase(ServiceReferralCase theCase)
        {
            if (theCase == null)
                throw new ArgumentNullException(nameof(theCase));
            if (string.IsNullOrWhiteSpace(theCase.ClientUserID))
                throw new ArgumentException(
                    "ClientUserID is required.", nameof(theCase));
            if (string.IsNullOrWhiteSpace(theCase.CreatedByEmployeeID))
                throw new ArgumentException(
                    "CreatedByEmployeeID is required.", nameof(theCase));
            if (string.IsNullOrWhiteSpace(theCase.CaseTitle))
                throw new ArgumentException(
                    "CaseTitle is required.", nameof(theCase));

            try
            {
                return _caseAccessor.InsertServiceReferralCase(theCase);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error creating service referral case.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-57 — Update (field edits, not notes)
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Updates case fields. Business rule: cannot update
        ///                   a Closed case — callers must reopen it first
        ///                   (not yet implemented; currently surfaces as an
        ///                   InvalidOperationException).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public bool UpdateCase(ServiceReferralCase theCase)
        {
            if (theCase == null)
                throw new ArgumentNullException(nameof(theCase));
            if (theCase.CaseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(theCase));
            if (string.IsNullOrWhiteSpace(theCase.CaseTitle))
                throw new ArgumentException(
                    "CaseTitle is required.", nameof(theCase));

            ServiceReferralCase existing;
            try
            {
                existing = _caseAccessor.SelectServiceReferralCaseById(theCase.CaseID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving case.", ex);
            }

            if (existing == null)
                throw new InvalidOperationException(
                    $"Case with ID {theCase.CaseID} was not found.");

            if (existing.Status == "Closed")
                throw new InvalidOperationException(
                    "Cannot update a closed case. Please reopen the case first.");

            try
            {
                return 1 == _caseAccessor.UpdateServiceReferralCase(theCase);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error updating case.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-59 — Assign
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Reassigns a case. At least one of the three
        ///                   assignment parameters should be non-null, but the
        ///                   manager does not enforce this — an "unassign all"
        ///                   operation is valid (e.g. to return a case to the
        ///                   triage queue).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public bool AssignCase(
            int caseID,
            string assignedEmployeeID,
            string assignedServiceProviderID,
            int? assignedServiceListID)
        {
            if (caseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(caseID));

            try
            {
                return 1 == _caseAccessor.AssignServiceReferralCase(
                    caseID,
                    assignedEmployeeID,
                    assignedServiceProviderID,
                    assignedServiceListID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error assigning case.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-58 — Close
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Closes a case with a reason. Required:
        ///                   ClosureReason, ClosedByEmployeeID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public bool CloseCase(int caseID, string closureReason, string closedByEmployeeID)
        {
            if (caseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(caseID));
            if (string.IsNullOrWhiteSpace(closureReason))
                throw new ArgumentException(
                    "Closure reason is required.", nameof(closureReason));
            if (string.IsNullOrWhiteSpace(closedByEmployeeID))
                throw new ArgumentException(
                    "ClosedByEmployeeID is required.", nameof(closedByEmployeeID));

            try
            {
                return 1 == _caseAccessor.CloseServiceReferralCase(
                    caseID, closureReason, closedByEmployeeID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error closing case.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-56 — Read single
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves a case by ID; throws if not found.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public ServiceReferralCase GetCaseById(int caseID)
        {
            if (caseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(caseID));

            ServiceReferralCase theCase;
            try
            {
                theCase = _caseAccessor.SelectServiceReferralCaseById(caseID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving case.", ex);
            }

            if (theCase == null)
                throw new InvalidOperationException(
                    $"Case with ID {caseID} was not found.");

            return theCase;
        }

        // =====================================================================
        // CRS-SYS-56 — Read caseload
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases currently assigned to the
        ///                   given employee.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> GetCasesByAssignedEmployee(
            string employeeID, bool includeClosed)
        {
            if (string.IsNullOrWhiteSpace(employeeID))
                throw new ArgumentException(
                    "EmployeeID cannot be null or empty.", nameof(employeeID));

            try
            {
                return _caseAccessor.SelectCasesByAssignedEmployee(
                    employeeID, includeClosed);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error retrieving cases for employee.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-60 — Client history
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all historical cases for a given client.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> GetCasesByClient(string clientUserID)
        {
            if (string.IsNullOrWhiteSpace(clientUserID))
                throw new ArgumentException(
                    "ClientUserID cannot be null or empty.", nameof(clientUserID));

            try
            {
                return _caseAccessor.SelectCasesByClient(clientUserID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error retrieving client case history.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-56 supervisor / CRS-SYS-61 — All cases
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases across all employees.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> GetAllCases(bool includeClosed)
        {
            try
            {
                return _caseAccessor.SelectAllServiceReferralCases(includeClosed);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving all cases.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-61 — Report
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns grouped case counts by type/status/priority.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseReportRow> GetCaseReport(
            DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue && endDate.HasValue && endDate.Value < startDate.Value)
                throw new ArgumentException(
                    "endDate cannot be before startDate.", nameof(endDate));

            try
            {
                return _caseAccessor.SelectServiceReferralCaseReport(startDate, endDate);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Error generating case report.", ex);
            }
        }

        // =====================================================================
        // CRS-SYS-57 — Progress notes
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Adds a progress note to a case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int AddCaseNote(ServiceReferralCaseNote note)
        {
            if (note == null)
                throw new ArgumentNullException(nameof(note));
            if (note.CaseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(note));
            if (string.IsNullOrWhiteSpace(note.AuthorEmployeeID))
                throw new ArgumentException(
                    "AuthorEmployeeID is required.", nameof(note));
            if (string.IsNullOrWhiteSpace(note.NoteText))
                throw new ArgumentException(
                    "NoteText cannot be empty.", nameof(note));

            try
            {
                return _caseAccessor.InsertServiceReferralCaseNote(note);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error adding progress note.", ex);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all progress notes for a case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseNote> GetNotesByCase(int caseID)
        {
            if (caseID < 0)
                throw new ArgumentException(
                    "CaseID must be non-negative.", nameof(caseID));

            try
            {
                return _caseAccessor.SelectNotesByCase(caseID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving notes.", ex);
            }
        }
    }
}

using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Logic-layer interface for the Service Referral Case
    ///                   feature. Serves the Employee-actor scope only
    ///                   (CRS-SYS-55 through CRS-SYS-61). This is a separate
    ///                   interface from IReferralManager — the two features
    ///                   operate on different tables and different actors.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public interface IServiceReferralCaseManager
    {
        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Creates a new case. Used by CRS-SYS-55.
        ///                   Validates required fields before calling the accessor.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <exception cref="ArgumentException">Required field missing</exception>
        int CreateCase(ServiceReferralCase theCase);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Updates editable fields of an existing case.
        ///                   Used by CRS-SYS-57.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <returns>True if updated</returns>
        bool UpdateCase(ServiceReferralCase theCase);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Assigns a case to an employee / provider /
        ///                   service list. Used by CRS-SYS-59.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <returns>True if assigned</returns>
        bool AssignCase(
            int caseID,
            string assignedEmployeeID,
            string assignedServiceProviderID,
            int? assignedServiceListID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Closes a case. Used by CRS-SYS-58.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <returns>True if the case was closed by this call (false if already closed)</returns>
        bool CloseCase(int caseID, string closureReason, string closedByEmployeeID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves a single case by ID. Used by CRS-SYS-56,
        ///                   CRS-SYS-57, CRS-SYS-58.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <exception cref="ArgumentException">caseID is negative</exception>
        /// <exception cref="InvalidOperationException">Case not found</exception>
        ServiceReferralCase GetCaseById(int caseID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases assigned to an employee. Used
        ///                   by CRS-SYS-56.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <exception cref="ArgumentException">employeeID is null/empty</exception>
        List<ServiceReferralCase> GetCasesByAssignedEmployee(
            string employeeID, bool includeClosed);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases (including closed) for a
        ///                   client. Used by CRS-SYS-60.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <exception cref="ArgumentException">clientUserID is null/empty</exception>
        List<ServiceReferralCase> GetCasesByClient(string clientUserID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Supervisor view — retrieves all cases. Access
        ///                   should be gated to Admin/Manager/Coordinator
        ///                   roles by the caller. Used by CRS-SYS-56
        ///                   supervisor variant and CRS-SYS-61.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        List<ServiceReferralCase> GetAllCases(bool includeClosed);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns grouped case counts for the CRS-SYS-61
        ///                   report view.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        List<ServiceReferralCaseReportRow> GetCaseReport(
            DateTime? startDate, DateTime? endDate);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Adds a progress note to a case. Used by CRS-SYS-57.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <returns>New NoteID</returns>
        int AddCaseNote(ServiceReferralCaseNote note);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all progress notes for a case. Used by
        ///                   CRS-SYS-57 and the case detail page.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        List<ServiceReferralCaseNote> GetNotesByCase(int caseID);
    }
}

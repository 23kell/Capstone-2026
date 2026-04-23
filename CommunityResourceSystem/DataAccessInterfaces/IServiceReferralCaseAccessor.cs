using DataDomain;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Data-access interface for the Service Referral Case
    ///                   feature. Serves the Employee-actor scope only
    ///                   (CRS-SYS-55 through CRS-SYS-61). This is a separate
    ///                   interface from IReferralAccessor — the two features
    ///                   operate on different tables and different actors,
    ///                   but may be linked via the nullable
    ///                   SourceRecipientReferralID foreign key.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public interface IServiceReferralCaseAccessor
    {
        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Creates a new case and returns the new CaseID.
        ///                   Calls sp_insert_service_referral_case. The SP
        ///                   auto-sets Status to 'InProgress' when an
        ///                   AssignedEmployeeID is supplied, otherwise 'Open'.
        ///                   Used by CRS-SYS-55.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="theCase">The case to insert</param>
        /// <returns>Newly generated CaseID</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        int InsertServiceReferralCase(ServiceReferralCase theCase);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Updates an existing case's editable fields by
        ///                   CaseID. Does not modify closure fields — use
        ///                   CloseServiceReferralCase for that. Used by
        ///                   CRS-SYS-57.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="theCase">The case with updated field values</param>
        /// <returns>Rows affected (typically 1)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        int UpdateServiceReferralCase(ServiceReferralCase theCase);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Assigns (or re-assigns) a case to an employee,
        ///                   service provider, and/or service list. Any of
        ///                   the three assignment parameters may be null.
        ///                   Used by CRS-SYS-59.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="caseID">Case to reassign</param>
        /// <param name="assignedEmployeeID">Employee to assign to (nullable)</param>
        /// <param name="assignedServiceProviderID">Provider to assign to (nullable)</param>
        /// <param name="assignedServiceListID">ServiceList ID to assign to (nullable)</param>
        /// <returns>Rows affected (typically 1)</returns>
        int AssignServiceReferralCase(
            int caseID,
            string assignedEmployeeID,
            string assignedServiceProviderID,
            int? assignedServiceListID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Closes a case. Sets Status='Closed', stamps
        ///                   ClosedDate, ClosureReason, and ClosedByEmployeeID.
        ///                   Idempotent: if the case is already closed, zero
        ///                   rows are affected. Used by CRS-SYS-58.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="caseID">Case to close</param>
        /// <param name="closureReason">Reason text</param>
        /// <param name="closedByEmployeeID">Employee performing the closure</param>
        /// <returns>Rows affected (1 on success, 0 if already closed)</returns>
        int CloseServiceReferralCase(
            int caseID, string closureReason, string closedByEmployeeID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves a single case by CaseID. Used by
        ///                   CRS-SYS-56 (detail), 57 (update), 58 (close).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="caseID">Case to retrieve</param>
        /// <returns>The case, or null if not found</returns>
        ServiceReferralCase SelectServiceReferralCaseById(int caseID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases currently assigned to a
        ///                   specific employee. Used by CRS-SYS-56 (Employee:
        ///                   View All Assigned Referrals). Unlike the
        ///                   Recipient equivalent, this filters on
        ///                   AssignedEmployeeID — not CreatedByEmployeeID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="employeeID">Employee whose caseload to retrieve</param>
        /// <param name="includeClosed">Whether to include closed cases</param>
        /// <returns>List of cases (empty if none)</returns>
        List<ServiceReferralCase> SelectCasesByAssignedEmployee(
            string employeeID, bool includeClosed);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases (open and closed) for a
        ///                   specific client, newest first. Used by CRS-SYS-60
        ///                   (Track Referral History of Each Client).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="clientUserID">Client whose history to retrieve</param>
        /// <returns>List of cases (empty if none)</returns>
        List<ServiceReferralCase> SelectCasesByClient(string clientUserID);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all cases regardless of assignment —
        ///                   supervisor view. Access should be restricted at
        ///                   the manager layer to Admin/Manager roles. Used
        ///                   by CRS-SYS-56 supervisor variant and CRS-SYS-61
        ///                   (reports).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="includeClosed">Whether to include closed cases</param>
        /// <returns>List of all cases</returns>
        List<ServiceReferralCase> SelectAllServiceReferralCases(bool includeClosed);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves grouped case counts for the report
        ///                   page. Rows are grouped by (ReferralType, Status,
        ///                   Priority) with a Count column. Date filters
        ///                   apply to OpenedDate. Used by CRS-SYS-61.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <param name="startDate">Optional earliest OpenedDate</param>
        /// <param name="endDate">Optional latest OpenedDate</param>
        /// <returns>Report rows</returns>
        List<ServiceReferralCaseReportRow> SelectServiceReferralCaseReport(
            System.DateTime? startDate, System.DateTime? endDate);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Inserts a progress note on a case. Returns the
        ///                   new NoteID. Used by CRS-SYS-57.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        int InsertServiceReferralCaseNote(ServiceReferralCaseNote note);

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves all progress notes for a case, newest
        ///                   first. Used by CRS-SYS-57 and the case detail page.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        List<ServiceReferralCaseNote> SelectNotesByCase(int caseID);
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Row shape for the CRS-SYS-61 report SP. Lives here
    ///                   next to IServiceReferralCaseAccessor because it is
    ///                   a pure transport type — one grouped count row.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseReportRow
    {
        public string ReferralType { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public int CaseCount { get; set; }
    }
}

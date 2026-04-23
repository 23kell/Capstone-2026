using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Interface for ServiceProviderApplication data access operations.
    ///                     Defines the contract for all CRRRUD operations on the
    ///                     ServiceProviderApplication table.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public interface IServiceProviderApplicationAccessor
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts a new ServiceProviderApplication with Status = Pending.
        ///                     Calls: sp_insert_service_provider_application
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="application">Populated ServiceProviderApplication object</param>
        /// <returns>The new ApplicationID assigned by the database</returns>
        int InsertServiceProviderApplication(ServiceProviderApplication application);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves all applications with Status = Pending,
        ///                     ordered oldest first.
        ///                     Calls: sp_select_service_provider_applications_pending
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <returns>List of pending applications; empty list if none found</returns>
        List<ServiceProviderApplication> SelectPendingApplications();

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves all applications optionally filtered by status.
        ///                     Passing null returns all applications regardless of status.
        ///                     Calls: sp_select_service_provider_applications_by_status
        ///                     CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="status">Pending, Approved, Denied, or null for all</param>
        /// <returns>List of matching applications; empty list if none found</returns>
        List<ServiceProviderApplication> SelectApplicationsByStatus(string status = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves a single application by ApplicationID.
        ///                     Calls: sp_select_service_provider_application_by_id
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">The integer ID of the application</param>
        /// <returns>ServiceProviderApplication object, or null if not found</returns>
        ServiceProviderApplication SelectApplicationByID(int applicationID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approves an application and inserts the applicant into the
        ///                     live ServiceProvider table within a single transaction.
        ///                     Calls: sp_approve_service_provider_application
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">ID of the application to approve</param>
        /// <param name="reviewedByUserID">UserID of the approving admin</param>
        /// <param name="newProviderID">Generated ProviderID for the new ServiceProvider record</param>
        /// <param name="reviewNotes">Optional notes from the admin</param>
        /// <returns>1 on success, 0 if application not found or not Pending, -1 on error</returns>
        int ApproveApplication(int applicationID, string reviewedByUserID,
                               string newProviderID, string reviewNotes = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denies an application and records the denial reason.
        ///                     Does NOT touch the ServiceProvider table.
        ///                     Calls: sp_deny_service_provider_application
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">ID of the application to deny</param>
        /// <param name="reviewedByUserID">UserID of the denying admin</param>
        /// <param name="reviewNotes">Optional notes explaining the denial</param>
        /// <returns>1 on success, 0 if application not found or not Pending</returns>
        int DenyApplication(int applicationID, string reviewedByUserID,
                            string reviewNotes = null);
    }
}
using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Logic layer interface for ServiceProviderApplication operations.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public interface IServiceProviderApplicationManager
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Validates the application fields and submits it to the
        ///                     database with Status = Pending.
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="application">Populated application object from the presentation layer</param>
        /// <returns>The assigned ApplicationID on success</returns>
        /// <exception cref="System.ArgumentException">Required field is missing or invalid</exception>
        int SubmitApplication(ServiceProviderApplication application);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all applications currently awaiting admin review.
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <returns>List of pending applications; empty list if none</returns>
        List<ServiceProviderApplication> GetPendingApplications();

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all applications optionally filtered by status.
        ///                     Null or empty status returns all applications.
        ///                     CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="status">Pending, Approved, Denied, or null for all</param>
        /// <returns>Filtered list of applications; empty list if none match</returns>
        List<ServiceProviderApplication> GetApplicationsByStatus(string status = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves a single application by its ApplicationID.
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">The integer ID of the application</param>
        /// <returns>The application, or null if not found</returns>
        ServiceProviderApplication GetApplicationByID(int applicationID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approves an application, generates a new ProviderID, and
        ///                     inserts the applicant's organization into the live
        ///                     ServiceProvider table within a single transaction.
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">ID of the application to approve</param>
        /// <param name="reviewedByUserID">UserID of the approving admin</param>
        /// <param name="reviewNotes">Optional notes from the admin</param>
        /// <returns>True on success</returns>
        /// <exception cref="System.InvalidOperationException">Application not found or not Pending</exception>
        bool ApproveApplication(int applicationID, string reviewedByUserID,
                                string reviewNotes = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denies an application and records the denial reason.
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="applicationID">ID of the application to deny</param>
        /// <param name="reviewedByUserID">UserID of the denying admin</param>
        /// <param name="reviewNotes">Optional notes explaining the denial</param>
        /// <returns>True on success</returns>
        /// <exception cref="System.InvalidOperationException">Application not found or not Pending</exception>
        bool DenyApplication(int applicationID, string reviewedByUserID,
                             string reviewNotes = null);
    }
}
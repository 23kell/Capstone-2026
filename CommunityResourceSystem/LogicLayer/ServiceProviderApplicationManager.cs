using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Business logic for the Service Provider Application workflow.
    ///                     Handles validation, ProviderID generation, delegation
    ///                     to the DAL accessor, and applicant notifications.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    ///                     CRS-SYS-110 — Notify Applicant of Application Decision
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Added INotificationManager dependency and notification
    ///                     calls in ApproveApplication and DenyApplication.
    ///                     Added default no-arg constructor following n-tier pattern.
    /// Last Updated By:    Cameron Bredberg
    /// Last Updated:       04/24/2026
    /// What Was Changed:   Updated catch blocks to throw useful messages
    /// </summary>
    public class ServiceProviderApplicationManager : IServiceProviderApplicationManager
    {
        private readonly IServiceProviderApplicationAccessor _accessor;
        private readonly INotificationManager _notificationManager;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Default constructor — creates its own real accessor and
        ///                     notification manager instances. Used by the presentation
        ///                     layer (WPF and ASP.NET Core web).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Added NotificationManager instantiation for CRS-SYS-110.
        /// </summary>
        public ServiceProviderApplicationManager()
        {
            _accessor = new ServiceProviderApplicationAccessor();
            _notificationManager = new NotificationManager();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Overloaded constructor with dependency injection.
        ///                     Used by unit tests — pass fake accessors for isolation.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Added INotificationManager parameter for CRS-SYS-110.
        /// </summary>
        public ServiceProviderApplicationManager(
            IServiceProviderApplicationAccessor accessor,
            INotificationManager notificationManager)
        {
            _accessor = accessor
                ?? throw new ArgumentNullException(nameof(accessor));
            _notificationManager = notificationManager
                ?? throw new ArgumentNullException(nameof(notificationManager));
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Validates all required fields on the application object
        ///                     and calls the accessor to insert with Status = Pending.
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int SubmitApplication(ServiceProviderApplication application)
        {
            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

            if (string.IsNullOrWhiteSpace(application.UserID))
            {
                throw new ArgumentException("User ID is required.");
            }

            if (string.IsNullOrWhiteSpace(application.OrganizationName))
            {
                throw new ArgumentException("Organization Name is required.");
            }

            if (string.IsNullOrWhiteSpace(application.ContactName))
            {
                throw new ArgumentException("Contact Name is required.");
            }

            if (string.IsNullOrWhiteSpace(application.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(application.PhoneNumber))
            {
                throw new ArgumentException("Phone Number is required.");
            }

            if (string.IsNullOrWhiteSpace(application.Address))
            {
                throw new ArgumentException("Address is required.");
            }

            if (string.IsNullOrWhiteSpace(application.City))
            {
                throw new ArgumentException("City is required.");
            }

            if (string.IsNullOrWhiteSpace(application.State))
            {
                throw new ArgumentException("State is required.");
            }

            if (string.IsNullOrWhiteSpace(application.ZipCode))
            {
                throw new ArgumentException("Zip Code is required.");
            }

            if (string.IsNullOrWhiteSpace(application.ServiceType))
            {
                throw new ArgumentException("Service Type is required.");
            }

            var validTypes = new[] { "Appointment", "Walk-in", "Emergency", "Classroom", "Group" };
            bool typeValid = false;

            foreach (var validType in validTypes)
            {
                if (validType.Equals(application.ServiceType, StringComparison.OrdinalIgnoreCase))
                {
                    typeValid = true;
                    break;
                }
            }

            if (!typeValid)
            {
                throw new ArgumentException(
                    "Service Type must be: Appointment, Walk-in, Emergency, Classroom, or Group.");
            }

            int newID = 0;

            try
            {
                newID = _accessor.InsertServiceProviderApplication(application);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occured submitting the application.", ex);
            }

            return newID;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all applications awaiting admin review.
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Cameron Bredberg
        /// Last Updated:       04/24/2026
        /// What Was Changed:   Updated catch block to throw useful message
        /// </summary>
        public List<ServiceProviderApplication> GetPendingApplications()
        {
            List<ServiceProviderApplication> applications = null;

            try
            {
                applications = _accessor.SelectPendingApplications();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occured retrieving pending applications.", ex);
            }

            return applications;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns applications filtered by status. Null returns all.
        ///                     CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
        /// Last Updated By:    Cameron Bredberg
        /// Last Updated:       04/24/2026
        /// What Was Changed:   Updated catch block to throw useful message
        /// </summary>
        public List<ServiceProviderApplication> GetApplicationsByStatus(string status = null)
        {
            List<ServiceProviderApplication> applications = null;

            try
            {
                applications = _accessor.SelectApplicationsByStatus(status);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occured retreiving applications by status.", ex);
            }

            return applications;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves a single application by ApplicationID.
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Cameron Bredberg
        /// Last Updated:       04/24/2026
        /// What Was Changed:   Updated catch block to throw useful message
        /// </summary>
        public ServiceProviderApplication GetApplicationByID(int applicationID)
        {
            ServiceProviderApplication application = null;

            try
            {
                application = _accessor.SelectApplicationByID(applicationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occured retreiving the application.", ex);
            }

            return application;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Generates a new ProviderID and calls the accessor to
        ///                     approve the application and insert into ServiceProvider
        ///                     within a single database transaction.
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool ApproveApplication(int applicationID, string reviewedByUserID,
                                       string reviewNotes = null)
        {
            if (string.IsNullOrWhiteSpace(reviewedByUserID))
            {
                throw new ArgumentException("Reviewed By User ID is required.");
            }

            // Generate a new ProviderID using a GUID to match the NEWID() pattern
            // used by the rest of the ServiceProvider table
            string newProviderID = Guid.NewGuid().ToString();

            int result = 0;

            try
            {
                result = _accessor.ApproveApplication(
                    applicationID, reviewedByUserID, newProviderID, reviewNotes);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (result == 0)
            {
                throw new InvalidOperationException(
                    "Application could not be approved. It may not exist or may already be reviewed.");
            }

            if (result == -1)
            {
                throw new InvalidOperationException(
                    "Approval failed during database transaction. " +
                    "The organization may already exist in the system.");
            }

            // CRS-SYS-110 — Notify the applicant of the decision
            // Retrieve the application to get the UserID and OrganizationName
            try
            {
                var application = _accessor.SelectApplicationByID(applicationID);
                if (application != null)
                {
                    _notificationManager.NotifyApplicationApproved(
                        application.UserID, application.OrganizationName);
                }
            }
            catch (Exception)
            {
                // Notification failure should not roll back the approval —
                // log and continue rather than surfacing to the user
            }

            return true;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Validates inputs and calls the accessor to deny the
        ///                     application and record the denial reason.
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool DenyApplication(int applicationID, string reviewedByUserID,
                                    string reviewNotes = null)
        {
            if (string.IsNullOrWhiteSpace(reviewedByUserID))
            {
                throw new ArgumentException("Reviewed By User ID is required.");
            }

            int rows = 0;

            try
            {
                rows = _accessor.DenyApplication(applicationID, reviewedByUserID, reviewNotes);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Application could not be denied. It may not exist or may already be reviewed.");
            }

            // CRS-SYS-110 — Notify the applicant of the decision
            try
            {
                var application = _accessor.SelectApplicationByID(applicationID);
                if (application != null)
                {
                    _notificationManager.NotifyApplicationDenied(
                        application.UserID, application.OrganizationName, reviewNotes);
                }
            }
            catch (Exception)
            {
                // Notification failure should not roll back the denial
            }

            return true;
        }
    }
}
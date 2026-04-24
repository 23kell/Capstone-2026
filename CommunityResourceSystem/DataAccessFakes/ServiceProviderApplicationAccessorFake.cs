using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            In-memory fake accessor for ServiceProviderApplication.
    ///                     Used by unit tests in the LogicLayerTests project.
    ///                     Pre-seeded with three applications covering all three
    ///                     workflow states (Pending, Approved, Denied).
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ServiceProviderApplicationAccessorFake : IServiceProviderApplicationAccessor
    {
        private List<ServiceProviderApplication> _applications;
        private int _nextID = 4;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Initializes the fake with three pre-seeded applications:
        ///                     ID 1 — Pending
        ///                     ID 2 — Approved
        ///                     ID 3 — Denied
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ServiceProviderApplicationAccessorFake()
        {
            _applications = new List<ServiceProviderApplication>
            {
                new ServiceProviderApplication
                {
                    ApplicationID    = 1,
                    UserID           = "11111111-1111-1111-1111-111111111111",
                    OrganizationName = "Linn County Mental Health Alliance",
                    ContactName      = "Patricia Norwood",
                    Email            = "p.norwood@lcmha.org",
                    PhoneNumber      = "(319) 555-0411",
                    Address          = "800 Blairs Ferry Rd",
                    City             = "Cedar Rapids",
                    State            = "Iowa",
                    ZipCode          = "52402",
                    ServiceType      = "Appointment",
                    Description      = "Free and low-cost mental health counseling.",
                    Website          = "https://www.lcmha.org",
                    OperatingHours   = "Mon-Fri 8am-6pm",
                    Status           = "Pending",
                    SubmittedAt      = DateTime.Now.AddDays(-1),
                    UpdatedAt        = DateTime.Now.AddDays(-1)
                },
                new ServiceProviderApplication
                {
                    ApplicationID    = 2,
                    UserID           = "22222222-2222-2222-2222-222222222222",
                    OrganizationName = "Marion Community Kitchen",
                    ContactName      = "James Tillman",
                    Email            = "j.tillman@marioncooks.org",
                    PhoneNumber      = "(319) 555-0522",
                    Address          = "1100 7th Ave",
                    City             = "Marion",
                    State            = "Iowa",
                    ZipCode          = "52302",
                    ServiceType      = "Walk-in",
                    Description      = "Hot meals served daily.",
                    Status           = "Approved",
                    ReviewedByUserID = "admin-001",
                    ReviewedAt       = DateTime.Now.AddDays(-2),
                    SubmittedAt      = DateTime.Now.AddDays(-5),
                    UpdatedAt        = DateTime.Now.AddDays(-2)
                },
                new ServiceProviderApplication
                {
                    ApplicationID    = 3,
                    UserID           = "33333333-3333-3333-3333-333333333333",
                    OrganizationName = "Cedar Valley Tutoring Network",
                    ContactName      = "Susan Park",
                    Email            = "s.park@cvtn.org",
                    PhoneNumber      = "(319) 555-0633",
                    Address          = "2200 College Dr",
                    City             = "Cedar Rapids",
                    State            = "Iowa",
                    ZipCode          = "52403",
                    ServiceType      = "Classroom",
                    Description      = "Free GED preparation classes.",
                    Status           = "Denied",
                    ReviewNotes      = "Service area not within supported region.",
                    ReviewedByUserID = "admin-001",
                    ReviewedAt       = DateTime.Now.AddDays(-8),
                    SubmittedAt      = DateTime.Now.AddDays(-10),
                    UpdatedAt        = DateTime.Now.AddDays(-8)
                }
            };
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Adds a new application to the in-memory list and assigns
        ///                     the next sequential ID. Returns the new ApplicationID.
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int InsertServiceProviderApplication(ServiceProviderApplication application)
        {
            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

            application.ApplicationID = _nextID++;
            application.Status = "Pending";
            application.SubmittedAt = DateTime.Now;
            application.UpdatedAt = DateTime.Now;
            _applications.Add(application);

            return application.ApplicationID;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all applications with Status = Pending.
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<ServiceProviderApplication> SelectPendingApplications()
        {
            return _applications
                .Where(a => a.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.SubmittedAt)
                .ToList();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all applications optionally filtered by status.
        ///                     Null status returns all records.
        ///                     CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<ServiceProviderApplication> SelectApplicationsByStatus(string status = null)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return _applications.OrderBy(a => a.SubmittedAt).ToList();
            }

            return _applications
                .Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.SubmittedAt)
                .ToList();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a single application by ApplicationID, or null.
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ServiceProviderApplication SelectApplicationByID(int applicationID)
        {
            return _applications.FirstOrDefault(a => a.ApplicationID == applicationID);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approves the application, sets Status to Approved, and
        ///                     simulates the ServiceProvider insert by doing nothing
        ///                     (no live ServiceProvider list in the fake).
        ///                     Returns 1 on success, 0 if not found or not Pending.
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int ApproveApplication(int applicationID, string reviewedByUserID,
                                      string newProviderID, string reviewNotes = null)
        {
            var application = _applications.FirstOrDefault(
                a => a.ApplicationID == applicationID
                     && a.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase));

            if (application == null)
            {
                return 0;
            }

            application.Status = "Approved";
            application.ReviewedByUserID = reviewedByUserID;
            application.ReviewNotes = reviewNotes;
            application.ReviewedAt = DateTime.Now;
            application.UpdatedAt = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denies the application and records denial notes.
        ///                     Returns 1 on success, 0 if not found or not Pending.
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int DenyApplication(int applicationID, string reviewedByUserID,
                                   string reviewNotes = null)
        {
            var application = _applications.FirstOrDefault(
                a => a.ApplicationID == applicationID
                     && a.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase));

            if (application == null)
            {
                return 0;
            }

            application.Status = "Denied";
            application.ReviewedByUserID = reviewedByUserID;
            application.ReviewNotes = reviewNotes;
            application.ReviewedAt = DateTime.Now;
            application.UpdatedAt = DateTime.Now;

            return 1;
        }
    }
}
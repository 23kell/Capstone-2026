using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
namespace LogicLayerTests
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Unit tests for ServiceProviderApplicationManager.
    ///                     Uses ServiceProviderApplicationAccessorFake for isolation.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [TestClass]
    public class ServiceProviderApplicationManagerTests
    {
        private IServiceProviderApplicationManager _manager;
        private NotificationManagerFake _notificationFake;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Wires up a fresh fake accessor, fake notification manager,
        ///                     and manager before each test.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Updated to pass both fakes to the two-arg constructor
        ///                     after INotificationManager was added for CRS-SYS-110.
        ///                     Stores a reference to _notificationFake so tests can
        ///                     inspect CapturedApprovals and CapturedDenials.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _notificationFake = new NotificationManagerFake();
            _manager = new ServiceProviderApplicationManager(
                new ServiceProviderApplicationAccessorFake(),
                _notificationFake);
        }

        // =========================================================
        // CRS-SP-81 — SubmitApplication
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            A valid application should return a positive ApplicationID.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void SubmitApplication_ValidApplication_ReturnsPositiveID()
        {
            var application = new ServiceProviderApplication
            {
                UserID = "44444444-4444-4444-4444-444444444444",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "test@testorg.org",
                PhoneNumber = "(319) 555-0999",
                Address = "999 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in",
                Description = "Test description."
            };

            int result = _manager.SubmitApplication(application);

            Assert.IsTrue(result > 0);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            A null application object should throw ArgumentNullException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SubmitApplication_NullApplication_ThrowsArgumentNullException()
        {
            _manager.SubmitApplication(null);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            A missing OrganizationName should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SubmitApplication_MissingOrganizationName_ThrowsArgumentException()
        {
            var application = new ServiceProviderApplication
            {
                UserID = "44444444-4444-4444-4444-444444444444",
                ContactName = "Test Contact",
                Email = "test@testorg.org",
                PhoneNumber = "(319) 555-0999",
                Address = "999 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            _manager.SubmitApplication(application);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            An invalid ServiceType should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SubmitApplication_InvalidServiceType_ThrowsArgumentException()
        {
            var application = new ServiceProviderApplication
            {
                UserID = "44444444-4444-4444-4444-444444444444",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "test@testorg.org",
                PhoneNumber = "(319) 555-0999",
                Address = "999 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "InvalidType"
            };

            _manager.SubmitApplication(application);
        }

        // =========================================================
        // CRS-SYS-104 — GetPendingApplications
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            The fake is seeded with one Pending application (ID 1).
        ///                     GetPendingApplications should return exactly one result.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetPendingApplications_FakeHasOnePending_ReturnsOneResult()
        {
            var results = _manager.GetPendingApplications();

            Assert.AreEqual(1, results.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            All returned applications should have Status = Pending.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetPendingApplications_AllReturnedApplicationsArePending()
        {
            var results = _manager.GetPendingApplications();

            foreach (var app in results)
            {
                Assert.AreEqual("Pending", app.Status);
            }
        }

        // =========================================================
        // CRS-SYS-104 — GetApplicationsByStatus
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Null status should return all three seeded applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetApplicationsByStatus_NullStatus_ReturnsAllApplications()
        {
            var results = _manager.GetApplicationsByStatus(null);

            Assert.AreEqual(3, results.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Filtering by Denied should return exactly one result.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetApplicationsByStatus_DeniedStatus_ReturnsOneDeniedApplication()
        {
            var results = _manager.GetApplicationsByStatus("Denied");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Denied", results[0].Status);
        }

        // =========================================================
        // CRS-SYS-105 — GetApplicationByID
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Requesting ApplicationID 1 should return the Pending application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetApplicationByID_ValidID_ReturnsCorrectApplication()
        {
            var result = _manager.GetApplicationByID(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.ApplicationID);
            Assert.AreEqual("Linn County Mental Health Alliance", result.OrganizationName);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Requesting a nonexistent ID should return null.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetApplicationByID_InvalidID_ReturnsNull()
        {
            var result = _manager.GetApplicationByID(9999);

            Assert.IsNull(result);
        }

        // =========================================================
        // CRS-SYS-106 — ApproveApplication
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approving the Pending application (ID 1) should return true.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void ApproveApplication_ValidPendingApplication_ReturnsTrue()
        {
            bool result = _manager.ApproveApplication(1, "admin-001", "Looks good.");

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            After approval, Status on the application should be Approved.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void ApproveApplication_ValidPendingApplication_StatusBecomesApproved()
        {
            _manager.ApproveApplication(1, "admin-001");

            var updated = _manager.GetApplicationByID(1);
            Assert.AreEqual("Approved", updated.Status);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Attempting to approve an already-Approved application
        ///                     should throw InvalidOperationException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ApproveApplication_AlreadyApproved_ThrowsInvalidOperationException()
        {
            _manager.ApproveApplication(2, "admin-001");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Missing reviewedByUserID should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ApproveApplication_MissingReviewerID_ThrowsArgumentException()
        {
            _manager.ApproveApplication(1, "");
        }

        // =========================================================
        // CRS-SYS-106 — DenyApplication
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denying the Pending application (ID 1) should return true.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void DenyApplication_ValidPendingApplication_ReturnsTrue()
        {
            bool result = _manager.DenyApplication(1, "admin-001", "Outside service region.");

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            After denial, Status on the application should be Denied.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void DenyApplication_ValidPendingApplication_StatusBecomesDenied()
        {
            _manager.DenyApplication(1, "admin-001", "Outside service region.");

            var updated = _manager.GetApplicationByID(1);
            Assert.AreEqual("Denied", updated.Status);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Attempting to deny an already-Denied application
        ///                     should throw InvalidOperationException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void DenyApplication_AlreadyDenied_ThrowsInvalidOperationException()
        {
            _manager.DenyApplication(3, "admin-001", "Duplicate denial.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Missing reviewedByUserID should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void DenyApplication_MissingReviewerID_ThrowsArgumentException()
        {
            _manager.DenyApplication(1, null);
        }

        // =========================================================
        // CRS-SYS-110 — Notification assertions
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approving application (ID 1) should fire exactly one
        ///                     approval notification captured in the fake.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void ApproveApplication_ValidApplication_FiresApprovalNotification()
        {
            _manager.ApproveApplication(1, "admin-001");

            Assert.AreEqual(1, _notificationFake.CapturedApprovals.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            The approval notification should carry the correct
        ///                     organization name from the application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void ApproveApplication_ValidApplication_NotificationContainsOrgName()
        {
            _manager.ApproveApplication(1, "admin-001");

            Assert.AreEqual(
                "Linn County Mental Health Alliance",
                _notificationFake.CapturedApprovals[0].OrgName);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denying application (ID 1) should fire exactly one
        ///                     denial notification captured in the fake.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void DenyApplication_ValidApplication_FiresDenialNotification()
        {
            _manager.DenyApplication(1, "admin-001", "Outside service region.");

            Assert.AreEqual(1, _notificationFake.CapturedDenials.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            The denial notification should carry the review notes.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void DenyApplication_ValidApplication_NotificationContainsReviewNotes()
        {
            _manager.DenyApplication(1, "admin-001", "Outside service region.");

            Assert.AreEqual(
                "Outside service region.",
                _notificationFake.CapturedDenials[0].Notes);
        }
    }
}
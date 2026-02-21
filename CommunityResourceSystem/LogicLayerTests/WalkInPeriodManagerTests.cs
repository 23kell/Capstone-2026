using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DataAccessFakes;
using DataAccessInterfaces;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Unit tests for WalkInPeriodManager
    ///         Tests all CRRRUD operations using TDD Red-Green-Refactor
    ///
    ///         User Stories Covered:
    ///         CRS-SP-13: Create Walk-in Period tests
    ///         CRS-SP-14: View All Walk-in Periods tests
    ///         CRS-SP-15: Filter Walk-in Periods tests
    ///         CRS-SP-16: View Detail Walk-in Period tests
    ///         CRS-SP-17: Modify Walk-in Period tests
    ///         CRS-SP-18: Deactivate Walk-in Period tests
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class WalkInPeriodManagerTests
    {
        private IWalkInPeriodManager _manager;
        private WalkInPeriodAccessorFake _accessorFake;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Initializes test dependencies with fake accessor
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new WalkInPeriodAccessorFake();
            _manager = new WalkInPeriodManager(_accessorFake);
        }

        // ========================================
        // HELPER METHOD - Creates a valid test WalkInPeriod
        // ========================================

        private WalkInPeriod CreateValidTestPeriod()
        {
            return new WalkInPeriod
            {
                ProviderID = "47474747-4747-4747-4747-474747474747",
                WalkInServiceType = "General Medical Consultation",
                ServiceName = "Test Walk-in Period",
                ServiceDescription = "Test description",
                ServiceDate = DateTime.Today.AddDays(7),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0),
                MaxCapacity = 20,
                SimultaneousClients = 5,
                UrgencyLevel = "Standard",
                AppointmentLocation = "Test Location",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52401",
                Phone = "(319) 555-0100",
                Email = "test@test.org"
            };
        }

        // ========================================
        // CRS-SP-13: CREATE WALK-IN PERIOD TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating a valid new walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCreateWalkInPeriod_CreatesNewPeriod()
        {
            // Arrange
            var newPeriod = CreateValidTestPeriod();

            // Act
            var result = _manager.CreateWalkInPeriod(newPeriod);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.PeriodID), "PeriodID should be generated");
            Assert.IsTrue(result.PeriodID.StartsWith("WI-TEST-"), "PeriodID should use test format");
            Assert.AreEqual("Test Walk-in Period", result.ServiceName);
            Assert.AreEqual(20, result.MaxCapacity);
            Assert.AreEqual(0, result.CurrentClients);
            Assert.IsTrue(result.Active, "New period should be active");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws on null input
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestCreateWalkInPeriod_ThrowsOnNullPeriod()
        {
            // Arrange
            WalkInPeriod nullPeriod = null;

            // Act
            _manager.CreateWalkInPeriod(nullPeriod);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws on missing service name
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateWalkInPeriod_ThrowsOnMissingServiceName()
        {
            // Arrange
            var period = CreateValidTestPeriod();
            period.ServiceName = null;

            // Act
            _manager.CreateWalkInPeriod(period);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws on missing provider ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateWalkInPeriod_ThrowsOnMissingProviderID()
        {
            // Arrange
            var period = CreateValidTestPeriod();
            period.ProviderID = null;

            // Act
            _manager.CreateWalkInPeriod(period);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws when EndTime is before StartTime
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateWalkInPeriod_ThrowsOnEndTimeBeforeStartTime()
        {
            // Arrange
            var period = CreateValidTestPeriod();
            period.StartTime = new TimeSpan(17, 0, 0);
            period.EndTime = new TimeSpan(9, 0, 0);

            // Act
            _manager.CreateWalkInPeriod(period);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws on invalid urgency level
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateWalkInPeriod_ThrowsOnInvalidUrgencyLevel()
        {
            // Arrange
            var period = CreateValidTestPeriod();
            period.UrgencyLevel = "InvalidLevel";

            // Act
            _manager.CreateWalkInPeriod(period);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test creating period throws on zero capacity
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateWalkInPeriod_ThrowsOnZeroCapacity()
        {
            // Arrange
            var period = CreateValidTestPeriod();
            period.MaxCapacity = 0;

            // Act
            _manager.CreateWalkInPeriod(period);

            // Assert - ExpectedException
        }

        // ========================================
        // CRS-SP-14: VIEW ALL WALK-IN PERIODS TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving all periods for provider with existing periods
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllWalkInPeriodsByProvider_ReturnsPeriodsForProvider()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetAllWalkInPeriodsByProvider(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 3, "Should return at least 3 periods for test provider");
            Assert.IsTrue(result.All(p => p.ProviderID.Equals(providerID)), "All periods should belong to provider");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving periods for provider with no periods returns empty list
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllWalkInPeriodsByProvider_ReturnsEmptyListForUnknownProvider()
        {
            // Arrange
            string unknownProviderID = "UNKNOWN-PROVIDER-ID";

            // Act
            var result = _manager.GetAllWalkInPeriodsByProvider(unknownProviderID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving periods throws on null provider ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetAllWalkInPeriodsByProvider_ThrowsOnNullProviderID()
        {
            // Act
            _manager.GetAllWalkInPeriodsByProvider(null);

            // Assert - ExpectedException
        }

        // ========================================
        // CRS-SP-15: FILTER WALK-IN PERIODS TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test filtering by service type
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_FiltersByServiceType()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetFilteredWalkInPeriods(
                providerID, walkInServiceType: "General Medical Consultation");

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 1);
            Assert.IsTrue(result.All(p =>
                p.WalkInServiceType.Equals("General Medical Consultation", StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test filtering by urgency level
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_FiltersByUrgencyLevel()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetFilteredWalkInPeriods(
                providerID, urgencyLevel: "Standard");

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.All(p => p.UrgencyLevel.Equals("Standard")));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test filtering by active status
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_FiltersByActiveStatus()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var activeResult = _manager.GetFilteredWalkInPeriods(providerID, active: true);
            var inactiveResult = _manager.GetFilteredWalkInPeriods(providerID, active: false);

            // Assert
            Assert.IsTrue(activeResult.All(p => p.Active));
            Assert.IsTrue(inactiveResult.All(p => !p.Active));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test filtering by date
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_FiltersByDate()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";
            DateTime targetDate = new DateTime(2025, 10, 8);

            // Act
            var result = _manager.GetFilteredWalkInPeriods(providerID, serviceDate: targetDate);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 1);
            Assert.IsTrue(result.All(p => p.ServiceDate.Date.Equals(targetDate.Date)));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test filtering with no filters returns all for provider
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_NoFiltersReturnsAll()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var filteredResult = _manager.GetFilteredWalkInPeriods(providerID);
            var allResult = _manager.GetAllWalkInPeriodsByProvider(providerID);

            // Assert
            Assert.AreEqual(allResult.Count, filteredResult.Count);
        }

        // ========================================
        // CRS-SP-16: VIEW DETAIL WALK-IN PERIOD TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving existing period by ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetWalkInPeriodById_ReturnsCorrectPeriod()
        {
            // Arrange
            string periodID = "WI-2025-0342";

            // Act
            var result = _manager.GetWalkInPeriodById(periodID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(periodID, result.PeriodID);
            Assert.AreEqual("Tuesday Afternoon Walk-in", result.ServiceName);
            Assert.AreEqual("General Medical Consultation", result.WalkInServiceType);
            Assert.AreEqual(20, result.MaxCapacity);
            Assert.AreEqual(17, result.CurrentClients);
            Assert.AreEqual("Community Health Center - Building A", result.AppointmentLocation);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving non-existent period throws
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestGetWalkInPeriodById_ThrowsOnNotFound()
        {
            // Act
            _manager.GetWalkInPeriodById("NONEXISTENT-ID");

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test retrieving period throws on null ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetWalkInPeriodById_ThrowsOnNullPeriodID()
        {
            // Act
            _manager.GetWalkInPeriodById(null);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test that detail view includes all expected data fields
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetWalkInPeriodById_IncludesAllDetailFields()
        {
            // Arrange
            string periodID = "WI-2025-0342";

            // Act
            var result = _manager.GetWalkInPeriodById(periodID);

            // Assert - Verify all detail fields from mockup are populated
            Assert.IsNotNull(result.ServiceAreas, "Service areas should be populated");
            Assert.IsNotNull(result.EligibilityRequirements, "Eligibility requirements should be populated");
            Assert.IsNotNull(result.BeforeInstructions, "Before instructions should be populated");
            Assert.IsNotNull(result.DuringInstructions, "During instructions should be populated");
            Assert.IsNotNull(result.AfterInstructions, "After instructions should be populated");
            Assert.IsNotNull(result.RecommendedArrivalWindow, "Recommended arrival window should be populated");
            Assert.IsNotNull(result.Phone, "Phone should be populated");
            Assert.AreEqual(348, result.TotalClientsServed);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test computed capacity properties
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetWalkInPeriodById_ComputedCapacityProperties()
        {
            // Arrange
            string periodID = "WI-2025-0342";

            // Act
            var result = _manager.GetWalkInPeriodById(periodID);

            // Assert
            Assert.AreEqual(3, result.AvailableSpots, "Should have 3 available spots (20 - 17)");
            Assert.AreEqual(85.0, result.CapacityPercentage, 0.1, "Should be 85% capacity");
            Assert.AreEqual(new TimeSpan(4, 0, 0), result.Duration, "Duration should be 4 hours");
        }

        // ========================================
        // CRS-SP-17: MODIFY WALK-IN PERIOD TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test successful update of walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestUpdateWalkInPeriod_UpdatesSuccessfully()
        {
            // Arrange
            var oldPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");
            var updatedPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");
            updatedPeriod.MaxCapacity = 25;
            updatedPeriod.ServiceName = "Updated Tuesday Walk-in";
            updatedPeriod.ModificationReason = "Increased capacity due to higher demand";

            // Act
            var result = _manager.UpdateWalkInPeriod(oldPeriod, updatedPeriod);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(25, result.MaxCapacity);
            Assert.AreEqual("Updated Tuesday Walk-in", result.ServiceName);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test update throws on null old period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateWalkInPeriod_ThrowsOnNullOldPeriod()
        {
            // Arrange
            var updatedPeriod = CreateValidTestPeriod();
            updatedPeriod.ModificationReason = "Test";

            // Act
            _manager.UpdateWalkInPeriod(null, updatedPeriod);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test update throws on null updated period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateWalkInPeriod_ThrowsOnNullUpdatedPeriod()
        {
            // Arrange
            var oldPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");

            // Act
            _manager.UpdateWalkInPeriod(oldPeriod, null);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test update throws when modification reason is missing
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestUpdateWalkInPeriod_ThrowsOnMissingModificationReason()
        {
            // Arrange
            var oldPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");
            var updatedPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");
            updatedPeriod.MaxCapacity = 25;
            updatedPeriod.ModificationReason = null; // Missing reason

            // Act
            _manager.UpdateWalkInPeriod(oldPeriod, updatedPeriod);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test update throws on mismatched period IDs
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestUpdateWalkInPeriod_ThrowsOnMismatchedPeriodIDs()
        {
            // Arrange
            var oldPeriod = _manager.GetWalkInPeriodById("WI-2025-0342");
            var updatedPeriod = _manager.GetWalkInPeriodById("WI-2025-0343");
            updatedPeriod.ModificationReason = "Test";

            // Act
            _manager.UpdateWalkInPeriod(oldPeriod, updatedPeriod);

            // Assert - ExpectedException
        }

        // ========================================
        // CRS-SP-18: DEACTIVATE WALK-IN PERIOD TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test successful deactivation
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestDeactivateWalkInPeriod_DeactivatesSuccessfully()
        {
            // Arrange
            string periodID = "WI-2025-0342";

            // Act
            _manager.DeactivateWalkInPeriod(
                periodID,
                "Schedule change",
                "No longer needed on Tuesdays",
                "Immediate");

            // Assert - Verify period is now inactive
            var deactivatedPeriod = _accessorFake.SelectWalkInPeriodById(periodID);
            Assert.IsFalse(deactivatedPeriod.Active);
            Assert.AreEqual("Schedule change", deactivatedPeriod.DeactivationReason);
            Assert.AreEqual("Immediate", deactivatedPeriod.DeactivationTiming);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test deactivation throws on null period ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestDeactivateWalkInPeriod_ThrowsOnNullPeriodID()
        {
            // Act
            _manager.DeactivateWalkInPeriod(null, "reason", "notes", "Immediate");

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test deactivation throws on missing reason
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestDeactivateWalkInPeriod_ThrowsOnMissingReason()
        {
            // Act
            _manager.DeactivateWalkInPeriod("WI-2025-0342", null, "notes", "Immediate");

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test deactivation throws on non-existent period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestDeactivateWalkInPeriod_ThrowsOnNonExistentPeriod()
        {
            // Act
            _manager.DeactivateWalkInPeriod("NONEXISTENT", "reason", "notes", "Immediate");

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test deactivation throws on already inactive period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestDeactivateWalkInPeriod_ThrowsOnAlreadyInactivePeriod()
        {
            // Arrange - WI-2025-0345 is already deactivated in fake data
            string inactivePeriodID = "WI-2025-0345";

            // Act
            _manager.DeactivateWalkInPeriod(inactivePeriodID, "reason", "notes", "Immediate");

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test deactivation with different timing options
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestDeactivateWalkInPeriod_AcceptsAllTimingOptions()
        {
            // Arrange - create 3 test periods for each timing option
            var timings = new[] { "Immediate", "AfterCurrentPeriod", "EndOfBusinessDay" };

            foreach (var timing in timings)
            {
                var testPeriod = CreateValidTestPeriod();
                var created = _manager.CreateWalkInPeriod(testPeriod);

                // Act
                _manager.DeactivateWalkInPeriod(
                    created.PeriodID, "Testing timing", "Test notes", timing);

                // Assert
                var result = _accessorFake.SelectWalkInPeriodById(created.PeriodID);
                Assert.IsFalse(result.Active, $"Period should be inactive after {timing} deactivation");
                Assert.AreEqual(timing, result.DeactivationTiming);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test reactivation of deactivated period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestActivateWalkInPeriod_ReactivatesSuccessfully()
        {
            // Arrange - WI-2025-0345 is deactivated
            string periodID = "WI-2025-0345";

            // Act
            _manager.ActivateWalkInPeriod(periodID);

            // Assert
            var reactivatedPeriod = _accessorFake.SelectWalkInPeriodById(periodID);
            Assert.IsTrue(reactivatedPeriod.Active);
            Assert.IsNull(reactivatedPeriod.DeactivationReason);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test reactivation throws on already active period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestActivateWalkInPeriod_ThrowsOnAlreadyActivePeriod()
        {
            // Arrange
            string activePeriodID = "WI-2025-0342";

            // Act
            _manager.ActivateWalkInPeriod(activePeriodID);

            // Assert - ExpectedException
        }

        // ========================================
        // CONSTRUCTOR TESTS
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Test DI constructor throws on null accessor
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestConstructor_ThrowsOnNullAccessor()
        {
            // Act
            var manager = new WalkInPeriodManager(null);

            // Assert - ExpectedException
        }
    }
}
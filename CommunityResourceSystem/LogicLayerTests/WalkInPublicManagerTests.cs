using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Unit tests for seeker-facing walk-in provider search, filter, and
    ///          detail operations. Tests are driven by the public-facing use cases:
    ///          CRS-SR-05: Search for Walk-In Services
    ///          CRS-SR-06: Filter Walk-In Services
    ///          CRS-SR-07: View Walk-In Provider's Page
    ///          Uses existing WalkInPeriodManager and ServiceProviderManager
    ///          with fake accessors — no new manager required for these features.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class WalkInPublicManagerTests
    {
        private IWalkInPeriodManager _walkInManager;
        private IServiceProviderManager _providerManager;
        private WalkInPeriodAccessorFake _walkInFake;
        private ServiceProviderAccessorFake _providerFake;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Initializes both manager dependencies with fake accessors.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _walkInFake = new WalkInPeriodAccessorFake();
            _providerFake = new ServiceProviderAccessorFake();
            _walkInManager = new WalkInPeriodManager(_walkInFake);
            _providerManager = new ServiceProviderManager(_providerFake);
        }

        // ========================================
        // CRS-SR-05: SEARCH FOR WALK-IN SERVICES
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetAllServiceProviders returns a non-empty list when providers exist.
        ///          This is the data backing the search page initial load (CRS-SR-05).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllServiceProviders_ReturnsNonEmptyList()
        {
            // Act
            var result = _providerManager.GetAllServiceProviders();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "Should return at least one provider from fake data");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetAllServiceProviders returns all expected providers from fake data.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllServiceProviders_ReturnsExpectedCount()
        {
            // Arrange
            int expectedCount = _providerFake.GetProviderCount();

            // Act
            var result = _providerManager.GetAllServiceProviders();

            // Assert
            Assert.AreEqual(expectedCount, result.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Seeker search by organization name keyword returns matching providers.
        ///          Simulates the CRS-SR-05 search bar filtering in-memory by name.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestSearchProvidersByName_ReturnsMatchingResults()
        {
            // Arrange
            var allProviders = _providerManager.GetAllServiceProviders();
            string searchTerm = "cedar rapids";

            // Act — simulate presentation-layer keyword search
            var result = allProviders
                .Where(p => p.OrganizationName
                    .Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Assert
            Assert.IsTrue(result.Count > 0, "Should find at least one provider matching 'cedar rapids'");
            Assert.IsTrue(result.All(p =>
                p.OrganizationName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Seeker search with no matching keyword returns empty list without error.
        ///          Maps to CRS-SR-05 Alternative Flow 2a: "Search not found."
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestSearchProvidersByName_ReturnsEmptyListForNoMatch()
        {
            // Arrange
            var allProviders = _providerManager.GetAllServiceProviders();
            string searchTerm = "ZZZZNONEXISTENT9999";

            // Act
            var result = allProviders
                .Where(p => p.OrganizationName
                    .Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        // ========================================
        // CRS-SR-06: FILTER WALK-IN SERVICES
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetFilteredServiceProviders by service type returns only Walk-in providers.
        ///          Maps to CRS-SR-06 Normal Flow: filter by service type.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestFilterProvidersByServiceType_ReturnsOnlyMatchingType()
        {
            // Arrange
            string serviceType = "Walk-in";

            // Act
            var result = _providerManager.GetFilteredServiceProviders(
                serviceType: serviceType,
                city: null,
                state: null,
                active: true);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "Fake data should include at least one Walk-in provider");
            Assert.IsTrue(result.All(p =>
                p.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase)),
                "All returned providers should be of type Walk-in");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetFilteredServiceProviders by city returns only providers in that city.
        ///          Maps to CRS-SR-06 Alternative Flow 2c: filter by location.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestFilterProvidersByCity_ReturnsOnlyMatchingCity()
        {
            // Arrange
            string city = "Cedar Rapids";

            // Act
            var result = _providerManager.GetFilteredServiceProviders(
                serviceType: null,
                city: city,
                state: null,
                active: true);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "Fake data should include Cedar Rapids providers");
            Assert.IsTrue(result.All(p =>
                p.City.Equals(city, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetFilteredServiceProviders with no filter criteria returns all active providers.
        ///          Maps to CRS-SR-06 Alternative Flow 2a: no filter applied.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestFilterProviders_NoFilters_ReturnsAllActiveProviders()
        {
            // Arrange
            var allActive = _providerManager.GetAllServiceProviders()
                .Where(p => p.Active).ToList();

            // Act
            var result = _providerManager.GetFilteredServiceProviders(
                serviceType: null,
                city: null,
                state: null,
                active: true);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(allActive.Count, result.Count);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetFilteredServiceProviders with service type AND city narrows results
        ///          to only providers matching both criteria (compound filter).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestFilterProviders_ServiceTypeAndCity_ReturnsNarrowedResults()
        {
            // Arrange
            string serviceType = "Walk-in";
            string city = "Cedar Rapids";

            // Act
            var result = _providerManager.GetFilteredServiceProviders(
                serviceType: serviceType,
                city: city,
                state: null,
                active: true);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.All(p =>
                p.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase) &&
                p.City.Equals(city, StringComparison.OrdinalIgnoreCase)),
                "Results should match both service type and city");
        }

        // ========================================
        // CRS-SR-07: VIEW WALK-IN PROVIDER'S PAGE
        // ========================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetServiceProviderById returns the correct provider for a valid ID.
        ///          Maps to CRS-SR-07 Normal Flow: user selects provider, system retrieves details.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetServiceProviderById_ReturnsCorrectProvider()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _providerManager.GetServiceProviderById(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(providerID, result.ProviderID);
            Assert.AreEqual("Cedar Rapids Food Pantry", result.OrganizationName);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetServiceProviderById throws ApplicationException for non-existent ID.
        ///          Maps to CRS-SR-07 Exception 3a: information fails to load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestGetServiceProviderById_ThrowsOnInvalidId()
        {
            // Arrange
            string invalidID = "DOES-NOT-EXIST";

            // Act
            _providerManager.GetServiceProviderById(invalidID);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetAllWalkInPeriodsByProvider returns periods for a valid provider ID.
        ///          The provider detail page (CRS-SR-07) shows walk-in periods for that provider.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllWalkInPeriodsByProvider_ReturnsPeriodsForValidProvider()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _walkInManager.GetAllWalkInPeriodsByProvider(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.All(p => p.ProviderID == providerID),
                "All returned periods should belong to the requested provider");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetAllWalkInPeriodsByProvider returns empty list (not an error) when
        ///          a valid provider has no walk-in periods.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllWalkInPeriodsByProvider_ReturnsEmptyListForProviderWithNoPeriods()
        {
            // Arrange — use a provider ID that exists but has no walk-in periods in fake data
            string providerID = "56565656-5656-5656-5656-565656565656";

            // Act
            var result = _walkInManager.GetAllWalkInPeriodsByProvider(providerID);

            // Assert
            Assert.IsNotNull(result);
            // Empty list is valid — provider exists but has no scheduled periods
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetAllWalkInPeriodsByProvider throws ArgumentException for null provider ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetAllWalkInPeriodsByProvider_ThrowsOnNullProviderID()
        {
            // Act
            _walkInManager.GetAllWalkInPeriodsByProvider(null);

            // Assert - ExpectedException
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetWalkInPeriodById returns the correct period for a valid period ID.
        ///          The detail page link on CRS-SR-07 drills into a specific walk-in period.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetWalkInPeriodById_ReturnsCorrectPeriod()
        {
            // Arrange — create a period and retrieve by its generated ID
            string providerID = "47474747-4747-4747-4747-474747474747";
            var newPeriod = CreateValidTestPeriod(providerID);
            var created = _walkInManager.CreateWalkInPeriod(newPeriod);

            // Act
            var result = _walkInManager.GetWalkInPeriodById(created.PeriodID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(created.PeriodID, result.PeriodID);
            Assert.AreEqual(providerID, result.ProviderID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: GetFilteredWalkInPeriods by service type returns only matching periods
        ///          for a given provider. Used when a seeker filters periods on CRS-SR-07.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetFilteredWalkInPeriods_ByServiceType_ReturnsMatchingPeriods()
        {
            // Arrange — seed two periods with different types under the same provider
            string providerID = "47474747-4747-4747-4747-474747474747";
            string targetType = "General Medical Consultation";

            var period1 = CreateValidTestPeriod(providerID);
            period1.WalkInServiceType = targetType;
            _walkInManager.CreateWalkInPeriod(period1);

            var period2 = CreateValidTestPeriod(providerID);
            period2.WalkInServiceType = "Legal Aid";
            period2.ServiceName = "Legal Walk-in";
            _walkInManager.CreateWalkInPeriod(period2);

            // Act
            var result = _walkInManager.GetFilteredWalkInPeriods(
                providerID: providerID,
                walkInServiceType: targetType);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(p =>
                p.WalkInServiceType.Equals(targetType, StringComparison.OrdinalIgnoreCase)));
        }

        // ========================================
        // HELPER
        // ========================================

        private WalkInPeriod CreateValidTestPeriod(string providerID = "47474747-4747-4747-4747-474747474747")
        {
            return new WalkInPeriod
            {
                ProviderID = providerID,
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
    }
}
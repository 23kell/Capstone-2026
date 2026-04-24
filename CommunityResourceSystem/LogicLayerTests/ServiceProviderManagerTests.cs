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
	/// Created: 02/03/2026
	/// Summary: This class contains the Tests for the Service Provider system
	/// Last updated by: Edward McKeown
	/// Last updated: 02/03/2026
	/// Changes: Initial Creation.
	/// </summary>
    [TestClass]
    public sealed class ServiceProviderManagerTests
    {
        private IServiceProviderManager _manager;
        private ServiceProviderAccessorFake _accessorFake;

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: This initializes the dependencies.
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new ServiceProviderAccessorFake();
            _manager = new ServiceProviderManager(_accessorFake);
        }

        // ========================================
        // CREATE SERVICE PROVIDER TESTS - TDD RED-GREEN-REFACTOR
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create New Provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestCreateServiceProvider_CreatesNewProvider()
        {
            // Arrange
            var newProvider = new ServiceProvider
            {
                UserID = "USER-20260201-T3S7P9",
                OrganizationName = "New Organization",
                ContactName = "Test Contact",
                Email = "test@neworg.com",
                PhoneNumber = "(319) 555-9999",
                Address = "123 New St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment",
                Description = "Test description",
                Website = "https://www.neworg.com",
                OperatingHours = "Mon-Fri 9am-5pm"
            };

            // Act
            var result = _manager.CreateServiceProvider(newProvider);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.ProviderID), "ProviderID should be generated");
            Assert.IsTrue(result.ProviderID.StartsWith("SP-TEST-"), "ProviderID should use test format");
            Assert.AreEqual("New Organization", result.OrganizationName);
            Assert.AreEqual("test@neworg.com", result.Email);
            Assert.IsTrue(result.Active, "New provider should be active");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider throws null exception test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestCreateServiceProvider_ThrowsOnNullProvider()
        {
            // Arrange
            ServiceProvider nullProvider = null;

            // Act
            _manager.CreateServiceProvider(nullProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider Throw validation exception: Org name test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateServiceProvider_ThrowsOnMissingOrganizationName()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-A1B2C3",
                OrganizationName = "", // Missing required field
                ContactName = "Test Contact",
                Email = "test@invalid.com",
                PhoneNumber = "(319) 555-9999",
                Address = "123 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment"
            };

            // Act
            _manager.CreateServiceProvider(invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider Throw validation exception: Email test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateServiceProvider_ThrowsOnInvalidEmail()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-A1B2C3",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "invalid-email", // Invalid email format
                PhoneNumber = "(319) 555-9999",
                Address = "123 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment"
            };

            // Act
            _manager.CreateServiceProvider(invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider Throw validation exception: Phone Number test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateServiceProvider_ThrowsOnInvalidPhoneNumber()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-A1B2C3",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "test@valid.com",
                PhoneNumber = "123", // Invalid phone format
                Address = "123 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment"
            };

            // Act
            _manager.CreateServiceProvider(invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider Throw validation exception: Zip Code test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateServiceProvider_ThrowsOnInvalidZipCode()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-A1B2C3",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "test@valid.com",
                PhoneNumber = "(319) 555-9999",
                Address = "123 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "123", // Invalid zip code
                ServiceType = "Appointment"
            };

            // Act
            _manager.CreateServiceProvider(invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider Throw validation exception: Service Type test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateServiceProvider_ThrowsOnInvalidServiceType()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-A1B2C3",
                OrganizationName = "Test Org",
                ContactName = "Test Contact",
                Email = "test@valid.com",
                PhoneNumber = "(319) 555-9999",
                Address = "123 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "InvalidType" // Invalid service type
            };

            // Act
            _manager.CreateServiceProvider(invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider All required fields test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestCreateServiceProvider_ValidatesAllRequiredFields()
        {
            // Arrange
            var validProvider = new ServiceProvider
            {
                UserID = "USER-20260201-D4E5F6",
                OrganizationName = "Complete Organization",
                ContactName = "John Doe",
                Email = "john@complete.org",
                PhoneNumber = "(319) 555-1234",
                Address = "456 Complete Ave",
                City = "Iowa City",
                State = "Iowa",
                ZipCode = "52240",
                ServiceType = "Walk-in",
                Description = "Full service provider",
                Website = "https://www.complete.org",
                OperatingHours = "Mon-Sun 8am-8pm"
            };

            // Act
            var result = _manager.CreateServiceProvider(validProvider);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(validProvider.OrganizationName, result.OrganizationName);
            Assert.AreEqual(validProvider.ContactName, result.ContactName);
            Assert.AreEqual(validProvider.Email, result.Email);
            Assert.AreEqual(validProvider.PhoneNumber, result.PhoneNumber);
            Assert.AreEqual(validProvider.ServiceType, result.ServiceType);
        }

        // ========================================
        // MULTI-PROVIDER TESTS - NEW
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get service providers, multi provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProvidersByUserId_ReturnsMultipleProviders()
        {
            // Arrange
            string userID = "55555555-5555-5555-5555-555555555555"; // This user has 2 providers in test data

            // Act
            var result = _manager.GetServiceProvidersByUserId(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count, "This user should have 2 providers");
            Assert.IsTrue(result.All(p => p.UserID == userID), "All providers should belong to this user");

            // Verify specific providers
            var clinic = result.FirstOrDefault(p => p.OrganizationName == "Eastside Community Clinic");
            var dental = result.FirstOrDefault(p => p.OrganizationName == "Westside Dental Care");

            Assert.IsNotNull(clinic, "Should find Eastside Community Clinic");
            Assert.IsNotNull(dental, "Should find Westside Dental Care");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get service provider, return single provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProvidersByUserId_ReturnsSingleProvider()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111"; // This user has only 1 provider

            // Act
            var result = _manager.GetServiceProvidersByUserId(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count, "This user should have 1 provider");
            Assert.AreEqual("Cedar Rapids Food Pantry", result[0].OrganizationName);
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get service provider, Return empty list for no providers test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProvidersByUserId_ReturnsEmptyListForNoProviders()
        {
            // Arrange
            string userID = "USER-20260201-Z9Y8X7"; // Non-existent user

            // Act
            var result = _manager.GetServiceProvidersByUserId(userID);

            // Assert
            Assert.IsNotNull(result, "Should return empty list, not null");
            Assert.AreEqual(0, result.Count, "Should return empty list for user with no providers");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get service provider, Throw Argument Exception test: invalid UserID test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetServiceProvidersByUserId_ThrowsOnInvalidUserID()
        {
            // Arrange
            string invalidUserID = "";

            // Act
            _manager.GetServiceProvidersByUserId(invalidUserID);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Create Service Provider, allows multiple providers for same user test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestCreateServiceProvider_AllowsMultipleProvidersForSameUser()
        {
            // Arrange
            string userID = "USER-20260201-G7H8J9"; // New user

            var firstProvider = new ServiceProvider
            {
                UserID = userID,
                OrganizationName = "First Organization",
                ContactName = "Contact One",
                Email = "first@test.com",
                PhoneNumber = "(319) 555-1111",
                Address = "123 First St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            var secondProvider = new ServiceProvider
            {
                UserID = userID, // Same UserID
                OrganizationName = "Second Organization",
                ContactName = "Contact Two",
                Email = "second@test.com",
                PhoneNumber = "(319) 555-2222",
                Address = "456 Second St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment"
            };

            // Act
            var result1 = _manager.CreateServiceProvider(firstProvider);
            var result2 = _manager.CreateServiceProvider(secondProvider);

            // Assert
            Assert.IsNotNull(result1);
            Assert.IsNotNull(result2);
            Assert.AreNotEqual(result1.ProviderID, result2.ProviderID, "Should have different ProviderIDs");
            Assert.AreEqual(userID, result1.UserID);
            Assert.AreEqual(userID, result2.UserID);

            // Verify both are retrievable
            var allForUser = _manager.GetServiceProvidersByUserId(userID);
            Assert.AreEqual(2, allForUser.Count, "User should now have 2 providers");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get service provider, returns first provider only test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProviderByUserId_ReturnsFirstProviderOnly()
        {
            // Arrange
            string userID = "55555555-5555-5555-5555-555555555555"; // This user has 2 providers

            // Act
            var result = _manager.GetServiceProviderByUserId(userID);

            // Assert
            Assert.IsNotNull(result, "Should return first provider");
            Assert.AreEqual(userID, result.UserID);
            // Note: Returns whichever provider is "first" (FirstOrDefault behavior)
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Multi-provider test, backwords compatability test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestMultiProvider_BackwardsCompatibility()
        {
            // Arrange
            string userID = "55555555-5555-5555-5555-555555555555"; // This user has 2 providers

            // Act
            var singleResult = _manager.GetServiceProviderByUserId(userID);  // Old method
            var multiResult = _manager.GetServiceProvidersByUserId(userID);  // New method

            // Assert
            Assert.IsNotNull(singleResult, "Old method should still work");
            Assert.IsNotNull(multiResult, "New method should work");
            Assert.AreEqual(2, multiResult.Count, "New method should return all providers");

            // Verify the single result is contained in the multi result
            Assert.IsTrue(multiResult.Any(p => p.ProviderID == singleResult.ProviderID),
                "Single result should be one of the providers in multi result");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get provider count for user test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestAccessorFake_GetProviderCountForUser()
        {
            // Arrange - using the accessor fake directly
            string multiProviderUserID = "55555555-5555-5555-5555-555555555555";
            string singleProviderUserID = "22222222-2222-2222-2222-222222222222";

            // Act
            int multiCount = _accessorFake.GetProviderCountForUser(multiProviderUserID);
            int singleCount = _accessorFake.GetProviderCountForUser(singleProviderUserID);

            // Assert
            Assert.AreEqual(2, multiCount, "Multi-provider user should have 2 providers");
            Assert.AreEqual(1, singleCount, "Single-provider user should have 1 provider");
        }

        // ========================================
        // GET SERVICE PROVIDER TESTS
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Providers, Return all providers test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetAllServiceProviders_ReturnsAllProviders()
        {
            // Arrange
            int expectedCount = _accessorFake.GetProviderCount();

            // Act
            var result = _manager.GetAllServiceProviders();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedCount, result.Count);
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Providers, Return correct provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProviderById_ReturnsCorrectProvider()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetServiceProviderById(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(providerID, result.ProviderID);
            Assert.AreEqual("Cedar Rapids Food Pantry", result.OrganizationName);
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Provider, Throws Argument Exception: InavlidID test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetServiceProviderById_ThrowsOnInvalidID()
        {
            // Arrange
            string invalidID = "";

            // Act
            _manager.GetServiceProviderById(invalidID);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Provider, invalid operation exception, nonExistentID test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestGetServiceProviderById_ThrowsOnNotFound()
        {
            // Arrange
            string nonExistentID = "SP-20990101-ZZZZZZ";

            // Act
            _manager.GetServiceProviderById(nonExistentID);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service provider, Return correct provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProviderByUserId_ReturnsCorrectProvider()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetServiceProviderByUserId(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(userID, result.UserID);
            Assert.AreEqual("Cedar Rapids Food Pantry", result.OrganizationName);
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Provider, Returns null for non-existent test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetServiceProviderByUserId_ReturnsNullForNonExistent()
        {
            // Arrange
            string nonExistentUserID = "USER-20990101-ZZZZZZ";

            // Act
            var result = _manager.GetServiceProviderByUserId(nonExistentUserID);

            // Assert
            Assert.IsNull(result, "Should return null for user without provider account");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Service Provider, Throw Argument Exception: InvalidID test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetServiceProviderByUserId_ThrowsOnInvalidID()
        {
            // Arrange
            string invalidUserID = "";

            // Act
            _manager.GetServiceProviderByUserId(invalidUserID);

            // Assert - ExpectedException
        }

        // ========================================
        // FILTER SERVICE PROVIDER TESTS
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, Filter by service type test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_FiltersByServiceType()
        {
            // Arrange
            string serviceType = "Walk-in";

            // Act
            var result = _manager.GetFilteredServiceProviders(serviceType: serviceType);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(p => p.ServiceType == serviceType));
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, Filter by City test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_FiltersByCity()
        {
            // Arrange
            string city = "Cedar Rapids";

            // Act
            var result = _manager.GetFilteredServiceProviders(city: city);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(p => p.City == city));
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, Filter by State test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_FiltersByState()
        {
            // Arrange
            string state = "Iowa";

            // Act
            var result = _manager.GetFilteredServiceProviders(state: state);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(p => p.State == state));
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, Filter by active status test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_FiltersByActiveStatus()
        {
            // Arrange
            bool active = true;

            // Act
            var result = _manager.GetFilteredServiceProviders(active: active);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(p => p.Active == active));
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, Filter by multiple criteria test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_FiltersByMultipleCriteria()
        {
            // Arrange
            string serviceType = "Walk-in";
            string city = "Cedar Rapids";
            bool active = true;

            // Act
            var result = _manager.GetFilteredServiceProviders(
                serviceType: serviceType,
                city: city,
                active: active);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.All(p =>
                p.ServiceType == serviceType &&
                p.City == city &&
                p.Active == active));
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Get Filtered Service Provider, return empty for no matches test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestGetFilteredServiceProviders_ReturnsEmptyForNoMatches()
        {
            // Arrange
            string nonExistentCity = "NonExistent City";

            // Act
            var result = _manager.GetFilteredServiceProviders(city: nonExistentCity);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        // ========================================
        // UPDATE SERVICE PROVIDER TESTS - TDD RED-GREEN-REFACTOR
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, Updates provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestUpdateServiceProvider_UpdatesProvider()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("35353535-3535-3535-3535-353535353535");
            var updatedProvider = new ServiceProvider
            {
                ProviderID = oldProvider.ProviderID,
                UserID = oldProvider.UserID,
                OrganizationName = "Updated Organization Name",
                ContactName = "Updated Contact",
                Email = "updated@email.com",
                PhoneNumber = "(319) 555-7777",
                Address = oldProvider.Address,
                City = oldProvider.City,
                State = oldProvider.State,
                ZipCode = oldProvider.ZipCode,
                ServiceType = "Appointment",
                Description = "Updated description",
                Website = oldProvider.Website,
                OperatingHours = oldProvider.OperatingHours
            };

            // Act
            var result = _manager.UpdateServiceProvider(oldProvider, updatedProvider);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Updated Organization Name", result.OrganizationName);
            Assert.AreEqual("Updated Contact", result.ContactName);
            Assert.AreEqual("updated@email.com", result.Email);
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, Throws argument null exception for null old provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateServiceProvider_ThrowsOnNullOldProvider()
        {
            // Arrange
            ServiceProvider oldProvider = null;
            var newProvider = new ServiceProvider
            {
                ProviderID = "SP-20250115-X7K9P2",
                UserID = "USER-20250101-A8M3N5",
                OrganizationName = "Test",
                ContactName = "Test",
                Email = "test@test.com",
                PhoneNumber = "(319) 555-0000",
                Address = "123 Test",
                City = "Test",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            // Act
            _manager.UpdateServiceProvider(oldProvider, newProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, throws argument null exception for null new provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateServiceProvider_ThrowsOnNullNewProvider()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("35353535-3535-3535-3535-353535353535");
            ServiceProvider newProvider = null;

            // Act
            _manager.UpdateServiceProvider(oldProvider, newProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, Throw argument exception for providerID mismatch test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestUpdateServiceProvider_ThrowsOnMismatchedProviderID()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("35353535-3535-3535-3535-353535353535");
            var newProvider = new ServiceProvider
            {
                ProviderID = "21212121-2121-2121-2121-212121212121", // Different ProviderID
                UserID = oldProvider.UserID,
                OrganizationName = "Test",
                ContactName = "Test",
                Email = "test@test.com",
                PhoneNumber = "(319) 555-0000",
                Address = "123 Test",
                City = "Test",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            // Act
            _manager.UpdateServiceProvider(oldProvider, newProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, Throws Validation Exception, invalid Organization name test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestUpdateServiceProvider_ThrowsOnInvalidData()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("35353535-3535-3535-3535-353535353535");
            var invalidProvider = new ServiceProvider
            {
                ProviderID = oldProvider.ProviderID,
                UserID = oldProvider.UserID,
                OrganizationName = "", // Invalid - required field
                ContactName = "Test",
                Email = "test@test.com",
                PhoneNumber = "(319) 555-0000",
                Address = "123 Test",
                City = "Test",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            // Act
            _manager.UpdateServiceProvider(oldProvider, invalidProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Update Service Provider, Throws Invalid Operataion Exception: Concurrency conflict test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestUpdateServiceProvider_ThrowsOnConcurrencyConflict()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("SP-20250115-X7K9P2");

            // Simulate concurrent update by changing the old provider data
            var wrongOldProvider = new ServiceProvider
            {
                ProviderID = oldProvider.ProviderID,
                UserID = oldProvider.UserID,
                OrganizationName = "Wrong Name", // This doesn't match actual current value
                ContactName = oldProvider.ContactName,
                Email = oldProvider.Email,
                PhoneNumber = oldProvider.PhoneNumber,
                Address = oldProvider.Address,
                City = oldProvider.City,
                State = oldProvider.State,
                ZipCode = oldProvider.ZipCode,
                ServiceType = oldProvider.ServiceType
            };

            var newProvider = new ServiceProvider
            {
                ProviderID = oldProvider.ProviderID,
                UserID = oldProvider.UserID,
                OrganizationName = "Updated Name",
                ContactName = "Updated Contact",
                Email = "updated@test.com",
                PhoneNumber = "(319) 555-9999",
                Address = oldProvider.Address,
                City = oldProvider.City,
                State = oldProvider.State,
                ZipCode = oldProvider.ZipCode,
                ServiceType = oldProvider.ServiceType
            };

            // Act
            _manager.UpdateServiceProvider(wrongOldProvider, newProvider);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: UPdate Service Provider, updates all fields test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestUpdateServiceProvider_UpdatesAllFields()
        {
            // Arrange
            var oldProvider = _manager.GetServiceProviderById("35353535-3535-3535-3535-353535353535");
            var updatedProvider = new ServiceProvider
            {
                ProviderID = oldProvider.ProviderID,
                UserID = oldProvider.UserID,
                OrganizationName = "Completely New Name",
                ContactName = "New Contact Person",
                Email = "newemail@newdomain.com",
                PhoneNumber = "(319) 555-1111",
                Address = "999 New Address",
                City = "Iowa City",
                State = "Iowa",
                ZipCode = "52240",
                ServiceType = "Emergency",
                Description = "Brand new description",
                Website = "https://www.newwebsite.com",
                OperatingHours = "24/7"
            };

            // Act
            var result = _manager.UpdateServiceProvider(oldProvider, updatedProvider);

            // Assert
            Assert.AreEqual("Completely New Name", result.OrganizationName);
            Assert.AreEqual("New Contact Person", result.ContactName);
            Assert.AreEqual("newemail@newdomain.com", result.Email);
            Assert.AreEqual("(319) 555-1111", result.PhoneNumber);
            Assert.AreEqual("Emergency", result.ServiceType);
        }

        // ========================================
        // DEACTIVATE SERVICE PROVIDER TESTS - TDD RED-GREEN-REFACTOR
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Deactivate Service Provider, deactivates provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestDeactivateServiceProvider_DeactivatesProvider()
        {
            // Arrange
            string providerID = "35353535-3535-3535-3535-353535353535";
            string reason = "Provider requested deactivation";
            string notes = "Test notes";

            // Act
            _manager.DeactivateServiceProvider(providerID, reason, notes);

            // Assert
            var provider = _manager.GetServiceProviderById(providerID);
            Assert.IsFalse(provider.Active, "Provider should be deactivated");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Deactivate service provider, throws invalid provider ID test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestDeactivateServiceProvider_ThrowsOnInvalidProviderID()
        {
            // Arrange
            string invalidID = "";
            string reason = "Test";
            string notes = "Test";

            // Act
            _manager.DeactivateServiceProvider(invalidID, reason, notes);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Deactivate service provider, throws missing reason test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestDeactivateServiceProvider_ThrowsOnMissingReason()
        {
            // Arrange
            string providerID = "SP-20250115-X7K9P2";
            string reason = ""; // Empty reason
            string notes = "Test notes";

            // Act
            _manager.DeactivateServiceProvider(providerID, reason, notes);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Deactivate service provider, throws non existent provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestDeactivateServiceProvider_ThrowsOnNonExistentProvider()
        {
            // Arrange
            string nonExistentID = "SP-20990101-ZZZZZZ";
            string reason = "Test reason";
            string notes = "Test notes";

            // Act
            _manager.DeactivateServiceProvider(nonExistentID, reason, notes);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Deactivate service provider throws already deactivated test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestDeactivateServiceProvider_ThrowsOnAlreadyInactive()
        {
            // Arrange
            string providerID = "SP-20250117-P8R3V6"; // This provider is already inactive
            string reason = "Test reason";
            string notes = "Test notes";

            // Act
            _manager.DeactivateServiceProvider(providerID, reason, notes);

            // Assert - ExpectedException
        }

        // ========================================
        // ACTIVATE SERVICE PROVIDER TESTS
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Activate service provider, activates deactivated service provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestActivateServiceProvider_ActivatesProvider()
        {
            // Arrange
            string providerID = "86868686-8686-8686-8686-868686868686"; // This provider is inactive

            // Act
            _manager.ActivateServiceProvider(providerID);

            // Assert
            var provider = _manager.GetServiceProviderById(providerID);
            Assert.IsTrue(provider.Active, "Provider should be activated");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Activate service provider, throws invalid provider id test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestActivateServiceProvider_ThrowsOnInvalidProviderID()
        {
            // Arrange
            string invalidID = "";

            // Act
            _manager.ActivateServiceProvider(invalidID);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: tests that activate service provider throws an exception given a nonexistent provider
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestActivateServiceProvider_ThrowsOnNonExistentProvider()
        {
            // Arrange
            string nonExistentID = "SP-20990101-ZZZZZZ";

            // Act
            _manager.ActivateServiceProvider(nonExistentID);

            // Assert - ExpectedException
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Activate service provider, throws already active test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestActivateServiceProvider_ThrowsOnAlreadyActive()
        {
            // Arrange
            string providerID = "SP-20250115-X7K9P2"; // This provider is already active

            // Act
            _manager.ActivateServiceProvider(providerID);

            // Assert - ExpectedException
        }

        // ========================================
        // VALIDATION TESTS
        // ========================================

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Validate service provider, passes valid service provider test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestValidateServiceProvider_PassesForValidProvider()
        {
            // Arrange
            var validProvider = new ServiceProvider
            {
                UserID = "USER-20260201-K7L8M9",
                OrganizationName = "Valid Organization",
                ContactName = "Valid Contact",
                Email = "valid@email.com",
                PhoneNumber = "(319) 555-0000",
                Address = "123 Valid St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in"
            };

            // Act
            var result = _manager.ValidateServiceProvider(validProvider);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count, "Valid provider should have no validation errors");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Validate service provider, fails for missing required fields test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestValidateServiceProvider_FailsForMissingRequiredFields()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-N9P2Q3",
                OrganizationName = "",
                ContactName = "",
                Email = "",
                PhoneNumber = "",
                Address = "",
                City = "",
                State = "",
                ZipCode = "",
                ServiceType = ""
            };

            // Act
            var result = _manager.ValidateServiceProvider(invalidProvider);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "Should have validation errors");
        }

		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
		/// Summary: Validate service provider, fails for invalid formats test
		/// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        [TestMethod]
        public void TestValidateServiceProvider_FailsForInvalidFormats()
        {
            // Arrange
            var invalidProvider = new ServiceProvider
            {
                UserID = "USER-20260201-R4S5T6",
                OrganizationName = "Test",
                ContactName = "Test",
                Email = "invalid-email",
                PhoneNumber = "123",
                Address = "123 Test",
                City = "Test",
                State = "Test",
                ZipCode = "123",
                ServiceType = "InvalidType"
            };

            // Act
            var result = _manager.ValidateServiceProvider(invalidProvider);

            // Assert
            Assert.IsTrue(result.Count > 0, "Should have validation errors for invalid formats");
        }
    }
}
using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataAccessInterfaces;
using DataDomain;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Unit tests for DonationRequirementManager.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    
    /// </summary>
    [TestClass]
    public class DonationRequirementManagerTests
    {
        private IDonationRequirementManager _manager = null!;
        private IDonationRequirementAccessor _fakeAccessor = null!;

        [TestInitialize]
        public void Setup()
        {
            _fakeAccessor = new DonationRequirementAccessorFake();
            _manager = new DonationRequirementManager(_fakeAccessor);
        }

        [TestMethod]
        public void GetAllDonationRequirements_ShouldReturnAllActiveRequirements()
        {
            // Act
            var result = _manager.GetAllDonationRequirements();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
            Assert.IsTrue(result.All(r => r.IsActive));
        }

        [TestMethod]
        public void GetDonationRequirementsByCategory_WithValidCategory_ShouldReturnFilteredRequirements()
        {
            // Arrange
            var category = "Quickly Perishable";

            // Act
            var result = _manager.GetDonationRequirementsByCategory(category);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
            Assert.IsTrue(result.All(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase)));
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetDonationRequirementsByCategory_WithEmptyCategory_ShouldThrowException()
        {
            // Act
            _manager.GetDonationRequirementsByCategory("");
        }

        [TestMethod]
        public void GetDonationRequirementByID_WithValidID_ShouldReturnRequirement()
        {
            // Arrange
            var requirementId = "REQ-FAKE-001";

            // Act
            var result = _manager.GetDonationRequirementByID(requirementId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(requirementId, result.RequirementID);
        }

        [TestMethod]
        public void GetDonationRequirementByID_WithInvalidID_ShouldReturnNull()
        {
            // Arrange
            var invalidId = "INVALID-ID";

            // Act
            var result = _manager.GetDonationRequirementByID(invalidId);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetDonationRequirementByID_WithEmptyID_ShouldThrowException()
        {
            // Act
            _manager.GetDonationRequirementByID("");
        }

        [TestMethod]
        public void GetDistinctCategories_ShouldReturnUniqueCategories()
        {
            // Act
            var result = _manager.GetDistinctCategories();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
            Assert.AreEqual(result.Count, result.Distinct().Count()); // All categories should be unique
        }

        [TestMethod]
        public void CreateDonationRequirement_WithValidRequirement_ShouldSucceed()
        {
            // Arrange
            var newRequirement = new DonationRequirement
            {
                RequirementID = "REQ-TEST-001",
                Category = "Test Category",
                Title = "Test Requirement",
                Description = "Test description",
                DisplayOrder = 999,
                UpdatedBy = "testuser"
            };

            // Act
            var result = _manager.CreateDonationRequirement(newRequirement);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual("REQ-TEST-001", result.RequirementID);
            Assert.AreEqual(1, result.RowsAffected);
        }

        [TestMethod]
        public void CreateDonationRequirement_WithDuplicateID_ShouldFail()
        {
            // Arrange
            var duplicateRequirement = new DonationRequirement
            {
                RequirementID = "REQ-FAKE-001", // Existing ID
                Category = "Test Category",
                Title = "Test Requirement",
                Description = "Test description",
                DisplayOrder = 999,
                UpdatedBy = "testuser"
            };

            // Act
            var result = _manager.CreateDonationRequirement(duplicateRequirement);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("already exists"));
        }

        [TestMethod]
        public void UpdateDonationRequirement_WithValidRequirement_ShouldSucceed()
        {
            // Arrange
            var existingRequirement = _manager.GetDonationRequirementByID("REQ-FAKE-001");
            existingRequirement!.Title = "Updated Title";

            // Act
            var result = _manager.UpdateDonationRequirement(existingRequirement);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.RowsAffected);
        }

        [TestMethod]
        public void UpdateDonationRequirement_WithNonExistentRequirement_ShouldFail()
        {
            // Arrange
            var nonExistentRequirement = new DonationRequirement
            {
                RequirementID = "NON-EXISTENT",
                Category = "Test Category",
                Title = "Test Requirement",
                Description = "Test description",
                DisplayOrder = 999,
                UpdatedBy = "testuser"
            };

            // Act
            var result = _manager.UpdateDonationRequirement(nonExistentRequirement);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("not found"));
        }

        [TestMethod]
        public void DeleteDonationRequirement_WithValidID_ShouldSucceed()
        {
            // Arrange
            var requirementId = "REQ-FAKE-001";

            // Act
            var result = _manager.DeleteDonationRequirement(requirementId);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(requirementId, result.RequirementID);
            Assert.AreEqual(1, result.RowsAffected);
        }

        [TestMethod]
        public void DeleteDonationRequirement_WithInvalidID_ShouldFail()
        {
            // Arrange
            var invalidId = "INVALID-ID";

            // Act
            var result = _manager.DeleteDonationRequirement(invalidId);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("not found"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void DeleteDonationRequirement_WithEmptyID_ShouldThrowException()
        {
            // Act
            _manager.DeleteDonationRequirement("");
        }

        [TestMethod]
        public void ValidateDonationRequirement_WithValidData_ShouldSucceed()
        {
            // Arrange
            var validRequirement = new DonationRequirement
            {
                RequirementID = "REQ-VALID-001",
                Category = "Valid Category",
                Title = "Valid Title",
                Description = "Valid description",
                DisplayOrder = 1,
                DownloadURL = "https://example.com/guide.pdf"
            };

            // Act
            var result = _manager.ValidateDonationRequirement(validRequirement);

            // Assert
            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void ValidateDonationRequirement_WithMissingRequiredFields_ShouldFail()
        {
            // Arrange
            var invalidRequirement = new DonationRequirement
            {
                // Missing required fields
                RequirementID = "",
                Category = "",
                Title = "",
                Description = ""
            };

            // Act
            var result = _manager.ValidateDonationRequirement(invalidRequirement);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("required"));
        }

        [TestMethod]
        public void ValidateDonationRequirement_WithInvalidURL_ShouldFail()
        {
            // Arrange
            var invalidRequirement = new DonationRequirement
            {
                RequirementID = "REQ-INVALID-001",
                Category = "Valid Category",
                Title = "Valid Title",
                Description = "Valid description",
                DisplayOrder = 1,
                DownloadURL = "invalid-url" // Invalid URL
            };

            // Act
            var result = _manager.ValidateDonationRequirement(invalidRequirement);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message.Contains("URL"));
        }

        [TestMethod]
        public void GetQuicklyPerishableRequirements_ShouldReturnOnlyQuicklyPerishable()
        {
            // Act
            var result = _manager.GetQuicklyPerishableRequirements();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
            Assert.IsTrue(result.All(r => r.Category.Equals("Quickly Perishable", StringComparison.OrdinalIgnoreCase)));
        }

        [TestMethod]
        public void SearchDonationRequirements_WithValidTerm_ShouldReturnMatches()
        {
            // Arrange
            var searchTerm = "meat";

            // Act
            var result = _manager.SearchDonationRequirements(searchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Any());
            Assert.IsTrue(result.All(r => 
                r.Title.ToLower().Contains(searchTerm) || 
                r.Description.ToLower().Contains(searchTerm)));
        }

        [TestMethod]
        public void SearchDonationRequirements_WithEmptyTerm_ShouldReturnEmptyList()
        {
            // Arrange
            var emptySearchTerm = "";

            // Act
            var result = _manager.SearchDonationRequirements(emptySearchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Any());
        }

        [TestMethod]
        public void GetDonationRequirementsWithFilter_ShouldApplyFiltersCorrectly()
        {
            // Arrange
            var filter = new DonationRequirementFilter
            {
                Category = "Quickly Perishable",
                SearchTerm = "fresh",
                IsActive = true,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = _manager.GetDonationRequirementsWithFilter(filter);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Requirements.Any());
            Assert.IsTrue(result.Requirements.All(r => 
                r.Category.Equals("Quickly Perishable", StringComparison.OrdinalIgnoreCase) &&
                (r.Title.ToLower().Contains("fresh") || r.Description.ToLower().Contains("fresh"))));
            Assert.AreEqual(1, result.PageNumber);
            Assert.AreEqual(10, result.PageSize);
        }
    }
}

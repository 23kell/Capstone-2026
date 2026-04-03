using DataAccessInterfaces;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Business logic layer for managing donation requirements.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public class DonationRequirementManager : IDonationRequirementManager
    {
        private readonly IDonationRequirementAccessor _accessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Initializes a new instance of the DonationRequirementManager class.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="accessor">The data accessor for donation requirements</param>
        public DonationRequirementManager(IDonationRequirementAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all active donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of all active donation requirements</returns>
        public List<DonationRequirement> GetAllDonationRequirements()
        {
            try
            {
                return _accessor.SelectAllDonationRequirements();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve donation requirements.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements for a specific category.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="category">The category to filter by</param>
        /// <returns>List of donation requirements for the category</returns>
        public List<DonationRequirement> GetDonationRequirementsByCategory(string category)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(category))
                {
                    throw new ArgumentException("Category cannot be empty or null.", nameof(category));
                }

                return _accessor.SelectDonationRequirementsByCategory(category);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not retrieve donation requirements for category '{category}'.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves a specific donation requirement by ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The requirement ID</param>
        /// <returns>The donation requirement if found</returns>
        public DonationRequirement? GetDonationRequirementByID(string requirementID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(requirementID))
                {
                    throw new ArgumentException("Requirement ID cannot be empty or null.", nameof(requirementID));
                }

                return _accessor.SelectDonationRequirementByID(requirementID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not retrieve donation requirement with ID '{requirementID}'.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements with filtering and pagination.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="filter">Filter criteria</param>
        /// <returns>Paginated results</returns>
        public DonationRequirementPaginatedResult GetDonationRequirementsWithFilter(DonationRequirementFilter filter)
        {
            try
            {
                if (filter == null)
                {
                    throw new ArgumentNullException(nameof(filter));
                }

                // Validate pagination parameters
                if (filter.PageNumber < 1)
                {
                    filter.PageNumber = 1;
                }

                if (filter.PageSize < 1 || filter.PageSize > 100)
                {
                    filter.PageSize = 50; // Default page size
                }

                return _accessor.SelectDonationRequirementsWithFilter(filter);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve filtered donation requirements.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all distinct categories for donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of category names</returns>
        public List<string> GetDistinctCategories()
        {
            try
            {
                return _accessor.SelectDistinctCategories();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve distinct categories.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Creates a new donation requirement.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The requirement to create</param>
        /// <returns>Operation result</returns>
        public DonationRequirementOperationResult CreateDonationRequirement(DonationRequirement requirement)
        {
            try
            {
                // Validate the requirement
                var validationResult = ValidateDonationRequirement(requirement);
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                // Check if requirement ID already exists
                var existing = _accessor.SelectDonationRequirementByID(requirement.RequirementID);
                if (existing != null)
                {
                    return DonationRequirementOperationResultExtensions.Failed("A requirement with this ID already exists.");
                }

                // Set timestamps
                requirement.CreatedAt = DateTime.Now;
                requirement.UpdatedAt = DateTime.Now;

                var resultID = _accessor.InsertDonationRequirement(requirement);

                return DonationRequirementOperationResultExtensions.Success("Donation requirement created successfully.", resultID, 1);
            }
            catch (Exception ex)
            {
                return DonationRequirementOperationResultExtensions.Failed($"Error creating donation requirement: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates an existing donation requirement.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The requirement to update</param>
        /// <returns>Operation result</returns>
        public DonationRequirementOperationResult UpdateDonationRequirement(DonationRequirement requirement)
        {
            try
            {
                // Validate the requirement
                var validationResult = ValidateDonationRequirement(requirement);
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                // Check if requirement exists
                var existing = _accessor.SelectDonationRequirementByID(requirement.RequirementID);
                if (existing == null)
                {
                    return DonationRequirementOperationResultExtensions.Failed("Requirement not found.");
                }

                // Update timestamp
                requirement.UpdatedAt = DateTime.Now;

                var rowsAffected = _accessor.UpdateDonationRequirement(requirement);

                if (rowsAffected > 0)
                {
                    return DonationRequirementOperationResultExtensions.Success("Donation requirement updated successfully.", requirement.RequirementID, rowsAffected);
                }
                else
                {
                    return DonationRequirementOperationResultExtensions.Failed("No changes were made to the requirement.");
                }
            }
            catch (Exception ex)
            {
                return DonationRequirementOperationResultExtensions.Failed($"Error updating donation requirement: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Deletes a donation requirement (soft delete).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The requirement ID to delete</param>
        /// <returns>Operation result</returns>
        public DonationRequirementOperationResult DeleteDonationRequirement(string requirementID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(requirementID))
                {
                    throw new ArgumentException("Requirement ID cannot be empty.");
                }

                // Check if requirement exists
                var existing = _accessor.SelectDonationRequirementByID(requirementID);
                if (existing == null)
                {
                    return DonationRequirementOperationResultExtensions.Failed("Requirement not found.");
                }

                var rowsAffected = _accessor.DeleteDonationRequirement(requirementID);

                if (rowsAffected > 0)
                {
                    return DonationRequirementOperationResultExtensions.Success("Donation requirement deleted successfully.", requirementID, rowsAffected);
                }
                else
                {
                    return DonationRequirementOperationResultExtensions.Failed("Requirement could not be deleted.");
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return DonationRequirementOperationResultExtensions.Failed($"Error deleting donation requirement: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Validates a donation requirement before creation/update.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The requirement to validate</param>
        /// <returns>Validation result with error messages if any</returns>
        public DonationRequirementOperationResult ValidateDonationRequirement(DonationRequirement requirement)
        {
            var errors = new List<string>();

            // Required fields validation
            if (string.IsNullOrWhiteSpace(requirement.RequirementID))
                errors.Add("Requirement ID is required.");

            if (string.IsNullOrWhiteSpace(requirement.Category))
                errors.Add("Category is required.");

            if (string.IsNullOrWhiteSpace(requirement.Title))
                errors.Add("Title is required.");

            if (string.IsNullOrWhiteSpace(requirement.Description))
                errors.Add("Description is required.");

            // Length validations
            if (requirement.RequirementID.Length > 50)
                errors.Add("Requirement ID cannot exceed 50 characters.");

            if (requirement.Category.Length > 100)
                errors.Add("Category cannot exceed 100 characters.");

            if (requirement.Title.Length > 200)
                errors.Add("Title cannot exceed 200 characters.");

            // Display order validation
            if (requirement.DisplayOrder < 0)
                errors.Add("Display order must be a non-negative number.");

            // URL validation if provided
            if (!string.IsNullOrWhiteSpace(requirement.DownloadURL))
            {
                if (!Uri.TryCreate(requirement.DownloadURL, UriKind.Absolute, out _) ||
                    !requirement.DownloadURL.StartsWith("http"))
                {
                    errors.Add("Download URL must be a valid absolute URL starting with http.");
                }
            }

            if (errors.Any())
            {
                return DonationRequirementOperationResultExtensions.Failed(string.Join(" ", errors));
            }

            return DonationRequirementOperationResultExtensions.Success("Validation passed.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Gets requirements specifically for quickly perishable goods (primary use case).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of quickly perishable requirements</returns>
        public List<DonationRequirement> GetQuicklyPerishableRequirements()
        {
            try
            {
                return GetDonationRequirementsByCategory("Quickly Perishable");
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve quickly perishable requirements.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Searches donation requirements by text.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="searchTerm">The search term</param>
        /// <returns>List of matching requirements</returns>
        public List<DonationRequirement> SearchDonationRequirements(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return new List<DonationRequirement>();
                }

                var filter = new DonationRequirementFilter
                {
                    SearchTerm = searchTerm,
                    IsActive = true,
                    PageNumber = 1,
                    PageSize = 100 // Get all results for search
                };

                var result = GetDonationRequirementsWithFilter(filter);
                return result.Requirements;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error searching donation requirements: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Extension methods for DonationRequirementOperationResult
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public static class DonationRequirementOperationResultExtensions
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Creates a successful operation result.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="message">Success message</param>
        /// <param name="requirementID">Optional requirement ID</param>
        /// <param name="rowsAffected">Number of rows affected</param>
        /// <returns>Success operation result</returns>
        public static DonationRequirementOperationResult Success(string message, string? requirementID = null, int rowsAffected = 0)
        {
            return new DonationRequirementOperationResult
            {
                Success = true,
                Message = message,
                RequirementID = requirementID,
                RowsAffected = rowsAffected
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Creates a failed operation result.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="message">Error message</param>
        /// <param name="rowsAffected">Number of rows affected</param>
        /// <returns>Failed operation result</returns>
        public static DonationRequirementOperationResult Failed(string message, int rowsAffected = 0)
        {
            return new DonationRequirementOperationResult
            {
                Success = false,
                Message = message,
                RowsAffected = rowsAffected
            };
        }
    }
}
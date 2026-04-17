using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Interface for managing donation requirements business logic.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public interface IDonationRequirementManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all active donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of all active donation requirements</returns>
        List<DonationRequirement> GetAllDonationRequirements();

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
        List<DonationRequirement> GetDonationRequirementsByCategory(string category);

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
        DonationRequirement? GetDonationRequirementByID(string requirementID);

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
        DonationRequirementPaginatedResult GetDonationRequirementsWithFilter(DonationRequirementFilter filter);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all distinct categories for donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of category names</returns>
        List<string> GetDistinctCategories();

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
        DonationRequirementOperationResult CreateDonationRequirement(DonationRequirement requirement);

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
        DonationRequirementOperationResult UpdateDonationRequirement(DonationRequirement requirement);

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
        DonationRequirementOperationResult DeleteDonationRequirement(string requirementID);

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
        DonationRequirementOperationResult ValidateDonationRequirement(DonationRequirement requirement);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Gets requirements specifically for quickly perishable goods (primary use case).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of quickly perishable requirements</returns>
        List<DonationRequirement> GetQuicklyPerishableRequirements();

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
        List<DonationRequirement> SearchDonationRequirements(string searchTerm);
    }
}
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Interface for accessing donation requirement data from the database.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public interface IDonationRequirementAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all active donation requirements from the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of all active donation requirements</returns>
        List<DonationRequirement> SelectAllDonationRequirements();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements filtered by category.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="category">The category to filter by (e.g., "Quickly Perishable")</param>
        /// <returns>List of donation requirements for the specified category</returns>
        List<DonationRequirement> SelectDonationRequirementsByCategory(string category);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves a single donation requirement by its ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to retrieve</param>
        /// <returns>The donation requirement if found, null otherwise</returns>
        DonationRequirement? SelectDonationRequirementByID(string requirementID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Inserts a new donation requirement into the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement to insert</param>
        /// <returns>The requirement ID if successful, throws exception if failed</returns>
        string InsertDonationRequirement(DonationRequirement requirement);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates an existing donation requirement in the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement with updated values</param>
        /// <returns>Number of rows affected</returns>
        int UpdateDonationRequirement(DonationRequirement requirement);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Soft deletes a donation requirement by setting IsActive to false.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to delete</param>
        /// <returns>Number of rows affected</returns>
        int DeleteDonationRequirement(string requirementID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements with pagination and filtering.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="filter">Filter criteria including category, search term, and pagination</param>
        /// <returns>Paginated result of donation requirements</returns>
        DonationRequirementPaginatedResult SelectDonationRequirementsWithFilter(DonationRequirementFilter filter);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all distinct categories for donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of distinct category names</returns>
        List<string> SelectDistinctCategories();
    }
}
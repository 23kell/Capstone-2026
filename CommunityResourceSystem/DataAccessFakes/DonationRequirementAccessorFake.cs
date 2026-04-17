using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Fake implementation of IDonationRequirementAccessor for testing purposes.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public class DonationRequirementAccessorFake : IDonationRequirementAccessor
    {
        private List<DonationRequirement> _requirements;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Initializes a new instance of the DonationRequirementAccessorFake class.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequirementAccessorFake()
        {
            _requirements = new List<DonationRequirement>();
            InitializeSampleData();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all active donation requirements from the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of all active donation requirements</returns>
        public List<DonationRequirement> SelectAllDonationRequirements()
        {
            return _requirements.Where(r => r.IsActive).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements filtered by category from the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="category">The category to filter by (e.g., "Quickly Perishable")</param>
        /// <returns>List of donation requirements for the specified category</returns>
        public List<DonationRequirement> SelectDonationRequirementsByCategory(string category)
        {
            return _requirements
                .Where(r => r.IsActive &&
                           r.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves a single donation requirement by its ID from the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to retrieve</param>
        /// <returns>The donation requirement if found, null otherwise</returns>
        public DonationRequirement? SelectDonationRequirementByID(string requirementID)
        {
            return _requirements.FirstOrDefault(r => r.RequirementID == requirementID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Inserts a new donation requirement into the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement to insert</param>
        /// <returns>The requirement ID if successful, throws exception if failed</returns>
        public string InsertDonationRequirement(DonationRequirement requirement)
        {
            if (requirement == null)
            {
                throw new ArgumentNullException(nameof(requirement));
            }

            // Check if ID already exists
            if (_requirements.Any(r => r.RequirementID == requirement.RequirementID))
            {
                throw new InvalidOperationException("A requirement with this ID already exists.");
            }

            // Set timestamps
            requirement.CreatedAt = DateTime.Now;
            requirement.UpdatedAt = DateTime.Now;

            _requirements.Add(requirement);
            return requirement.RequirementID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates an existing donation requirement in the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement with updated values</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateDonationRequirement(DonationRequirement requirement)
        {
            if (requirement == null)
            {
                throw new ArgumentNullException(nameof(requirement));
            }

            var existing = _requirements.FirstOrDefault(r => r.RequirementID == requirement.RequirementID);
            if (existing == null)
            {
                return 0;
            }

            // Update properties
            existing.Category = requirement.Category;
            existing.Title = requirement.Title;
            existing.Description = requirement.Description;
            existing.Guidelines = requirement.Guidelines;
            existing.Requirements = requirement.Requirements;
            existing.ProhibitedItems = requirement.ProhibitedItems;
            existing.StorageRequirements = requirement.StorageRequirements;
            existing.ExpirationInfo = requirement.ExpirationInfo;
            existing.ContactInfo = requirement.ContactInfo;
            existing.DownloadURL = requirement.DownloadURL;
            existing.DisplayOrder = requirement.DisplayOrder;
            existing.IsActive = requirement.IsActive;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = requirement.UpdatedBy;

            return 1;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Soft deletes a donation requirement by setting IsActive to false in the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to delete</param>
        /// <returns>Number of rows affected</returns>
        public int DeleteDonationRequirement(string requirementID)
        {
            if (string.IsNullOrWhiteSpace(requirementID))
            {
                throw new ArgumentException("Requirement ID cannot be empty.", nameof(requirementID));
            }

            var existing = _requirements.FirstOrDefault(r => r.RequirementID == requirementID);
            if (existing == null)
            {
                return 0;
            }

            existing.IsActive = false;
            existing.UpdatedAt = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements with pagination and filtering from the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="filter">Filter criteria including category, search term, and pagination</param>
        /// <returns>Paginated result of donation requirements</returns>
        public DonationRequirementPaginatedResult SelectDonationRequirementsWithFilter(DonationRequirementFilter filter)
        {
            if (filter == null)
            {
                throw new ArgumentNullException(nameof(filter));
            }

            var filteredRequirements = _requirements.AsEnumerable();

            // Apply category filter
            if (!string.IsNullOrEmpty(filter.Category))
            {
                filteredRequirements = filteredRequirements.Where(r =>
                    r.Category.Equals(filter.Category, StringComparison.OrdinalIgnoreCase));
            }

            // Apply search term filter
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                filteredRequirements = filteredRequirements.Where(r =>
                    r.Title.ToLower().Contains(searchTerm) ||
                    r.Description.ToLower().Contains(searchTerm) ||
                    (r.Category?.ToLower().Contains(searchTerm) ?? false));
            }

            // Apply active filter
            if (filter.IsActive.HasValue)
            {
                filteredRequirements = filteredRequirements.Where(r => r.IsActive == filter.IsActive.Value);
            }

            // Apply sorting
            filteredRequirements = filteredRequirements.OrderBy(r => r.DisplayOrder).ThenBy(r => r.Category).ThenBy(r => r.Title);

            // Get total count
            var totalCount = filteredRequirements.Count();

            // Apply pagination
            var pagedRequirements = filteredRequirements
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return new DonationRequirementPaginatedResult
            {
                Requirements = pagedRequirements,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all distinct categories for donation requirements from the fake data store.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of distinct category names</returns>
        public List<string> SelectDistinctCategories()
        {
            return _requirements
                .Where(r => !string.IsNullOrEmpty(r.Category))
                .Select(r => r.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Initializes sample data for testing purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void InitializeSampleData()
        {
            _requirements = new List<DonationRequirement>
            {
                new DonationRequirement
                {
                    RequirementID = "REQ-FAKE-001",
                    Category = "Quickly Perishable",
                    Title = "Fresh Meat & Poultry Requirements",
                    Description = "Requirements for donating fresh meat and poultry products to ensure food safety and quality.",
                    Guidelines = "All meat and poultry donations must meet USDA food safety standards. Products must be properly handled, stored, and transported to maintain freshness and prevent contamination.",
                    Requirements = "Must be commercially inspected and approved\nTemperature must be 40°F or below\nMaximum 48 hours from slaughter to donation\nProper packaging with original labels intact",
                    ProhibitedItems = "Spoiled or contaminated meat\nProducts without proper inspection marks\nHome-processed meat\nWild game (unless properly processed)",
                    StorageRequirements = "Keep refrigerated at 40°F or below. Use insulated containers with ice packs during transport.",
                    ExpirationInfo = "Must be donated within 48 hours of processing. Cannot accept products within 24 hours of expiration.",
                    ContactInfo = "Food Safety Coordinator: ext. 1234\nEmail: foodsafety@community.org",
                    DownloadURL = "http://community.org/downloads/meat-poultry-guide.pdf",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.Now.AddDays(-30),
                    UpdatedAt = DateTime.Now.AddDays(-5),
                    UpdatedBy = "admin"
                },
                new DonationRequirement
                {
                    RequirementID = "REQ-FAKE-002",
                    Category = "Quickly Perishable",
                    Title = "Dairy Products Requirements",
                    Description = "Requirements for donating dairy products including milk, cheese, and other dairy items.",
                    Guidelines = "Dairy products must be properly refrigerated and handled to prevent spoilage. All items should be from certified facilities and properly labeled.",
                    Requirements = "Pasteurized products only\nTemperature must be 40°F or below\nUnopened and properly sealed\nOriginal labels with expiration dates",
                    ProhibitedItems = "Unpasteurized dairy products\nOpened or damaged containers\nProducts past expiration dates\nHomemade dairy products",
                    StorageRequirements = "Refrigerate immediately at 40°F or below. Transport in coolers with ice packs.",
                    ExpirationInfo = "Must be donated at least 3 days before expiration date.",
                    ContactInfo = "Dairy Coordinator: ext. 1235\nEmail: dairy@community.org",
                    DownloadURL = "http://community.org/downloads/dairy-products-guide.pdf",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.Now.AddDays(-25),
                    UpdatedAt = DateTime.Now.AddDays(-3),
                    UpdatedBy = "admin"
                },
                new DonationRequirement
                {
                    RequirementID = "REQ-FAKE-003",
                    Category = "Non-Perishable",
                    Title = "Canned Goods Requirements",
                    Description = "Requirements for donating canned and packaged non-perishable food items.",
                    Guidelines = "Canned goods must be properly sealed, labeled, and within expiration dates to ensure safety and quality.",
                    Requirements = "Commercially canned/packaged only\nLabels intact and readable\nNo dents, rust, or swelling\nWithin 6 months of expiration date",
                    ProhibitedItems = "Dented, rusted, or bulging cans\nHomemade canned goods\nItems past expiration date\nDamaged or missing labels",
                    StorageRequirements = "Store in cool, dry place away from direct sunlight. Keep off concrete floors.",
                    ExpirationInfo = "Must be at least 6 months away from expiration date.",
                    ContactInfo = "Pantry Coordinator: ext. 1237\nEmail: pantry@community.org",
                    DownloadURL = "http://community.org/downloads/canned-goods-guide.pdf",
                    IsActive = true,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.Now.AddDays(-20),
                    UpdatedAt = DateTime.Now.AddDays(-10),
                    UpdatedBy = "admin"
                },
                new DonationRequirement
                {
                    RequirementID = "REQ-FAKE-004",
                    Category = "Quickly Perishable",
                    Title = "Fresh Produce Requirements",
                    Description = "Requirements for donating fresh fruits and vegetables to ensure quality and safety.",
                    Guidelines = "Fresh produce should be of good quality, free from damage, and properly handled to maintain freshness during distribution.",
                    Requirements = "Fresh, firm, and free from mold/rot\nNo signs of pest damage\nProperly sorted by type\nClean and free from soil/debris",
                    ProhibitedItems = "Moldy or rotten produce\nSigns of pest infestation\nHeavily bruised or damaged items\nProduce with chemical residue",
                    StorageRequirements = "Store in cool, dry place. Refrigerate if appropriate. Keep separate from meat products.",
                    ExpirationInfo = "Use within 2-5 days of donation depending on item type.",
                    ContactInfo = "Produce Coordinator: ext. 1236\nEmail: produce@community.org",
                    DownloadURL = "http://community.org/downloads/fresh-produce-guide.pdf",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.Now.AddDays(-15),
                    UpdatedAt = DateTime.Now.AddDays(-2),
                    UpdatedBy = "admin"
                }
            };
        }
    }
}
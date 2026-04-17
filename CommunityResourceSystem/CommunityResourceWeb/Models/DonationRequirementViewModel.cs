using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: View model for the donation requirements index page.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    
    /// </summary>
    public class DonationRequirementIndexViewModel
    {
        public List<DonationRequirement> Requirements { get; set; } = new List<DonationRequirement>();
        public List<string> Categories { get; set; } = new List<string>();
        public string? SelectedCategory { get; set; }
        public string? SearchTerm { get; set; }
        public int TotalRequirements => Requirements.Count;
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: View model for donation requirement details.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationRequirementDetailsViewModel
    {
        public DonationRequirement Requirement { get; set; } = new DonationRequirement();
        public List<DonationRequirement> RelatedRequirements { get; set; } = new List<DonationRequirement>();
        public bool CanDownload => !string.IsNullOrEmpty(Requirement.DownloadURL);
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: View model for creating/editing donation requirements (admin functionality).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationRequirementEditViewModel
    {
        public string RequirementID { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Guidelines { get; set; }
        public string? Requirements { get; set; }
        public string? ProhibitedItems { get; set; }
        public string? StorageRequirements { get; set; }
        public string? ExpirationInfo { get; set; }
        public string? ContactInfo { get; set; }
        public string? DownloadURL { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public string? UpdatedBy { get; set; }

        // For dropdown lists
        public List<string> AvailableCategories { get; set; } = new List<string>();
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: View model for donation requirement search results.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationRequirementSearchViewModel
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string? SelectedCategory { get; set; }
        public List<DonationRequirement> Results { get; set; } = new List<DonationRequirement>();
        public List<string> Categories { get; set; } = new List<string>();
        public int TotalResults => Results.Count;
        public bool HasResults => Results.Any();
    }
}

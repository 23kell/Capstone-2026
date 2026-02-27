

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a donation made by a user.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public class Donation
    {
        public string DonationID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string? ProviderID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? GivenName { get; set; }
        public string? FamilyName { get; set; }
        public string? DonationDescription { get; set; }
        public DateTime DonationDate { get; set; }
        public bool Active { get; set; } = true;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Declined
        public string HandoffType { get; set; } = "Drop-off"; // Drop-off, Pick-up
        public string? Notes { get; set; }
        public List<DonationLine> DonationLines { get; set; } = new List<DonationLine>();
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a single line item within a donation.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationLine
    {
        public int DonationLineID { get; set; }
        public required string DonationID { get; set; }
        public int ItemQuantity { get; set; }
        public string? LineDescription { get; set; }
        public bool Perishable { get; set; }
        public bool Active { get; set; } = true;
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class holds aggregated statistics for a user's donations.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public class UserDonationStats
    {
        public int TotalDonations { get; set; }
        public int TotalItems { get; set; }
        public int TotalQuantity { get; set; }
    }
}

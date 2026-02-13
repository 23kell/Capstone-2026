using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a donation made by a user.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/03/2026
    /// What Was Changed: Updated documentation and fixed nullability warnings.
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
        public List<DonationLine> DonationLines { get; set; } = new List<DonationLine>();
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a single line item within a donation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/02/2026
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
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class holds aggregated statistics for a user's donations.
    /// Last Updated By: 
    /// Last Updated: 02/02/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class UserDonationStats
    {
        public int TotalDonations { get; set; }
        public int TotalItems { get; set; }
        public int TotalQuantity { get; set; }
    }
}

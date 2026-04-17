using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for displaying donation offers in a shopping-like interface.
    ///          Used for UC-ADO-01 Review Donation Offers and user-facing catalog.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - Donation Offers Shopping Experience
    /// </summary>
    public class DonationOfferViewModel
    {
        public string DonationID { get; set; } = string.Empty;
        public string? ProviderID { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? GivenName { get; set; }
        public string? FamilyName { get; set; }
        public string? DonationDescription { get; set; }
        public DateTime DonationDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string HandoffType { get; set; } = "Drop-off";
        public string? Notes { get; set; }
        
        // Item details
        public List<DonationOfferLineViewModel> OfferLines { get; set; } = new List<DonationOfferLineViewModel>();
        
        // Availability info
        public int TotalQuantityAvailable { get; set; }
        public int TotalQuantityRequested { get; set; }
        public int QuantityRemaining => TotalQuantityAvailable - TotalQuantityRequested;
        public bool IsAvailable => QuantityRemaining > 0 && Status == "Approved";
        
        // Display helpers
        public string DisplayName => !string.IsNullOrEmpty(GivenName) ? $"{GivenName} {FamilyName}" : Email;
        public string StatusBadgeClass => GetStatusBadgeClass(Status);
        public string AvailabilityText => GetAvailabilityText();
        public string AvailabilityBadgeClass => GetAvailabilityBadgeClass();
        
        private string GetStatusBadgeClass(string status)
        {
            return status switch
            {
                "Pending" => "bg-warning text-dark",
                "Approved" => "bg-success text-white",
                "Completed" => "bg-info text-white",
                "Declined" => "bg-danger text-white",
                "Paused" => "bg-secondary text-white",
                _ => "bg-secondary text-white"
            };
        }
        
        private string GetAvailabilityText()
        {
            if (!IsAvailable)
            {
                if (QuantityRemaining <= 0)
                    return "Out of Stock";
                if (Status != "Approved")
                    return $"Status: {Status}";
            }
            return $"{QuantityRemaining} Available";
        }
        
        private string GetAvailabilityBadgeClass()
        {
            if (!IsAvailable)
            {
                if (QuantityRemaining <= 0)
                    return "bg-danger";
                return "bg-warning text-dark";
            }
            if (QuantityRemaining <= 5)
                return "bg-warning text-dark";
            return "bg-success";
        }
    }
    
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for individual donation offer line items.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationOfferLineViewModel
    {
        public int DonationLineID { get; set; }
        public string? ItemID { get; set; }
        public string LineDescription { get; set; } = string.Empty;
        public int ItemQuantity { get; set; }
        public int QuantityRequested { get; set; }
        public int QuantityRemaining => ItemQuantity - QuantityRequested;
        public bool Perishable { get; set; }
        public bool IsAvailable => QuantityRemaining > 0;
        
        // Item details from accepted items
        public string? ItemType { get; set; }
        public decimal? Weight { get; set; }
        public bool IsFragile { get; set; }
        public string? ItemImage { get; set; }
        public string DisplayName => !string.IsNullOrEmpty(ItemID) ? ItemID : LineDescription;
    }
    
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for the donation offers catalog index page.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationOffersIndexViewModel
    {
        public List<DonationOfferViewModel> AvailableOffers { get; set; } = new List<DonationOfferViewModel>();
        public List<DonationOfferViewModel> PendingOffers { get; set; } = new List<DonationOfferViewModel>();
        public string? SearchTerm { get; set; }
        public string? ItemTypeFilter { get; set; }
        public string? StatusFilter { get; set; }
        public List<string> AvailableItemTypes { get; set; } = new List<string>();
        public int TotalAvailable => AvailableOffers.Sum(o => o.QuantityRemaining);
    }
    
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for requesting a donation offer.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class RequestDonationOfferViewModel
    {
        public string DonationID { get; set; } = string.Empty;
        public DonationOfferViewModel? Offer { get; set; }
        
        [Required(ErrorMessage = "Please enter the quantity you need.")]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
        [Display(Name = "Quantity Needed")]
        public int RequestedQuantity { get; set; } = 1;
        
        [Required(ErrorMessage = "Please select a pickup date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Preferred Pickup Date")]
        [FutureDate(ErrorMessage = "Pickup date must be in the future.")]
        public DateTime PreferredPickupDate { get; set; } = DateTime.Today.AddDays(1);
        
        [Display(Name = "Handoff Type")]
        public string HandoffType { get; set; } = "Pick-up";
        
        [Display(Name = "Additional Notes")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
        
        [Display(Name = "Contact Phone")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? ContactPhone { get; set; }
    }
    
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for manager review of donation offers (UC-ADO-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - Manager Review Interface
    /// </summary>
    public class ReviewDonationOffersViewModel
    {
        public List<DonationOfferViewModel> PendingOffers { get; set; } = new List<DonationOfferViewModel>();
        public List<DonationOfferViewModel> ApprovedOffers { get; set; } = new List<DonationOfferViewModel>();
        public List<DonationOfferViewModel> DeclinedOffers { get; set; } = new List<DonationOfferViewModel>();
        public int TotalPending => PendingOffers.Count;
        public int TotalApproved => ApprovedOffers.Count;
        public int TotalDeclined => DeclinedOffers.Count;
    }
    
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: ViewModel for the result of a donation offer request.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationOfferRequestResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? DonationID { get; set; }
        public string? RequestID { get; set; }
        public DateTime? PickupDate { get; set; }
    }
}

using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for displaying donation details with pause/reschedule options.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class DonationDetailViewModel
    {
        public Donation Donation { get; set; } = null!;
        public List<DonationLine> DonationLines { get; set; } = new();
        public bool CanReschedule { get; set; }
        public bool CanPause { get; set; }
        public bool CanResume { get; set; }
        public int TotalItemCount => DonationLines?.Sum(l => l.ItemQuantity) ?? 0;
        public decimal TotalValue => TotalItemCount * 10m;
        public string StatusBadgeClass => GetStatusBadgeClass(Donation.Status);
        public string HandoffTypeIcon => GetHandoffTypeIcon(Donation.HandoffType);

        private string GetStatusBadgeClass(string status)
        {
            return status switch
            {
                "Pending" => "bg-warning text-dark",
                "Approved" => "bg-success text-white",
                "Completed" => "bg-info text-white",
                "Paused" => "bg-secondary text-white",
                "Declined" => "bg-danger text-white",
                _ => "bg-secondary text-white"
            };
        }

        private string GetHandoffTypeIcon(string handoffType)
        {
            return handoffType switch
            {
                "Drop-off" => "📦",
                "Pick-up" => "🚚",
                _ => "📋"
            };
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for creating new donations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class CreateDonationViewModel
    {
        [Required(ErrorMessage = "Please enter the item name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Item name must be between 2 and 100 characters.")]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a quantity.")]
        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Contains Perishable Items")]
        public bool IsPerishable { get; set; }

        [Required(ErrorMessage = "Please provide a description of your donation.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters.")]
        [Display(Name = "Donation Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a donation date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Donation Date")]
        public DateTime DonationDate { get; set; }

        [Display(Name = "Service Provider (Optional)")]
        public string? ProviderID { get; set; }

        [Required(ErrorMessage = "Please select a handoff type.")]
        [Display(Name = "Handoff Type")]
        public string HandoffType { get; set; } = "Drop-off";

        [Display(Name = "Additional Notes")]
        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for rescheduling donations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class RescheduleDonationViewModel
    {
        public string DonationID { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CurrentDonationDate { get; set; }

        [Required(ErrorMessage = "Please select a new donation date.")]
        [DataType(DataType.Date)]
        [Display(Name = "New Donation Date")]
        [FutureDate(ErrorMessage = "Donation date must be in the future.")]
        public DateTime NewDonationDate { get; set; }

        [Display(Name = "Reason for Rescheduling")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
        public string? Reason { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for pausing donations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class PauseDonationViewModel
    {
        public string DonationID { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CurrentDonationDate { get; set; }
        public string CurrentStatus { get; set; } = string.Empty;

        [Display(Name = "Reason for Pausing")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
        public string? Reason { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: Custom validation attribute for future dates.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date <= DateTime.Today)
                {
                    return new ValidationResult("Date must be in the future.");
                }
            }
            return ValidationResult.Success;
        }
    }
}

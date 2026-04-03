using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    public class DonationEditViewModel
    {
        [Required]
        public string DonationID { get; set; }

        [Required]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; }

        [Required]
        [Range(1, 10000)]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Delivery Type")]
        public string HandoffType { get; set; }

        [Display(Name = "Perishable")]
        public bool IsPerishable { get; set; }

        public string? Notes { get; set; }
        
        // For informational display
        public string? CurrentStatus { get; set; }
        public string? Email { get; set; }
        public string? OriginalDescription { get; set; }
    }
}

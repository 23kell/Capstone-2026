using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    public class DonationEditViewModel
    {
        [Required]
        public string DonationID { get; set; }

        public string SelectedItemID { get; set; } = "";

        [StringLength(100, MinimumLength = 2, ErrorMessage = "Item name must be between 2 and 100 characters.")]
        public string OtherItemName { get; set; } = "";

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

        public string ItemName 
        { 
            get 
            {
                if (!string.IsNullOrEmpty(SelectedItemID) && SelectedItemID != "OTHER")
                {
                    return SelectedItemID;
                }
                return OtherItemName;
            }
        }
    }
}
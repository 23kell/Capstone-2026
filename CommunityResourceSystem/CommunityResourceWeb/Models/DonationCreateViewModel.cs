using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    public class DonationCreateViewModel
    {
        public string SelectedItemID { get; set; } = "";

        [StringLength(100, MinimumLength = 2, ErrorMessage = "Item name must be between 2 and 100 characters.")]
        public string OtherItemName { get; set; } = "";

        [Range(1, 9999, ErrorMessage = "Quantity must be a positive number.")]
        public int Quantity { get; set; } = 1;

        [Required(ErrorMessage = "Please select a facility.")]
        public string ProviderID { get; set; } = "47474747-4747-4747-4747-474747474747";

        [Required]
        public string HandoffType { get; set; } = "Drop-off";

        public bool IsPerishable { get; set; } = false;

        public bool IsAreaOfGreatestNeed { get; set; } = false;

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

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

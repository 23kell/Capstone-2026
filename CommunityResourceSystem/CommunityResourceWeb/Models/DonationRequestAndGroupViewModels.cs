using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // UC-GRP-39  —  Create Donation Request ViewModels
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for the UC-GRP-39 Create Donation Request web form.
    ///          Captures the address/instruction header and one or more
    ///          line items. The controller creates a PickupDeliveryDetail
    ///          record first, then creates the DonationRequest referencing it.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestCreateViewModel
    {
        // ── Address / PickupDeliveryDetail fields ─────────────────────────────

        [Required(ErrorMessage = "Street address is required.")]
        [StringLength(150)]
        [Display(Name = "Street Address")]
        public string StreetAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required.")]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zip code is required.")]
        [StringLength(10)]
        [Display(Name = "Zip Code")]
        public string ZipCode { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Special Instruction (optional)")]
        public string? SpecialInstruction { get; set; } = string.Empty;

        // ── Line items ────────────────────────────────────────────────────────

        /// <summary>Raw comma-separated item entries submitted from the form.
        /// Each entry is "ItemID|Quantity|Perishable(true/false)".</summary>
        public string LineItemsRaw { get; set; } = string.Empty;

        /// <summary>Parsed line items — populated by the controller before
        /// passing the VM back to the view on validation failure.</summary>
        public List<DonationRequestLineInput> LineItems { get; set; }
            = new List<DonationRequestLineInput>();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Represents a single parsed line item from the donation request
    ///          form, used for validation-failure re-population.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestLineInput
    {
        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(150)]
        [Display(Name = "Item")]
        public string ItemID { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        public bool Perishable { get; set; } = false;
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for the donation request confirmation page shown
    ///          after a successful submission.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestConfirmationViewModel
    {
        public int DonationRequestID { get; set; }
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public int LineItemCount { get; set; }
    }

    // =========================================================================
    // CRS-VT-74 / CRS-VT-75  —  Coordinator Group ViewModels
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for CRS-VT-74 (Create Coordinator Group) web form.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CoordinatorGroupCreateViewModel
    {
        [Required(ErrorMessage = "Group name is required.")]
        [StringLength(50, ErrorMessage = "Group name cannot exceed 50 characters.")]
        [Display(Name = "Group Name")]
        public string GroupName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for CRS-VT-75 (Edit Coordinator Group) web form.
    ///          Carries both the new and old name for optimistic concurrency.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CoordinatorGroupEditViewModel
    {
        public int GroupID { get; set; }

        [Required(ErrorMessage = "Group name is required.")]
        [StringLength(50, ErrorMessage = "Group name cannot exceed 50 characters.")]
        [Display(Name = "Group Name")]
        public string GroupName { get; set; } = string.Empty;

        /// <summary>Captured at GET time for optimistic concurrency on POST.</summary>
        public string OriginalGroupName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/08/2026
    /// Summary: ViewModel for the CoordinatorGroup Index page (My Groups).
    ///          Carries the list of groups owned by the logged-in coordinator
    ///          for display in the selection grid, mirroring the WPF
    ///          EditCoordinatorGroupPage group picker.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CoordinatorGroupIndexViewModel
    {
        public List<DataDomain.CoordinatorGroup> Groups { get; set; }
            = new List<DataDomain.CoordinatorGroup>();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/08/2026
    /// Summary: ViewModel for the Admin Manage Coordinator Groups page
    ///          (CRS-VT-76 — Deactivate a Coordinator Group).
    ///          Carries the full list of all groups across all users so the
    ///          Admin can deactivate or reactivate them from a single view.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CoordinatorGroupManageViewModel
    {
        public List<DataDomain.CoordinatorGroup> Groups { get; set; }
            = new List<DataDomain.CoordinatorGroup>();
    }

}

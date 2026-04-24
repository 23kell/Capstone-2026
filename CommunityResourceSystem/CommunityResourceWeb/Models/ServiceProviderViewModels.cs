// Creator:        Edward McKeown
// Created:        03/07/2026
// Summary:        Web-layer ViewModels for the Service Provider MVC pages.
//                 Wraps DataDomain types and adds filter/display state needed
//                 by the views. Keeps the presentation layer decoupled from
//                 domain objects where extra UI state is required.
// Last Updated By: Edward McKeown
// Last Updated:    04/17/2026
// What Was Changed: Made ProviderID and UserID nullable to fix implicit required
//                   validation on Create. Added AssignedUserID and AvailableUsers
//                   to support admin user selection dropdown. Made all optional
//                   string fields nullable to suppress implicit required inference.
//                   Updated ToDomain() and FromDomain() to map AssignedUserID.

using DataDomain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SP-14 / CRS-SP-15  —  Index (List + Filter)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: ViewModel for the Service Provider list/filter view.
    ///          Carries both the result set and the current filter state so the
    ///          view can re-populate the filter bar after a POST-redirect-GET.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/17/2026
    /// What Was Changed: Made ProviderID and UserID nullable to fix implicit required
    ///                  validation on Create. Added AssignedUserID and AvailableUsers
    ///                   to support admin user selection dropdown. Made all optional
    ///                   string fields nullable to suppress implicit required inference.
    ///                   Updated ToDomain() and FromDomain() to map AssignedUserID.
    /// </summary>
    public class ServiceProviderIndexViewModel
    {
        // ── Filter inputs ────────────────────────────────────────────────────
        public string SearchText { get; set; }
        public string ServiceType { get; set; }
        public string City { get; set; }
        public string ActiveFilter { get; set; } = "active";

        // ── Filter dropdown options ──────────────────────────────────────────
        public List<string> ServiceTypes { get; set; } = new();
        public List<string> Cities { get; set; } = new();

        // ── Results ──────────────────────────────────────────────────────────
        public List<ServiceProviderViewModel> Providers { get; set; } = new();
    }

    // =========================================================================
    // CRS-SP-13 / CRS-SP-17  —  Create / Edit form
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: ViewModel for the unified Create/Edit service provider form.
    ///          Mirrors the ServiceProvider domain model fields with DataAnnotations
    ///          for client-side and server-side validation. ProviderID and UserID are
    ///          nullable because ProviderID is auto-generated on Create and UserID is
    ///          set via AssignedUserID dropdown selection rather than direct input.
    ///          All optional string fields are nullable to suppress .NET 8 implicit
    ///          required inference on non-nullable reference types.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/17/2026
    /// What Was Changed: Made ProviderID and UserID nullable. Made all optional string
    ///                   fields nullable (Website, OperatingHours, Description,
    ///                   ServiceAreas, EligibilityRequirements, BeforeInstructions,
    ///                   DuringInstructions, AfterInstructions, RecommendedArrivalWindow)
    ///                   to fix implicit required validation failures on Create.
    ///                   Added AssignedUserID with [Required] for the admin user
    ///                   selection dropdown. Added AvailableUsers SelectListItem
    ///                   collection to back the dropdown in the view.
    /// </summary>
    public class ServiceProviderFormViewModel
    {
        // Hidden — populated on edit, empty on create
        public string? ProviderID { get; set; }
        public string? UserID { get; set; }

        [Required(ErrorMessage = "A user must be assigned to this provider.")]
        [Display(Name = "Assigned User")]
        public string AssignedUserID { get; set; }

        public List<SelectListItem> AvailableUsers { get; set; } = new();

        [Required(ErrorMessage = "Organization Name is required")]
        [StringLength(250)]
        [Display(Name = "Organization Name")]
        public string OrganizationName { get; set; }

        [Required(ErrorMessage = "Contact Name is required")]
        [StringLength(100)]
        [Display(Name = "Contact Name")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(250)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Street Address is required")]
        [StringLength(500)]
        [Display(Name = "Street Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        [StringLength(50)]
        public string State { get; set; }

        [Required(ErrorMessage = "Zip Code is required")]
        [StringLength(15)]
        [Display(Name = "Zip Code")]
        public string ZipCode { get; set; }

        [Required(ErrorMessage = "Service Type is required")]
        [StringLength(50)]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; }

        public string? Description { get; set; }
        public string? Website { get; set; }
        public string? OperatingHours { get; set; }

        // Pre-fill profile fields
        public string? ServiceAreas { get; set; }
        public string? EligibilityRequirements { get; set; }
        public string? BeforeInstructions { get; set; }
        public string? DuringInstructions { get; set; }
        public string? AfterInstructions { get; set; }

        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }

        [Display(Name = "Recommended Arrival Window")]
        public string? RecommendedArrivalWindow { get; set; }

        // ── Helpers ──────────────────────────────────────────────────────────

        public bool IsEditMode => !string.IsNullOrWhiteSpace(ProviderID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Maps a ServiceProvider domain object to this ViewModel.
        ///          Pre-selects AssignedUserID from the domain UserID so the
        ///          assigned user dropdown is correctly pre-populated on Edit.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Added AssignedUserID = p.UserID mapping to pre-select
        ///                   the current owner in the assigned user dropdown on Edit.
        /// </summary>
        public static ServiceProviderFormViewModel FromDomain(DataDomain.ServiceProvider p) => new()
        {
            ProviderID = p.ProviderID,
            UserID = p.UserID,
            AssignedUserID = p.UserID,
            OrganizationName = p.OrganizationName,
            ContactName = p.ContactName,
            Email = p.Email,
            PhoneNumber = p.PhoneNumber,
            Address = p.Address,
            City = p.City,
            State = p.State,
            ZipCode = p.ZipCode,
            ServiceType = p.ServiceType,
            Description = p.Description,
            Website = p.Website,
            OperatingHours = p.OperatingHours,
            ServiceAreas = p.ServiceAreas,
            EligibilityRequirements = p.EligibilityRequirements,
            BeforeInstructions = p.BeforeInstructions,
            DuringInstructions = p.DuringInstructions,
            AfterInstructions = p.AfterInstructions,
            OnlineBooking = p.OnlineBooking,
            PhoneCheckIn = p.PhoneCheckIn,
            OnlineQueueSystem = p.OnlineQueueSystem,
            RecommendedArrivalWindow = p.RecommendedArrivalWindow
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Maps this ViewModel back to a ServiceProvider domain object
        ///          for passing to the logic layer. Uses AssignedUserID as the
        ///          authoritative source for UserID on both Create and Edit.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/17/2026
        /// What Was Changed: Updated UserID mapping to use AssignedUserID ?? UserID
        ///                   so the admin's dropdown selection is honored on Create
        ///                   while Edit fallback is preserved.
        /// </summary>
        public DataDomain.ServiceProvider ToDomain() => new DataDomain.ServiceProvider
        {
            ProviderID = ProviderID,
            UserID = AssignedUserID ?? UserID,
            OrganizationName = OrganizationName,
            ContactName = ContactName,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Address = Address,
            City = City,
            State = State,
            ZipCode = ZipCode,
            ServiceType = ServiceType,
            Description = Description,
            Website = Website,
            OperatingHours = OperatingHours,
            ServiceAreas = ServiceAreas,
            EligibilityRequirements = EligibilityRequirements,
            BeforeInstructions = BeforeInstructions,
            DuringInstructions = DuringInstructions,
            AfterInstructions = AfterInstructions,
            OnlineBooking = OnlineBooking,
            PhoneCheckIn = PhoneCheckIn,
            OnlineQueueSystem = OnlineQueueSystem,
            RecommendedArrivalWindow = RecommendedArrivalWindow
        };
    }
}
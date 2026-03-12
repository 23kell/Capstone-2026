// Creator:        Edward McKeown
// Created:        03/07/2026
// Summary:        Web-layer ViewModels for the Service Provider MVC pages.
//                 Wraps DataDomain types and adds filter/display state needed
//                 by the views. Keeps the presentation layer decoupled from
//                 domain objects where extra UI state is required.
// Last Updated By: Edward McKeown
// Last Updated:    03/07/2026
// What Was Changed: Initial Creation.

using DataDomain;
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
    /// Last Updated: 03/07/2026
    /// What Was Changed: Initial Creation.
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
    ///          for client-side and server-side validation.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/07/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceProviderFormViewModel
    {
        // Hidden — populated on edit, empty on create
        public string ProviderID { get; set; }
        public string UserID { get; set; }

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

        public string Description { get; set; }
        public string Website { get; set; }
        public string OperatingHours { get; set; }

        // Pre-fill profile fields
        public string ServiceAreas { get; set; }
        public string EligibilityRequirements { get; set; }
        public string BeforeInstructions { get; set; }
        public string DuringInstructions { get; set; }
        public string AfterInstructions { get; set; }

        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }

        [Display(Name = "Recommended Arrival Window")]
        public string RecommendedArrivalWindow { get; set; }

        // ── Helpers ──────────────────────────────────────────────────────────

        public bool IsEditMode => !string.IsNullOrWhiteSpace(ProviderID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Maps a ServiceProvider domain object to this ViewModel.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static ServiceProviderFormViewModel FromDomain(DataDomain.ServiceProvider p) => new()
        {
            ProviderID = p.ProviderID,
            UserID = p.UserID,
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
        ///          for passing to the logic layer.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public DataDomain.ServiceProvider ToDomain() => new DataDomain.ServiceProvider
        {
            ProviderID = ProviderID,
            UserID = UserID,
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
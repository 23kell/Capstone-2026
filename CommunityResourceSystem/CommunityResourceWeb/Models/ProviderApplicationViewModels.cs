// Creator:         Edward McKeown
// Created:         03/29/2026
// Summary:         Web-layer ViewModels for the Service Provider Application
//                  MVC pages. Covers the applicant submission form (CRS-SP-81),
//                  the admin list view (CRS-SYS-104), the admin detail view
//                  (CRS-SYS-105), and the approve/deny action (CRS-SYS-106).
// Last Updated By: Edward McKeown
// Last Updated:    03/29/2026
// What Was Changed: Initial Creation

using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SP-81 — Submit Service Provider Application (applicant form)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the prospective provider's application
    ///                     submission form. Maps to the web Apply page.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ProviderApplicationFormViewModel
    {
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

        // Optional fields — typed as nullable string so model binding
        // does not treat an empty submission as a validation failure.
        [StringLength(250)]
        public string? Website { get; set; }

        [StringLength(500)]
        [Display(Name = "Operating Hours")]
        public string? OperatingHours { get; set; }

        [StringLength(4000)]
        public string? Description { get; set; }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Maps this ViewModel to a ServiceProviderApplication
        ///                     domain object. UserID is set by the controller from
        ///                     the authenticated user's claims.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ServiceProviderApplication ToDomain(string userID)
        {
            return new ServiceProviderApplication
            {
                UserID = userID,
                OrganizationName = OrganizationName,
                ContactName = ContactName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Address = Address,
                City = City,
                State = State,
                ZipCode = ZipCode,
                ServiceType = ServiceType,
                Website = Website,
                OperatingHours = OperatingHours,
                Description = Description
            };
        }
    }

    // =========================================================================
    // CRS-SYS-104 — View Pending Applications (admin list)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin application list/filter view.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ProviderApplicationIndexViewModel
    {
        public string StatusFilter { get; set; } = "Pending";
        public List<ProviderApplicationRowViewModel> Applications { get; set; } = new();
    }

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Row ViewModel for a single application in the admin list.
    ///                     Adds display-ready computed properties.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ProviderApplicationRowViewModel
    {
        public int ApplicationID { get; set; }
        public string OrganizationName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string ServiceType { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }

        public string StatusBadgeClass => Status switch
        {
            "Pending" => "badge bg-warning text-dark",
            "Approved" => "badge bg-success",
            "Denied" => "badge bg-danger",
            _ => "badge bg-secondary"
        };

        public string SubmittedDisplay => SubmittedAt.ToString("MMM d, yyyy");

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Factory method from domain object.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public static ProviderApplicationRowViewModel FromDomain(ServiceProviderApplication app)
        {
            return new ProviderApplicationRowViewModel
            {
                ApplicationID = app.ApplicationID,
                OrganizationName = app.OrganizationName,
                ContactName = app.ContactName,
                Email = app.Email,
                ServiceType = app.ServiceType,
                City = app.City,
                State = app.State,
                Status = app.Status,
                SubmittedAt = app.SubmittedAt
            };
        }
    }

    // =========================================================================
    // CRS-SYS-105 / CRS-SYS-106 — Detail + Approve/Deny
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin application detail and review page.
    ///                     Carries the full application plus the review notes input
    ///                     for the Approve/Deny form.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ProviderApplicationDetailViewModel
    {
        public ServiceProviderApplication Application { get; set; }

        [StringLength(1000)]
        [Display(Name = "Admin Notes")]
        public string ReviewNotes { get; set; }

        // Computed display helpers
        public string StatusBadgeClass => Application?.Status switch
        {
            "Pending" => "badge bg-warning text-dark fs-6",
            "Approved" => "badge bg-success fs-6",
            "Denied" => "badge bg-danger fs-6",
            _ => "badge bg-secondary fs-6"
        };

        public bool IsPending => Application?.IsPending ?? false;

        public string ReviewedDisplay => Application?.ReviewedAt.HasValue == true
            ? Application.ReviewedAt.Value.ToString("MMM d, yyyy h:mm tt")
            : "—";
    }
}
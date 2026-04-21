using System;
using System.ComponentModel.DataAnnotations;
using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/02/2026
    /// Summary: The view model for the filter view of a provider restriction.
    /// Last Updated By: Lawson Bradenburg
    /// Last Updated: 04/02/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ProviderRestrictionIndexViewModel
    {
        public int RestrictionID { get; set; }
        public string? ActiveFilter { get; set; } = "Active";
       public string? RestrictionType { get; set; }
       public string? ProviderID { get; set; }
        [Display(Name = "Restriction Reason")]
        public string RestrictionReason { get; set; }
        [Display(Name = "User ID")]
        public string UserID { get; set; }
        [Display(Name = "Full Name")]
        public string FullName { get; set; }
        [Display(Name = "Restriction Duration")]
        public DateTime? RestrictionDuration { get; set; }
        public string? OrganizationName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartDate { get; set; }
       public DateTime? EndDate { get; set; }
        public bool Active { get; set; }

        [Display(Name = "Status Label")]
        public string? StatusLabel => Active ? "Active" : "Inactive";

        [Display(Name = "Expiration Text")]
        public string? ExpirationText =>
            RestrictionDuration == null
                ? "Permanent"
                : RestrictionDuration.Value.ToString("MM/dd/yyyy");

        public List<string> RestrictionTypes { get; set; } = new();
        public List<ProviderRestrictionVM> Restrictions { get; set; } = new();
        public List<DataDomain.ServiceProvider> ServiceProviders { get; set; } = new();
    }

    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/05/2026
    /// Summary: The view model for dealing the forms regarding provider restrictions.
    /// Last Updated By: Lawson Bradenburg
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ProviderRestrictionFormViewModel()
    {
        public int RestrictionID { get; set; }
        
        public string UserID { get; set; }

        [Required(ErrorMessage ="An email is required for a restriction.")]
        [Display(Name = "Email")]
        public string Email {  get; set; }

        [Required(ErrorMessage = "A reason is required for a restriction.")]
        [Display(Name = "Restriction Reason")]
        public string RestrictionReason { get; set; }

        public DateTime? RestrictionDuration { get; set; }
        public string? AdditionalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }


        public string? ProviderID { get; set; }
        [Required(ErrorMessage = "Must select a type for the restriction.")]
        [Display(Name = "Restriction Type")]
        public string? RestrictionType { get; set; }
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }
        [Display(Name = "Organization Name")]
        public string? OrganizationName { get; set; }

        public string? StatusLabel => Active ? "Active" : "Inactive";

        public string? ExpirationText =>
            RestrictionDuration == null
                ? "Permanent"
                : RestrictionDuration.Value.ToString("MM/dd/yyyy");


        public List<string> RestrictionTypes { get; set; } = new();

        public List<DataDomain.ServiceProvider> ServiceProviders { get; set; } = new();
    }
}

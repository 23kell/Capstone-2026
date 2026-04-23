// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        Web-layer ViewModel for the Referral Create page (CRS-SYS-55).
//                 Carries form fields, validation attributes, and the provider
//                 dropdown list without polluting the DataDomain Referral class.
// Last Updated By: Edward McKeown
// Last Updated:    03/20/2026
// What Was Changed: Initial Creation.

using DataDomain;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the Create Referral form (CRS-SYS-55). Mirrors the
    ///          field set from the WPF CreateReferralRecord page and the Referral
    ///          data dictionary. Carries the provider dropdown list so the controller
    ///          can re-populate it if validation fails on POST.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralCreateViewModel
    {
        // ── Provider & Priority ───────────────────────────────────────────────

        [Required(ErrorMessage = "Please select a service provider.")]
        [Display(Name = "Service Provider")]
        public string ProviderID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        [Display(Name = "Priority Level")]
        public string Priority { get; set; } = "Normal";

        // ── Referral Details ──────────────────────────────────────────────────

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        [Display(Name = "Request Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1,000 characters.")]
        [Display(Name = "Request Description")]
        public string? Description { get; set; }

        // ── Referred Person Contact ───────────────────────────────────────────

        [Required(ErrorMessage = "Given name is required.")]
        [StringLength(100, ErrorMessage = "Given name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$",
            ErrorMessage = "Please use letters, spaces, hyphens, or apostrophes only.")]
        [Display(Name = "Given Name")]
        public string ReferredGivenName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Family name is required.")]
        [StringLength(100, ErrorMessage = "Family name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$",
            ErrorMessage = "Please use letters, spaces, hyphens, or apostrophes only.")]
        [Display(Name = "Family Name")]
        public string ReferredFamilyName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters.")]
        [Display(Name = "Email Address")]
        public string? ReferredEmail { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        [Display(Name = "Phone Number")]
        public string? ReferredPhone { get; set; }

        [Display(Name = "Preferred Contact Method")]
        public string? PreferredContactMethod { get; set; }

        // ── Special Considerations ────────────────────────────────────────────

        [StringLength(1000, ErrorMessage = "Considerations cannot exceed 1,000 characters.")]
        [Display(Name = "Special Considerations")]
        public string? Considerations { get; set; }

        [Display(Name = "Veteran")]
        public bool IsVeteran { get; set; }

        [Display(Name = "Senior Citizen (65+)")]
        public bool IsSenior { get; set; }

        [Display(Name = "Person with Disability")]
        public bool HasDisability { get; set; }

        // ── Provider dropdown data ────────────────────────────────────────────
        // Populated by the controller — not bound from the form POST
        public List<DataDomain.ServiceProvider> Providers { get; set; } = new();
    }


    // =========================================================================
    // CRS-SYS-56  —  My Referrals List
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the My Referrals list page (CRS-SYS-56).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralListViewModel
    {
        public List<ReferralListCardViewModel> ReferralCards { get; set; } = new();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for a single referral in the list view.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralListCardViewModel
    {
        public int ReferralID { get; }
        public string Title { get; }
        public string Status { get; }
        public string Priority { get; }
        public string ProviderName { get; }
        public string ReferredFullName { get; }
        public string StatusCssClass { get; }
        public string PriorityCssClass { get; }

        public ReferralListCardViewModel(Referral r, string providerName)
        {
            ReferralID = r.ReferralID;
            Title = r.Title;
            Status = r.Status;
            Priority = r.Priority;
            ProviderName = providerName;
            ReferredFullName =
                $"{r.ReferredGivenName} {r.ReferredFamilyName}".Trim();

            StatusCssClass = ReferralStatusHelper.NormalizeStatus(r.Status) switch
            {
                "Assigned" => "badge-status-assigned",
                "InProgress" => "badge-status-inprogress",
                "Resolved" => "badge-status-resolved",
                "Closed" => "badge-status-closed",
                _ => "badge-status-submitted"
            };

            PriorityCssClass = r.Priority switch
            {
                "Urgent" => "badge-priority-urgent",
                "Low" => "badge-priority-low",
                _ => "badge-priority-normal"
            };
        }
    }

    // =========================================================================
    // CRS-SYS-49  —  Referral Detail
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the Referral Detail page (CRS-SYS-49).
    ///          Wraps the Referral domain object with display helpers.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralDetailViewModel
    {
        public Referral Referral { get; }
        public string ProviderName { get; }
        public int StatusStep { get; }  // 1=Submitted 2=Assigned 3=InProgress 4=Resolved

        public string ContactMethodDisplay => Referral.PreferredContactMethod switch
        {
            "email" => "Email",
            "phone" => "Phone",
            _ => "No preference"
        };

        public ReferralDetailViewModel(Referral referral, string providerName)
        {
            Referral = referral;
            ProviderName = providerName;
            StatusStep = ReferralStatusHelper.NormalizeStatus(referral.Status) switch
            {
                "Assigned" => 2,
                "InProgress" => 3,
                "Resolved" => 4,
                "Closed" => 0,   // terminal — no step on the four-step bar lights up
                _ => 1    // Submitted (or unknown — default to first step)
            };
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: Web-layer helper for normalizing Referral.Status strings into
    ///          their canonical PascalCase form. Mirrors the NormalizeStatus
    ///          method on the WPF ReferralDetailPage / ReferralListPage so
    ///          the web and desktop layers agree on what "InProgress",
    ///          "In Progress", "in progress", and "IN PROGRESS" should map
    ///          to. Sits in this file (rather than a separate Helpers folder)
    ///          because it's only used by the Referral ViewModels — if a
    ///          third file ever needs it, hoist it to its own file then.
    ///
    ///          Canonical forms returned:
    ///            "Submitted" | "Assigned" | "InProgress" | "Resolved" | "Closed"
    ///
    ///          Closed is a distinct terminal state from Resolved (referrals
    ///          that left the lifecycle without resolution). Unknown values
    ///          are returned trimmed but otherwise unchanged.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    internal static class ReferralStatusHelper
    {
        public static string NormalizeStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return string.Empty;
            string collapsed = new string(
                status.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLowerInvariant();
            return collapsed switch
            {
                "submitted" => "Submitted",
                "assigned" => "Assigned",
                "inprogress" => "InProgress",
                "resolved" => "Resolved",
                "closed" => "Closed",
                _ => status.Trim()
            };
        }
    }
}
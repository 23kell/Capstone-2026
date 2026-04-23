// Creator:         Edward McKeown
// Created:         04/18/2026
// Summary:         Web-layer ViewModels for ServiceReferralCaseController.
//                  Includes the list, detail, create, edit, assign, close,
//                  client history, and report ViewModels, plus UserOption
//                  and RoleOption transport types for dropdowns.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Added RoleOptions collection to Create + Assign VMs and
//                   new RoleOption transport type. Supports the cascading
//                   Role → Employee dropdown.

using DataAccessInterfaces;
using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SYS-56 — Case list
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Top-level ViewModel for the Case list page. Carries the
    ///          current filter state and the card list.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseListViewModel
    {
        public List<ServiceReferralCaseCardViewModel> CaseCards { get; set; } =
            new List<ServiceReferralCaseCardViewModel>();
        public bool IncludeClosed { get; set; }
        public bool AllCasesView { get; set; }
        public bool SupervisorMode { get; set; }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Card ViewModel for a single case on the list page.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseCardViewModel
    {
        public int CaseID { get; }
        public string CaseTitle { get; }
        public string ClientDisplayName { get; }
        public string ClientUserID { get; }
        public string ReferralType { get; }
        public string Status { get; }
        public string Priority { get; }
        public string StatusCssClass { get; }
        public string PriorityCssClass { get; }
        public string OpenedDateDisplay { get; }

        public ServiceReferralCaseCardViewModel(
            ServiceReferralCase c, string clientDisplayName)
        {
            CaseID = c.CaseID;
            CaseTitle = c.CaseTitle;
            ClientDisplayName = clientDisplayName ?? c.ClientUserID;
            ClientUserID = c.ClientUserID;
            ReferralType = c.ReferralType;
            Status = c.Status;
            Priority = c.Priority;
            OpenedDateDisplay = c.OpenedDate.ToString("MMM d, yyyy");

            StatusCssClass = c.Status switch
            {
                "Open" => "badge-status-submitted",
                "InProgress" => "badge-status-inprogress",
                "Closed" => "badge-status-resolved",
                _ => "badge-status-submitted"
            };

            PriorityCssClass = c.Priority switch
            {
                "Urgent" => "badge-priority-urgent",
                "Low" => "badge-priority-low",
                _ => "badge-priority-normal"
            };
        }
    }

    // =========================================================================
    // CRS-SYS-56 — Case detail
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Detail ViewModel — wraps the case, its resolved display
    ///          names, notes, and edit-permission flag.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseDetailViewModel
    {
        public ServiceReferralCase Case { get; }
        public List<ServiceReferralCaseNote> Notes { get; }
        public string ClientDisplayName { get; }
        public string AssignedEmployeeDisplayName { get; }
        public string CreatedByEmployeeDisplayName { get; }
        public string ClosedByEmployeeDisplayName { get; }
        public string AssignedProviderName { get; }
        public Dictionary<string, string> UserLookup { get; }
        public bool CanEdit { get; set; }

        public string StatusCssClass => Case.Status switch
        {
            "Open" => "badge-status-submitted",
            "InProgress" => "badge-status-inprogress",
            "Closed" => "badge-status-resolved",
            _ => "badge-status-submitted"
        };

        public string PriorityCssClass => Case.Priority switch
        {
            "Urgent" => "badge-priority-urgent",
            "Low" => "badge-priority-low",
            _ => "badge-priority-normal"
        };

        public ServiceReferralCaseDetailViewModel(
            ServiceReferralCase c,
            List<ServiceReferralCaseNote> notes,
            Dictionary<string, string> userLookup,
            string assignedProviderName)
        {
            Case = c;
            Notes = notes ?? new List<ServiceReferralCaseNote>();
            UserLookup = userLookup ?? new Dictionary<string, string>();
            AssignedProviderName = assignedProviderName ?? string.Empty;
            ClientDisplayName = Lookup(c.ClientUserID);
            AssignedEmployeeDisplayName =
                string.IsNullOrEmpty(c.AssignedEmployeeID)
                    ? "(unassigned)"
                    : Lookup(c.AssignedEmployeeID);
            CreatedByEmployeeDisplayName = Lookup(c.CreatedByEmployeeID);
            ClosedByEmployeeDisplayName =
                string.IsNullOrEmpty(c.ClosedByEmployeeID)
                    ? string.Empty
                    : Lookup(c.ClosedByEmployeeID);
        }

        private string Lookup(string id) =>
            !string.IsNullOrEmpty(id) &&
            UserLookup.TryGetValue(id, out var name) &&
            !string.IsNullOrWhiteSpace(name)
                ? name : id ?? "(unknown)";
    }

    // =========================================================================
    // CRS-SYS-55 — Create case
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Form ViewModel for Creating a new case. Contains RoleOptions
    ///          for the cascading Role filter, and an empty-on-first-render
    ///          EmployeeOptions that populates client-side after a role is
    ///          picked.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/21/2026
    /// What Was Changed: Added RoleOptions for cascading Role→Employee
    ///                   dropdown. EmployeeOptions now fills client-side.
    ///                   Which status-filter radio is selected. Values: "all",
    ///                   "active" (default), "submitted". The Razor view reads
    ///                   this on render and also re-reads it on radio change
    ///                   via vanilla JS to re-filter the datalist client-side.
    ///                   Dropdown list of all referrals in the system, populated
    ///                   by the controller's GET Create. Web view filters this
    ///                   list client-side via the ReferralFilter radio value.
    /// </summary>
    public class ServiceReferralCaseCreateViewModel
    {
        [Required(ErrorMessage = "Please select a client.")]
        [Display(Name = "Client")]
        public string ClientUserID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Case title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        [Display(Name = "Case Title")]
        public string CaseTitle { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1,000 characters.")]
        [Display(Name = "Description")]
        public string CaseDescription { get; set; }

        [Required]
        [Display(Name = "Referral Type")]
        public string ReferralType { get; set; } = "General";

        [Required]
        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Normal";

        [Display(Name = "Assigned Employee")]
        public string AssignedEmployeeID { get; set; }

        [Display(Name = "Assigned Service Provider")]
        public string AssignedServiceProviderID { get; set; }

        [Display(Name = "Source Referral ID (optional)")]
        public int? SourceRecipientReferralID { get; set; }

        // Dropdown data — controller-populated
        public List<UserOption> ClientOptions { get; set; } = new List<UserOption>();
        public List<RoleOption> RoleOptions { get; set; } = new List<RoleOption>();
        public List<UserOption> EmployeeOptions { get; set; } = new List<UserOption>();
        public List<DataDomain.ServiceProvider> ProviderOptions { get; set; } =
            new List<DataDomain.ServiceProvider>();
        public List<ReferralDropdownOption> AvailableReferrals { get; set; } =
            new List<ReferralDropdownOption>();
        public string ReferralFilter { get; set; } = "active";
        public static List<string> ReferralTypeChoices => new List<string>
        {
            "General", "Housing", "Food", "Healthcare", "Legal", "Utilities",
            "Employment", "Mental Health", "Substance Abuse", "Education", "Other"
        };

        public static List<string> PriorityChoices => new List<string>
        { "Low", "Normal", "Urgent" };
    }

    // =========================================================================
    // CRS-SYS-57 — Edit case
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Form ViewModel for Editing an existing case's editable fields.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseEditViewModel
    {
        public int CaseID { get; set; }

        [Required(ErrorMessage = "Case title is required.")]
        [StringLength(200)]
        [Display(Name = "Case Title")]
        public string CaseTitle { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Description")]
        public string CaseDescription { get; set; }

        [Required]
        [Display(Name = "Referral Type")]
        public string ReferralType { get; set; } = "General";

        [Required]
        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Normal";

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Open";

        public static ServiceReferralCaseEditViewModel FromDomain(
            ServiceReferralCase c) => new ServiceReferralCaseEditViewModel
            {
                CaseID = c.CaseID,
                CaseTitle = c.CaseTitle,
                CaseDescription = c.CaseDescription,
                ReferralType = c.ReferralType,
                Priority = c.Priority,
                Status = c.Status
            };

        public static List<string> ReferralTypeChoices =>
            ServiceReferralCaseCreateViewModel.ReferralTypeChoices;
        public static List<string> PriorityChoices =>
            ServiceReferralCaseCreateViewModel.PriorityChoices;
        public static List<string> StatusChoices =>
            new List<string> { "Open", "InProgress" };
    }

    // =========================================================================
    // CRS-SYS-59 — Assign case
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Form ViewModel for reassigning a case. Uses the cascading
    ///          Role → Employee dropdown pattern.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Added RoleOptions for cascading dropdown.
    /// </summary>
    public class ServiceReferralCaseAssignViewModel
    {
        public int CaseID { get; set; }
        public string CaseTitle { get; set; } = string.Empty;

        [Display(Name = "Assigned Employee")]
        public string AssignedEmployeeID { get; set; }

        [Display(Name = "Assigned Service Provider")]
        public string AssignedServiceProviderID { get; set; }

        [Display(Name = "Assigned Service List")]
        public int? AssignedServiceListID { get; set; }

        // Dropdown data
        public List<RoleOption> RoleOptions { get; set; } = new List<RoleOption>();
        public List<UserOption> EmployeeOptions { get; set; } = new List<UserOption>();
        public List<DataDomain.ServiceProvider> ProviderOptions { get; set; } =
            new List<DataDomain.ServiceProvider>();

        public static ServiceReferralCaseAssignViewModel FromDomain(
            ServiceReferralCase c) => new ServiceReferralCaseAssignViewModel
            {
                CaseID = c.CaseID,
                CaseTitle = c.CaseTitle,
                AssignedEmployeeID = c.AssignedEmployeeID,
                AssignedServiceProviderID = c.AssignedServiceProviderID,
                AssignedServiceListID = c.AssignedServiceListID
            };
    }

    // =========================================================================
    // CRS-SYS-58 — Close case
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Form ViewModel for closing a case.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseCloseViewModel
    {
        public int CaseID { get; set; }
        public string CaseTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Closure reason is required.")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
        [Display(Name = "Closure Reason")]
        public string ClosureReason { get; set; } = string.Empty;
    }

    // =========================================================================
    // CRS-SYS-60 — Client history
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: ViewModel for the client history page.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseClientHistoryViewModel
    {
        public string ClientUserID { get; set; }
        public string ClientDisplayName { get; set; }
        public List<ServiceReferralCaseCardViewModel> CaseCards { get; set; } =
            new List<ServiceReferralCaseCardViewModel>();
    }

    // =========================================================================
    // CRS-SYS-61 — Report
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: ViewModel for the report page.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceReferralCaseReportViewModel
    {
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public List<ServiceReferralCaseReportRow> Rows { get; set; } =
            new List<ServiceReferralCaseReportRow>();

        public int TotalCount => Rows?.Sum(r => r.CaseCount) ?? 0;
    }

    // =========================================================================
    // Shared — UserOption transport
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: Transport type for a user option in a dropdown. Wraps
    ///          UserID + display name. Used by Create, Edit, Assign.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/18/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserOption
    {
        public string UserID { get; }
        public string DisplayText { get; }

        public UserOption(User u)
        {
            UserID = u.UserID;
            string name = $"{u.GivenName} {u.FamilyName}".Trim();
            DisplayText = string.IsNullOrWhiteSpace(name) ? u.UserID : name;
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/21/2026
    /// Summary: Display wrapper for a Referral used by the Create Case
    ///          view's "Source Referral" searchable datalist. Includes
    ///          the raw Status so client-side JS can filter by
    ///          All / Active / Submitted without a server round-trip.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/21/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralDropdownOption
    {
        public int ReferralID { get; set; }
        public string DisplayText { get; set; }
        public string Status { get; set; }   // "Submitted" | "Assigned" | "InProgress" | "Resolved" | "Closed"

        public ReferralDropdownOption() { }

        public ReferralDropdownOption(DataDomain.Referral r)
        {
            ReferralID = r.ReferralID;
            Status = r.Status ?? string.Empty;

            string name = $"{r.ReferredGivenName} {r.ReferredFamilyName}".Trim();
            if (string.IsNullOrWhiteSpace(name)) name = "(unnamed)";

            string title = (r.Title ?? string.Empty).Trim();
            if (title.Length > 40) title = title.Substring(0, 37) + "...";

            string statusShown = string.IsNullOrWhiteSpace(r.Status)
                ? "(no status)" : r.Status;

            DisplayText = $"#{r.ReferralID}  ·  {name}  ·  {title}  ·  {statusShown}";
        }
    }

    // =========================================================================
    // Shared — RoleOption transport
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: Transport type for a role option in a dropdown. Wraps
    ///          RoleID + display text. Used by the cascading Role→Employee
    ///          pattern on Create and Assign forms. DisplayText falls back
    ///          to RoleID when RoleDescription is empty.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class RoleOption
    {
        public string RoleID { get; }
        public string DisplayText { get; }

        public RoleOption(SystemRole r)
        {
            RoleID = r.RoleID;
            DisplayText = string.IsNullOrWhiteSpace(r.RoleDescription)
                ? r.RoleID
                : $"{r.RoleID} — {r.RoleDescription}";
        }
    }
}
// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        Web-layer ViewModels for the Role list/filter/search pages.
//                 CRS-SYS-64: Filter Applications by Role and Status
//                 CRS-SYS-80: Filter List of User Roles
//                 CRS-SYS-81: Search List of User Roles
// Last Updated By: Edward McKeown
// Last Updated:   03/27/2026
// What Was Changed: Added DataAnnotations to RoleListViewModel filter fields.

using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the System Role list page. Carries the filtered
    ///          role cards and all filter state so the view can re-populate
    ///          controls after a GET.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/27/2026
    /// What Was Changed: Added DataAnnotations to filter fields.
    /// </summary>
    public class RoleListViewModel
    {
        [MaxLength(100, ErrorMessage = "Search text cannot exceed 100 characters.")]
        [Display(Name = "Search")]
        public string? SearchText { get; set; }

        [Display(Name = "Admin Filter")]
        public string? AdminFilter { get; set; }

        [Display(Name = "Status")]
        public string? ActiveFilter { get; set; } = "active";

        public List<RoleCardViewModel> RoleCards { get; set; } = new();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for a single SystemRole in the list view.
    ///          Derives badge colors and labels from domain object fields.
    ///          Read-only — populated from domain object, not model-bound.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class RoleCardViewModel
    {
        public string RoleID { get; }
        public string RoleDescription { get; }
        public bool IsAdmin { get; }
        public bool RoleActive { get; }
        public string AdminBadgeText { get; }
        public string AdminBadgeCss { get; }
        public string ActiveBadgeCss { get; }
        public string ActiveLabel { get; }

        public RoleCardViewModel(SystemRole r)
        {
            RoleID = r.RoleID;
            RoleDescription = r.RoleDescription;
            IsAdmin = r.IsAdmin;
            RoleActive = r.RoleActive;
            AdminBadgeText = r.IsAdmin ? "Admin" : "Standard";
            AdminBadgeCss = r.IsAdmin ? "bg-danger" : "bg-info";
            ActiveBadgeCss = r.RoleActive ? "bg-success" : "bg-secondary";
            ActiveLabel = r.RoleActive ? "Active" : "Inactive";
        }
    }
}
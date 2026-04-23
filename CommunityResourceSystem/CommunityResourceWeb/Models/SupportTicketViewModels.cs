// Creator:         Edward McKeown
// Created:         03/29/2026
// Summary:         Web-layer ViewModels for Support Ticket admin pages
//                  (CRS-SYS-111/112/113) and User Warning History (CRS-SYS-116).
// Last Updated By: Edward McKeown
// Last Updated:    03/29/2026
// What Was Changed: Initial Creation.

using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SYS-111 — Support Ticket List
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin support ticket list/filter view.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketIndexViewModel
    {
        public string StatusFilter { get; set; } = "Open";
        public List<SupportTicketRowViewModel> Tickets { get; set; } = new();
    }

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Row ViewModel for a single ticket in the admin list.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketRowViewModel
    {
        public int TicketID { get; set; }
        public string UserID { get; set; }
        public string TicketSubject { get; set; }
        public string TicketStatus { get; set; }
        public string ReviewerAssigned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string StatusBadgeClass => TicketStatus switch
        {
            "Open" => "badge bg-danger",
            "In Progress" => "badge bg-warning text-dark",
            "Resolved" => "badge bg-success",
            "Closed" => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };

        public string CreatedDisplay => CreatedAt.ToString("MMM d, yyyy");
        public string UpdatedDisplay => UpdatedAt.HasValue
                                         ? UpdatedAt.Value.ToString("MMM d, yyyy")
                                         : "—";

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Factory method from domain object.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public static SupportTicketRowViewModel FromDomain(SupportTicket t)
        {
            return new SupportTicketRowViewModel
            {
                TicketID = t.TicketID,
                UserID = t.UserID,
                TicketSubject = t.TicketSubject,
                TicketStatus = t.TicketStatus,
                ReviewerAssigned = t.ReviewerAssigned,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            };
        }
    }

    // =========================================================================
    // CRS-SYS-111 / CRS-SYS-112 / CRS-SYS-113 — Ticket Detail + Actions
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin ticket detail and action page.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketDetailViewModel
    {
        public SupportTicket Ticket { get; set; }

        [Display(Name = "New Status")]
        public string NewStatus { get; set; }

        public string StatusBadgeClass => Ticket?.TicketStatus switch
        {
            "Open" => "badge bg-danger fs-6",
            "In Progress" => "badge bg-warning text-dark fs-6",
            "Resolved" => "badge bg-success fs-6",
            "Closed" => "badge bg-secondary fs-6",
            _ => "badge bg-light text-dark fs-6"
        };

        public bool CanAct => Ticket?.IsOpen ?? false;

        public string UpdatedDisplay => Ticket?.UpdatedAt.HasValue == true
            ? Ticket.UpdatedAt.Value.ToString("MMM d, yyyy h:mm tt")
            : "—";
    }

    // =========================================================================
    // CRS-SYS-116 — User Warning History
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin user warning history page.
    ///                     Carries the target user's ID and their full restriction
    ///                     history from the RestrictedUser table.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class UserWarningHistoryViewModel
    {
        public string TargetUserID { get; set; }
        public string TargetUserName { get; set; }
        public List<RestrictedUser> History { get; set; } = new();

        public int TotalCount => History.Count;
        public int ActiveCount => History.Count(r => r.Active);
        public int WarningCount => History.Count(r =>
            r.RestrictionType.Equals("Warning", StringComparison.OrdinalIgnoreCase));
        public int BanCount => History.Count(r =>
            r.RestrictionType.Equals("Ban", StringComparison.OrdinalIgnoreCase));
    }

    // =========================================================================
    // CRS-SYS-116 — User Lookup (searchable user list entry point)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ViewModel for the admin user lookup page — a searchable
    ///                     table of all users with a direct "View History" link per row.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class UserLookupViewModel
    {
        public string Search { get; set; }
        public List<UserLookupRowViewModel> Users { get; set; } = new();
    }

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Row ViewModel for a single user in the lookup table.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class UserLookupRowViewModel
    {
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public string ActiveBadgeClass => IsActive
            ? "badge bg-success" : "badge bg-secondary";
        public string ActiveLabel => IsActive ? "Active" : "Inactive";

        public static UserLookupRowViewModel FromDomain(DataDomain.User u)
        {
            return new UserLookupRowViewModel
            {
                UserID = u.UserID,
                FullName = $"{u.GivenName} {u.FamilyName}".Trim(),
                Email = u.Email ?? "—",
                IsActive = u.IsActive
            };
        }
    }
}
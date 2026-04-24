// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Web-layer ViewModels for CRS-SYS-40 (Create Support Ticket).
//                  Sits alongside SupportTicketViewModels.cs — does NOT modify it.
//                  Same namespace, four VMs:
//                    - SupportTicketCreateViewModel         — self-service form
//                    - SupportTicketCreateOnBehalfViewModel — admin-on-behalf-of form
//                    - MyTicketsViewModel                   — user-facing list
//                    - SupportTicketConfirmationViewModel   — post-submit page
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Replaced raw TargetUserID input with a user-search workflow.
//                   SupportTicketCreateOnBehalfViewModel now carries the search
//                   query, a list of matching users, and a "user has been picked"
//                   flag so the view can toggle between "search for a user" and
//                   "fill out the ticket" modes without a full page nav.

using DataDomain;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SYS-40 — Self-Service Create
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the user-facing "Submit Support Ticket"
    ///                     form. The UserID is read from the auth cookie by the
    ///                     controller.
    ///                     CRS-SYS-40 — Create Support Ticket (self-service).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketCreateViewModel
    {
        [Required(ErrorMessage = "Please describe your issue in a short subject line.")]
        [StringLength(255, ErrorMessage = "Subject cannot exceed 255 characters.")]
        [Display(Name = "Subject")]
        public string TicketSubject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe what's happening in detail.")]
        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string TicketDescription { get; set; } = string.Empty;
    }

    // =========================================================================
    // CRS-SYS-40 — Admin "Create on Behalf Of" Create
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the admin-facing "Create Ticket on
    ///                     Behalf of a User" form. Implements a two-phase
    ///                     workflow on a single page:
    ///                       Phase 1: admin types a name/email and searches.
    ///                                SearchResults carries the matches.
    ///                       Phase 2: admin picks a user from the results.
    ///                                HasSelectedUser becomes true, Subject /
    ///                                Description fields are shown, and submit
    ///                                becomes available.
    ///                     Validation attributes deliberately NOT applied to
    ///                     TargetUserID — it's set server-side when the admin
    ///                     selects a result row and validated manually in the
    ///                     POST action so search-phase submits don't trip
    ///                     form-wide ModelState errors.
    ///                     CRS-SYS-40 — Create Support Ticket (admin path).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added search workflow: SearchQuery, SearchResults,
    ///                     TargetUserFullName, TargetUserEmail, HasSelectedUser.
    ///                     Removed [Required] from TargetUserID — enforced by
    ///                     controller so the search-phase submit doesn't fail
    ///                     form validation.
    /// </summary>
    public class SupportTicketCreateOnBehalfViewModel
    {
        // ── Phase 1: user search ────────────────────────────────────────────
        [Display(Name = "Search for a user")]
        public string SearchQuery { get; set; } = string.Empty;

        public List<SupportTicketUserPickerRow> SearchResults { get; set; } = new();

        public bool SearchSubmitted { get; set; }

        public bool HasSearchResults => SearchResults != null && SearchResults.Count > 0;

        // ── Phase 2: selected user ──────────────────────────────────────────
        // Set via hidden fields once the admin clicks "Select" on a result row.
        public string TargetUserID { get; set; } = string.Empty;
        public string TargetUserFullName { get; set; } = string.Empty;
        public string TargetUserEmail { get; set; } = string.Empty;

        public bool HasSelectedUser =>
            !string.IsNullOrWhiteSpace(TargetUserID);

        // ── Ticket fields (only meaningful once a user is selected) ─────────
        [StringLength(255, ErrorMessage = "Subject cannot exceed 255 characters.")]
        [Display(Name = "Subject")]
        public string TicketSubject { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string TicketDescription { get; set; } = string.Empty;
    }

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Row VM for a single user in the admin "Create Ticket
    ///                     on Behalf of a User" search results. Mirrors the
    ///                     columns from UserLookupRowViewModel (used elsewhere
    ///                     for CRS-SYS-116) so admins see the same Name / Email
    ///                     / Active pattern no matter which page they're on.
    ///                     CRS-SYS-40 — Create Support Ticket (admin path).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketUserPickerRow
    {
        public string UserID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string ActiveBadgeClass => IsActive
            ? "badge bg-success" : "badge bg-secondary";
        public string ActiveLabel => IsActive ? "Active" : "Inactive";

        public static SupportTicketUserPickerRow FromDomain(User u)
        {
            return new SupportTicketUserPickerRow
            {
                UserID = u.UserID,
                FullName = $"{u.GivenName} {u.FamilyName}".Trim(),
                Email = u.Email ?? "—",
                IsActive = u.IsActive
            };
        }
    }

    // =========================================================================
    // CRS-SYS-40 — My Tickets (user-facing list)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the user-facing "My Tickets" list.
    ///                     Reuses SupportTicketRowViewModel from the existing
    ///                     SupportTicketViewModels.cs so status badges and
    ///                     date formatting stay consistent with the admin list.
    ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class MyTicketsViewModel
    {
        public List<SupportTicketRowViewModel> Tickets { get; set; } = new();

        public bool HasAnyTickets => Tickets != null && Tickets.Count > 0;
        public int OpenCount => Tickets.Count(t => t.TicketStatus == "Open");
        public int InProgressCount => Tickets.Count(t => t.TicketStatus == "In Progress");
        public int ResolvedCount => Tickets.Count(t => t.TicketStatus == "Resolved");
        public int ClosedCount => Tickets.Count(t => t.TicketStatus == "Closed");
    }

    // =========================================================================
    // CRS-SYS-40 — Submission Confirmation
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Lightweight VM for the "thanks, we got your ticket"
    ///                     confirmation page shown after a successful submit.
    ///                     CRS-SYS-40 — Create Support Ticket.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketConfirmationViewModel
    {
        public int TicketID { get; set; }
        public string TicketSubject { get; set; } = string.Empty;
    }
}
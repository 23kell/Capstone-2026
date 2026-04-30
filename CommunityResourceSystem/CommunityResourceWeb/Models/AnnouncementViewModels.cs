// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Web-layer ViewModels for the Announcement feature
//                  (CRS-SP-63 list + CRS-SP-64 sidebar/home-page recent).
//                  Carries the data shapes the Razor views need without
//                  exposing DataDomain objects directly, matching the
//                  pattern used by SupportTicketViewModels.cs.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using DataDomain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SP-63 — Index (list view)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the Announcement list page. Carries
    ///                     the row list plus the active-only filter state so
    ///                     the checkbox survives POST-backs.
    ///                     CRS-SP-63 — View announcement list.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class AnnouncementIndexViewModel
    {
        public bool ActiveOnly { get; set; } = true;

        public List<AnnouncementRowViewModel> Announcements { get; set; } = new();

        public bool HasAny => Announcements != null && Announcements.Count > 0;
    }

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Row VM for the announcement list table. Derives
    ///                     display-friendly fields from the domain object so
    ///                     the Razor view stays free of formatting logic.
    ///                     CRS-SP-63 — View announcement list.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class AnnouncementRowViewModel
    {
        public string AnnouncementID { get; set; } = string.Empty;
        public string AnnouncementTitle { get; set; } = string.Empty;
        public string AnnouncementType { get; set; } = string.Empty;
        public string Importance { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime? BeginDisplayAt { get; set; }
        public DateTime? EndDisplayAt { get; set; }

        public string BeginDisplay => BeginDisplayAt?.ToString("MMM d, yyyy") ?? "—";
        public string EndDisplay => EndDisplayAt?.ToString("MMM d, yyyy") ?? "—";

        // Bootstrap badge classes keyed off the Importance text.
        public string ImportanceBadgeClass => Importance?.ToLowerInvariant() switch
        {
            "high" => "badge bg-danger",
            "medium" => "badge bg-warning text-dark",
            "normal" => "badge bg-info text-dark",
            "low" => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };

        public static AnnouncementRowViewModel FromDomain(Announcement a)
        {
            return new AnnouncementRowViewModel
            {
                AnnouncementID = a.AnnouncementID ?? string.Empty,
                AnnouncementTitle = a.AnnouncementTitle ?? string.Empty,
                AnnouncementType = a.AnnouncementType ?? string.Empty,
                Importance = a.Importance ?? string.Empty,
                Location = a.Location ?? string.Empty,
                BeginDisplayAt = a.BeginDisplayAt,
                EndDisplayAt = a.EndDisplayAt
            };
        }
    }

    // =========================================================================
    // CRS-SP-63 — Details (single record)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the read-only announcement detail page.
    ///                     Thin wrapper over the domain object since the detail
    ///                     view shows every field.
    ///                     CRS-SP-63 — View announcement list (drill-down).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class AnnouncementDetailViewModel
    {
        public Announcement Announcement { get; set; } = new();

        public string BeginDisplay =>
            Announcement.BeginDisplayAt?.ToString("MMM d, yyyy h:mm tt") ?? "—";
        public string EndDisplay =>
            Announcement.EndDisplayAt?.ToString("MMM d, yyyy h:mm tt") ?? "—";
        public string ImportantDateDisplay =>
            Announcement.ImportantDateTime?.ToString("MMM d, yyyy h:mm tt") ?? "—";

        public string ImportanceBadgeClass =>
            Announcement.Importance?.ToLowerInvariant() switch
            {
                "high" => "badge bg-danger",
                "medium" => "badge bg-warning text-dark",
                "normal" => "badge bg-info text-dark",
                "low" => "badge bg-secondary",
                _ => "badge bg-light text-dark"
            };
    }

    // =========================================================================
    // CRS-SP-63 — Create (admin-only post form)
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the admin-only "Post New Announcement"
    ///                     form. Mirrors the AnnouncementManager.AddAnnouncement
    ///                     parameter list with DataAnnotations for the required
    ///                     fields.
    ///                     CRS-SP-63 — View announcement list (create path).
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class AnnouncementCreateViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        [Display(Name = "Title")]
        public string AnnouncementTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Details are required.")]
        [Display(Name = "Details")]
        [DataType(DataType.MultilineText)]
        public string AnnouncementDetails { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required.")]
        [Display(Name = "Type")]
        public string AnnouncementType { get; set; } = "General";

        [Required(ErrorMessage = "Importance is required.")]
        [Display(Name = "Importance")]
        public string Importance { get; set; } = "Normal";

        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Begin-display date is required.")]
        [Display(Name = "Begin displaying on")]
        [DataType(DataType.DateTime)]
        public DateTime? BeginDisplayAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "End-display date is required.")]
        [Display(Name = "Stop displaying on")]
        [DataType(DataType.DateTime)]
        public DateTime? EndDisplayAt { get; set; } = DateTime.Now.AddDays(14);

        [Display(Name = "Important date/time")]
        [DataType(DataType.DateTime)]
        public DateTime? ImportantDateTime { get; set; }

        [Display(Name = "Group Name")]
        public string GroupsName { get; set; } = string.Empty;

        // Dropdown source lists for the view.
        public static List<string> TypeChoices => new()
        {
            "General", "Cancellation", "Reschedule", "Location Change", "System"
        };
        public static List<string> ImportanceChoices => new()
        {
            "High", "Medium", "Normal", "Low"
        };
    }

    // =========================================================================
    // CRS-SP-64 — Home Page / Sidebar recent announcements
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            ViewModel for the three recent-announcement cards
    ///                     rendered on the authenticated home page via
    ///                     _RecentAnnouncements.cshtml. Lean on purpose —
    ///                     only the fields the card template binds to.
    ///                     CRS-SP-64 — Home-page recent announcements.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class RecentAnnouncementCardViewModel
    {
        public string AnnouncementID { get; set; } = string.Empty;
        public string AnnouncementTitle { get; set; } = string.Empty;
        public string Importance { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime? BeginDisplayAt { get; set; }
        public string DetailsPreview { get; set; } = string.Empty;

        public string ImportanceBadgeClass => Importance?.ToLowerInvariant() switch
        {
            "high" => "badge bg-danger",
            "medium" => "badge bg-warning text-dark",
            "normal" => "badge bg-info text-dark",
            "low" => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };

        public string PostedDisplay =>
            BeginDisplayAt?.ToString("MMM d, yyyy") ?? "";

        public static RecentAnnouncementCardViewModel FromDomain(Announcement a)
        {
            string details = a.AnnouncementDetails ?? string.Empty;
            string preview = details.Length > 140
                ? details.Substring(0, 140).TrimEnd() + "…"
                : details;

            return new RecentAnnouncementCardViewModel
            {
                AnnouncementID = a.AnnouncementID ?? string.Empty,
                AnnouncementTitle = a.AnnouncementTitle ?? string.Empty,
                Importance = a.Importance ?? string.Empty,
                Location = a.Location ?? string.Empty,
                BeginDisplayAt = a.BeginDisplayAt,
                DetailsPreview = preview
            };
        }
    }
}
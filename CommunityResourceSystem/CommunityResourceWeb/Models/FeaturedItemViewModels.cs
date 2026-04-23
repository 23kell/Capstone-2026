using System;
using System.Collections.Generic;
using DataDomain;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // FeaturedItemIndexViewModel
    // =========================================================================

    /// <summary>
    /// Creator:         Edward McKeown
    /// Created:         04/06/2026
    /// Summary:         ViewModel for the Featured Services list page (CRS-SYS-02).
    ///                  Carries the paginated card list, active filter state, and
    ///                  pagination metadata. Replaces ServiceListIndexViewModel now
    ///                  that the page aggregates across all service-type tables.
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/06/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class FeaturedItemIndexViewModel
    {
        // ── Filter state (round-tripped through GET query string) ─────────────
        public string SearchText { get; set; } = string.Empty;
        public string LocationFilter { get; set; } = string.Empty;   // "" | "local" | "virtual"
        public string CategoryFilter { get; set; } = string.Empty;   // "" | SourceType constant

        // ── Pagination ────────────────────────────────────────────────────────
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalCount { get; set; } = 0;

        // ── Card data ─────────────────────────────────────────────────────────
        public List<FeaturedItemCardViewModel> Cards { get; set; } = new();

        // ── Available category filter options (populated by controller) ───────
        public List<string> AvailableCategories { get; set; } = new();
    }

    // =========================================================================
    // FeaturedItemCardViewModel
    // =========================================================================

    /// <summary>
    /// Creator:         Edward McKeown
    /// Created:         04/06/2026
    /// Summary:         Presentation-layer card ViewModel for one FeaturedItem row on
    ///                  the Featured Services list page. Maps a FeaturedItem domain
    ///                  object to compact, bindable display properties plus the routing
    ///                  tokens the detail link needs (SourceType + SourceID).
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/06/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class FeaturedItemCardViewModel
    {
        // ── Routing (passed to detail action as query-string params) ──────────
        public string SourceID { get; }
        public string SourceType { get; }

        // ── Card display ──────────────────────────────────────────────────────
        public string Title { get; }
        public string DescriptionExcerpt { get; }
        public string CategoryLabel { get; }
        public string Availability { get; }
        public string RequirementsSummary { get; }
        public string LocationSummary { get; }
        public bool HasLocation { get; }

        /// <summary>
        /// Creator:         Edward McKeown
        /// Created:         04/06/2026
        /// Summary:         Maps a FeaturedItem domain object to card display properties.
        ///                  Truncates Description to 130 chars and Requirements to 60 chars
        ///                  so cards maintain uniform height in the grid.
        /// Last Updated By: Edward McKeown
        /// Last Updated:    04/06/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedItemCardViewModel(FeaturedItem item)
        {
            SourceID = item.SourceID;
            SourceType = item.SourceType;
            Title = item.Title ?? "Unnamed Service";
            CategoryLabel = item.CategoryLabel ?? item.SourceType;
            HasLocation = item.HasLocation;
            LocationSummary = string.IsNullOrWhiteSpace(item.LocationSummary)
                ? (item.HasLocation ? "Location on file" : "Virtual / Online")
                : item.LocationSummary;

            DescriptionExcerpt = string.IsNullOrWhiteSpace(item.Description)
                ? "No description available."
                : item.Description.Length > 130
                    ? item.Description.Substring(0, 127) + "..."
                    : item.Description;

            Availability = string.IsNullOrWhiteSpace(item.Availability)
                ? "See service for hours"
                : item.Availability;

            RequirementsSummary = string.IsNullOrWhiteSpace(item.Requirements)
                ? string.Empty
                : item.Requirements.Length > 60
                    ? item.Requirements.Substring(0, 57) + "..."
                    : item.Requirements;
        }
    }

    // =========================================================================
    // FeaturedItemDetailViewModel
    // =========================================================================

    /// <summary>
    /// Creator:         Edward McKeown
    /// Created:         04/06/2026
    /// Summary:         ViewModel for the Featured Services detail page (CRS-SYS-02
    ///                  Alternative Flow 3b). Carries the full FeaturedItem data plus
    ///                  the filter state needed to reconstruct the "Back" link to the
    ///                  correct filtered list position.
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/06/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class FeaturedItemDetailViewModel
    {
        // ── Back-link state ───────────────────────────────────────────────────
        public string SearchText { get; set; } = string.Empty;
        public string LocationFilter { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = string.Empty;

        // ── Identity ──────────────────────────────────────────────────────────
        public string SourceID { get; }
        public string SourceType { get; }

        // ── Header ────────────────────────────────────────────────────────────
        public string Title { get; }
        public string CategoryLabel { get; }

        // ── Body ─────────────────────────────────────────────────────────────
        public string Description { get; }
        public string Availability { get; }
        public string Requirements { get; }
        public string LocationSummary { get; }
        public bool HasLocation { get; }

        // ── Contact ───────────────────────────────────────────────────────────
        public string Phone { get; }
        public string Email { get; }
        public string Website { get; }

        // ── Instructions ─────────────────────────────────────────────────────
        public string BeforeInstructions { get; }
        public string DuringInstructions { get; }
        public string AfterInstructions { get; }
        public string SpecialNotes { get; }

        // ── Computed helpers ──────────────────────────────────────────────────
        public bool HasPhone => !string.IsNullOrWhiteSpace(Phone);
        public bool HasEmail => !string.IsNullOrWhiteSpace(Email);
        public bool HasWebsite => !string.IsNullOrWhiteSpace(Website);
        public bool HasBefore => !string.IsNullOrWhiteSpace(BeforeInstructions);
        public bool HasDuring => !string.IsNullOrWhiteSpace(DuringInstructions);
        public bool HasAfter => !string.IsNullOrWhiteSpace(AfterInstructions);
        public bool HasNotes => !string.IsNullOrWhiteSpace(SpecialNotes);
        public bool HasAnyInstructions => HasBefore || HasDuring || HasAfter || HasNotes;

        /// <summary>
        /// Creator:         Edward McKeown
        /// Created:         04/06/2026
        /// Summary:         Maps a FeaturedItem domain object to all detail display
        ///                  properties. Back-link state is set by the controller after
        ///                  construction.
        /// Last Updated By: Edward McKeown
        /// Last Updated:    04/06/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedItemDetailViewModel(FeaturedItem item)
        {
            SourceID = item.SourceID;
            SourceType = item.SourceType;
            Title = item.Title ?? "Unnamed Service";
            CategoryLabel = item.CategoryLabel ?? item.SourceType;
            Description = item.Description ?? string.Empty;
            Availability = item.Availability ?? string.Empty;
            Requirements = item.Requirements ?? string.Empty;
            HasLocation = item.HasLocation;
            LocationSummary = string.IsNullOrWhiteSpace(item.LocationSummary)
                ? (item.HasLocation ? "Location on file" : "Virtual / Online")
                : item.LocationSummary;
            Phone = item.Phone ?? string.Empty;
            Email = item.Email ?? string.Empty;
            Website = item.Website ?? string.Empty;
            BeforeInstructions = item.BeforeInstructions ?? string.Empty;
            DuringInstructions = item.DuringInstructions ?? string.Empty;
            AfterInstructions = item.AfterInstructions ?? string.Empty;
            SpecialNotes = item.SpecialNotes ?? string.Empty;
        }
    }
}
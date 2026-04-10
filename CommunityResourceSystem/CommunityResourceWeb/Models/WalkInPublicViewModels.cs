// Creator:        Edward McKeown
// Created:        03/19/2026
// Summary:        Web-layer ViewModels for the seeker-facing Walk-In Public MVC pages.
//                 These carry display-only data for the Index (search + filter list)
//                 and Detail (provider page) views without polluting the DataDomain
//                 ServiceProvider or WalkInPeriod classes with web concerns.
// Last Updated By: Edward McKeown
// Last Updated:    03/19/2026
// What Was Changed: Initial Creation.

using DataDomain;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SR-05 / CRS-SR-06  —  Index (Search + Filter)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: ViewModel for the seeker-facing walk-in provider search and filter
    ///          page. Carries the result cards, filter state, and dropdown options
    ///          so the view can re-populate filter controls after a GET redirect.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPublicIndexViewModel
    {
        // ── Filter inputs ────────────────────────────────────────────────────
        public string? SearchText { get; set; }
        public string? ServiceType { get; set; }
        public string? City { get; set; }

        // ── Filter dropdown options ──────────────────────────────────────────
        public List<string> ServiceTypes { get; set; } = new();
        public List<string> Cities { get; set; } = new();

        // ── Results ──────────────────────────────────────────────────────────
        public List<WalkInPublicProviderCardViewModel> ProviderCards { get; set; } = new();
    }

    // =========================================================================
    // Card ViewModel — used by Index view for each provider card
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Presentation-layer ViewModel for a single walk-in provider card
    ///          in the Index list. Derives display properties from a ServiceProvider
    ///          domain object and the count of active walk-in periods.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPublicProviderCardViewModel
    {
        public string ProviderID { get; }
        public string OrganizationName { get; }
        public string ServiceType { get; }
        public string CityState { get; }
        public string Address { get; }
        public string PhoneNumber { get; }
        public string DescriptionExcerpt { get; }
        public string WalkInPeriodSummary { get; }
        public string BadgeLabel { get; }
        public string BadgeCssClass { get; }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Maps a ServiceProvider domain object and active period count
        ///          to card display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInPublicProviderCardViewModel(
            DataDomain.ServiceProvider provider,
            int activePeriodCount)
        {
            ProviderID = provider.ProviderID;
            OrganizationName = provider.OrganizationName;
            ServiceType = provider.ServiceType;
            CityState = $"{provider.City}, {provider.State}";
            Address = provider.Address ?? string.Empty;
            PhoneNumber = provider.PhoneNumber ?? string.Empty;

            DescriptionExcerpt = string.IsNullOrWhiteSpace(provider.Description)
                ? "No description available."
                : provider.Description.Length > 140
                    ? provider.Description.Substring(0, 137) + "…"
                    : provider.Description;

            WalkInPeriodSummary = activePeriodCount switch
            {
                0 => "No active walk-in periods",
                1 => "1 active walk-in period",
                _ => $"{activePeriodCount} active walk-in periods"
            };

            // Badge driven by service type — maps to CSS class in the view
            (BadgeLabel, BadgeCssClass) = provider.ServiceType switch
            {
                "Emergency" => ("EMERGENCY", "badge-emergency"),
                "Walk-in" => ("WALK-IN", "badge-walkin"),
                _ => (provider.ServiceType?.ToUpper() ?? "SERVICE",
                                "badge-default")
            };
        }
    }

    // =========================================================================
    // CRS-SR-07  —  Detail (Provider Page)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: ViewModel for the walk-in provider detail page. Carries the full
    ///          ServiceProvider domain object, all active WalkInPeriod objects,
    ///          and a filtered list for today's periods.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPublicDetailViewModel
    {
        public DataDomain.ServiceProvider Provider { get; set; } = new();
        public List<WalkInPeriod> ActivePeriods { get; set; } = new();
        public List<WalkInPeriod> TodayPeriods { get; set; } = new();

        // ── Derived convenience properties for the view ───────────────────────

        public string TodaySummary => TodayPeriods.Count switch
        {
            0 => "No walk-in periods today",
            1 => "1 walk-in period today",
            _ => $"{TodayPeriods.Count} walk-in periods today"
        };

        public string TotalActiveSummary => ActivePeriods.Count switch
        {
            0 => "No active periods",
            1 => "1 active period",
            _ => $"{ActivePeriods.Count} active periods"
        };
    }
}
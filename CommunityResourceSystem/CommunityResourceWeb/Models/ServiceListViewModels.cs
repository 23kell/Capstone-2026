// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        Web-layer ViewModels for the Featured Services MVC pages.
//                 These carry display-only data for the Index (list) and
//                 Detail views without polluting the DataDomain ServiceListVM
//                 class with web concerns.
// Last Updated By: Edward McKeown
// Last Updated:    03/20/2026
// What Was Changed: Initial Creation.

using DataDomain;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SYS-02  —  Index (Featured Services List)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the featured services list page. Carries the result
    ///          cards, search text, and location filter state so the view can
    ///          re-populate controls after a GET.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceListIndexViewModel
    {
        public string? SearchText { get; set; }
        public string? LocationFilter { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalCount { get; set; }
        public List<ServiceListCardViewModel> ServiceCards { get; set; } = new();

        // ── Pagination helpers for the view ───────────────────────────────────
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
        public int FirstItemNumber => TotalCount == 0 ? 0 : (CurrentPage - 1) * 10 + 1;
        public int LastItemNumber => Math.Min(CurrentPage * 10, TotalCount);
    }

    // =========================================================================
    // Card ViewModel — used by the Index view for each service card
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Presentation-layer ViewModel for a single service card in the
    ///          featured services list. Derives display properties from a
    ///          ServiceListVM domain object.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ServiceListCardViewModel
    {
        public int ServiceListID { get; }
        public string ServiceName { get; }
        public string DescriptionExcerpt { get; }
        public string LocationSummary { get; }
        public string GeneralAvailability { get; }
        public string RequirementsSummary { get; }
        public bool HasLocation { get; }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Maps a ServiceListVM domain object to card display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ServiceListCardViewModel(ServiceListVM service)
        {
            ServiceListID = service.ServiceListID;
            ServiceName = service.ServiceName ?? "Unnamed Service";

            DescriptionExcerpt =
                string.IsNullOrWhiteSpace(service.ServiceDescription)
                    ? "No description available."
                    : service.ServiceDescription.Length > 140
                        ? service.ServiceDescription.Substring(0, 137) + "…"
                        : service.ServiceDescription;

            GeneralAvailability =
                string.IsNullOrWhiteSpace(service.GeneralAvailability)
                    ? "See service for hours"
                    : service.GeneralAvailability;

            RequirementsSummary =
                string.IsNullOrWhiteSpace(service.ListingRequirements)
                    ? ""
                    : service.ListingRequirements.Length > 70
                        ? service.ListingRequirements.Substring(0, 67) + "…"
                        : service.ListingRequirements;

            HasLocation =
                !string.IsNullOrWhiteSpace(service.City) ||
                !string.IsNullOrWhiteSpace(service.Address);

            if (HasLocation)
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(service.City))
                    parts.Add(service.City);
                if (!string.IsNullOrWhiteSpace(service.USState))
                    parts.Add(service.USState);
                LocationSummary = string.Join(", ", parts);
            }
            else
            {
                LocationSummary = "Virtual / Online";
            }
        }
    }

    // =========================================================================
    // CRS-SYS-02  —  Detail (Single Service Page)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the featured service detail page. Wraps the full
    ///          ServiceListVM domain object and exposes derived display helpers.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: added SearchText and LocationFilter for detail back button
    ///                     from Featured Service Detail.
    /// </summary>
    public class ServiceListDetailViewModel
    {
        public ServiceListVM Service { get; }

        // ── Derived convenience properties ────────────────────────────────────
        public bool HasLocation { get; }
        public string LocationFull { get; }
        public string Phone { get; }
        public string Email { get; }
        public string Website { get; }
        public string? SearchText { get; set; }
        public string? LocationFilter { get; set; }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Maps a ServiceListVM to detail display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ServiceListDetailViewModel(ServiceListVM service)
        {
            Service = service;
            Phone = string.IsNullOrWhiteSpace(service.Phone)
                ? "—" : service.Phone;
            Email = string.IsNullOrWhiteSpace(service.Email)
                ? "—" : service.Email;
            Website = string.IsNullOrWhiteSpace(service.WebsiteLink)
                ? "—" : service.WebsiteLink;

            HasLocation =
                !string.IsNullOrWhiteSpace(service.Address) ||
                !string.IsNullOrWhiteSpace(service.City);

            if (HasLocation)
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(service.Address))
                    parts.Add(service.Address);
                if (!string.IsNullOrWhiteSpace(service.City))
                    parts.Add(service.City);
                if (!string.IsNullOrWhiteSpace(service.USState))
                    parts.Add(service.USState);
                if (!string.IsNullOrWhiteSpace(service.ZipCode))
                    parts.Add(service.ZipCode);
                LocationFull = string.Join(", ", parts);
            }
            else
            {
                LocationFull = "Virtual / Online";
            }
        }
    }
}
// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        View models for CRS-SYS-101 Global Site Search.
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Flattened display model for one search result row.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class SearchResultItem
    {
        public string Category { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Detail { get; set; }
        public string Url { get; set; }
        public string IconClass { get; set; }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Page-level view model for Search.cshtml.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class SearchResultsViewModel
    {
        public string Query { get; set; }
        public List<SearchResultItem> Results { get; set; } = new();
        public bool HasNoResults => !string.IsNullOrWhiteSpace(Query) && Results.Count == 0;
        public IEnumerable<IGrouping<string, SearchResultItem>> GroupedResults =>
            Results.GroupBy(r => r.Category);
    }
}
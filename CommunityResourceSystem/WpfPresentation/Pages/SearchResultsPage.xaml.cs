// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Code-behind for CRS-SYS-101 Global Site Search results page.
//                 Aggregates results from IServiceProviderManager and
//                 IServiceListManager in memory using the query string passed
//                 by MainWindow.btnSearch_Click.
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Displays aggregated global search results across service providers
    ///          and featured services. Walk-in provider display is derived from the
    ///          service provider list filtered by walk-in service type for MVP.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class SearchResultsPage : Page
    {
        private readonly string _query;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IServiceListManager _serviceListManager;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Constructor — receives the search query and manager dependencies.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public SearchResultsPage(string query,
            IServiceProviderManager serviceProviderManager,
            IServiceListManager serviceListManager)
        {
            _query = query ?? string.Empty;
            _serviceProviderManager = serviceProviderManager;
            _serviceListManager = serviceListManager;
            InitializeComponent();
            Loaded += SearchResultsPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Page loaded handler — performs the in-memory search and binds results.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SearchResultsPage_Loaded(object sender, RoutedEventArgs e)
        {
            txtPageTitle.Text = "Search Results";
            var results = new List<SearchResultDisplayItem>();

            if (string.IsNullOrWhiteSpace(_query))
            {
                txtQuerySummary.Text = "Enter a search term in the top bar.";
                pnlEmpty.Visibility = Visibility.Visible;
                txtEmptyMessage.Text = "Type something to search.";
                return;
            }

            txtQuerySummary.Text = $"Results for \"{_query}\"";
            var q = _query.Trim().ToLower();

            try
            {
                // ── Service Providers ────────────────────────────────────────
                var providers = _serviceProviderManager.GetAllServiceProviders()
                    .Where(p => p.Active &&
                           ((p.OrganizationName?.ToLower().Contains(q) ?? false) ||
                            (p.ServiceType?.ToLower().Contains(q) ?? false) ||
                            (p.City?.ToLower().Contains(q) ?? false)));

                foreach (var p in providers)
                {
                    results.Add(new SearchResultDisplayItem
                    {
                        Category = "Service Provider",
                        Title = p.OrganizationName,
                        Subtitle = p.ServiceType,
                        Detail = p.City,
                        ProviderID = p.ProviderID
                    });
                }

                // ── Featured Services ────────────────────────────────────────
                var services = _serviceListManager.GetActiveServiceLists()
                    .Where(s => (s.ServiceName?.ToLower().Contains(q) ?? false) ||
                                (s.ServiceDescription?.ToLower().Contains(q) ?? false));

                foreach (var s in services)
                {
                    results.Add(new SearchResultDisplayItem
                    {
                        Category = "Featured Service",
                        Title = s.ServiceName,
                        Subtitle = s.ServiceDescription,
                        Detail = s.GeneralAvailability
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Search Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (results.Count == 0)
            {
                pnlEmpty.Visibility = Visibility.Visible;
                txtEmptyMessage.Text = $"No results found for \"{_query}\".";
            }
            else
            {
                lstResults.ItemsSource = results;
            }

            txtPageTitle.Text = $"Search Results ({results.Count})";
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Display-only data transfer object bound to each result card in
    ///          SearchResultsPage. Navigation is handled by the page code-behind
    ///          via ProviderID rather than through a command, keeping the MVP simple.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class SearchResultDisplayItem
    {
        public string Category { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Detail { get; set; }
        public string ProviderID { get; set; }  // null for Featured Services
    }
}
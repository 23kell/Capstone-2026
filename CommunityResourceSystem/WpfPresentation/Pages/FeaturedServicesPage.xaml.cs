using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for FeaturedServicesPage.xaml. Loads active service
    ///          listings, applies keyword search and location filtering, and
    ///          navigates to FeaturedServiceDetailPage on card click.
    ///          Implements CRS-SYS-02 (View Featured Services).
    ///          No authentication required — available to guests and logged-in users.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class FeaturedServicesPage : Page
    {
        private readonly IServiceListManager _serviceListManager;

        private List<FeaturedServiceCardViewModel> _allCards = new();
        private List<FeaturedServiceCardViewModel> _filteredCards = new();

        private const int PageSize = 10;
        private int _currentPage = 1;
        private const string PlaceholderText =
            "Search by name or description...";

        // =====================================================================
        // Constructors
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Default constructor — creates its own manager instance.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedServicesPage()
        {
            _serviceListManager = new ServiceListManager();
            InitializeComponent();
            Loaded += FeaturedServicesPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: DI constructor for testing.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedServicesPage(IServiceListManager serviceListManager)
        {
            _serviceListManager = serviceListManager;
            InitializeComponent();
            Loaded += FeaturedServicesPage_Loaded;
        }

        // =====================================================================
        // Page Load
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Loads all active featured services on page entry.
        ///          Maps to CRS-SYS-02 Normal Flow step 2.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void FeaturedServicesPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                var services = _serviceListManager.GetActiveServiceLists(active: true);
                _allCards = services
                    .Select(s => new FeaturedServiceCardViewModel(s))
                    .ToList();

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading featured services:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =====================================================================
        // Filter Logic
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Applies keyword search and location filter to _allCards,
        ///          then re-renders the current page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allCards.AsEnumerable();

            // Keyword search
            string keyword = txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(keyword) &&
                !keyword.Equals(PlaceholderText, StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c =>
                    c.ServiceName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    c.DescriptionExcerpt.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (c.LocationSummary != null &&
                     c.LocationSummary.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            // Location filter
            var locItem = cmbLocation.SelectedItem as ComboBoxItem;
            string loc = locItem?.Content?.ToString() ?? "";
            if (loc.Equals("Local Only", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c => c.HasLocation);
            }
            else if (loc.Equals("Virtual / Online", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c => !c.HasLocation);
            }

            _filteredCards = filtered.ToList();
            _currentPage = 1;
            RenderPage();
        }

        // =====================================================================
        // Rendering
        // =====================================================================

        private void RenderPage()
        {
            int total = _filteredCards.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);

            var pageItems = _filteredCards
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            icServices.ItemsSource = pageItems;

            bool hasResults = pageItems.Count > 0;
            scrollResults.Visibility = hasResults
                ? Visibility.Visible : Visibility.Collapsed;
            bdrNoResults.Visibility = hasResults
                ? Visibility.Collapsed : Visibility.Visible;

            txtResultCount.Text = total == 0
                ? "No featured services found"
                : $"Showing {pageItems.Count} of {total} " +
                  $"featured service{(total == 1 ? "" : "s")}";

            txtPageInfo.Text = $"Page {_currentPage} of {totalPages}";
            btnPrevious.IsEnabled = _currentPage > 1;
            btnNext.IsEnabled = _currentPage < totalPages;
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Clears placeholder text when search box is focused.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text.Equals(PlaceholderText))
            {
                txtSearch.Text = string.Empty;
                txtSearch.Foreground =
                    System.Windows.Media.Brushes.Black;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Restores placeholder when search box loses focus and is empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = PlaceholderText;
                txtSearch.Foreground =
                    System.Windows.Media.Brushes.Gray;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers search on Enter key.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers search on button click.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Re-applies filters when location dropdown changes.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Clears search and reloads full list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = PlaceholderText;
            txtSearch.Foreground = System.Windows.Media.Brushes.Gray;
            cmbLocation.SelectedIndex = 0;
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates to FeaturedServiceDetailPage when a card is clicked.
        ///          Maps to CRS-SYS-02 Alternative Flow 3b (user clicks a service).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ServiceCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is FeaturedServiceCardViewModel card)
            {
                NavigationService?.Navigate(
                    new FeaturedServiceDetailPage(
                        card.ServiceListID,
                        _serviceListManager));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Moves to previous results page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                RenderPage();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Moves to next results page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling(
                _filteredCards.Count / (double)PageSize);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                RenderPage();
            }
        }
    }

    // =========================================================================
    // ViewModel
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Presentation-layer ViewModel for a featured service card in
    ///          FeaturedServicesPage. Maps a ServiceListVM domain object to
    ///          compact bindable display properties.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class FeaturedServiceCardViewModel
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
        /// Summary: Maps a ServiceListVM to card display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedServiceCardViewModel(ServiceListVM service)
        {
            ServiceListID = service.ServiceListID;
            ServiceName = service.ServiceName ?? "Unnamed Service";

            DescriptionExcerpt =
                string.IsNullOrWhiteSpace(service.ServiceDescription)
                    ? "No description available."
                    : service.ServiceDescription.Length > 130
                        ? service.ServiceDescription.Substring(0, 127) + "..."
                        : service.ServiceDescription;

            GeneralAvailability =
                string.IsNullOrWhiteSpace(service.GeneralAvailability)
                    ? "See service for hours"
                    : service.GeneralAvailability;

            RequirementsSummary =
                string.IsNullOrWhiteSpace(service.ListingRequirements)
                    ? ""
                    : service.ListingRequirements.Length > 60
                        ? service.ListingRequirements.Substring(0, 57) + "..."
                        : service.ListingRequirements;

            // Build location summary from ServiceListVM location fields
            HasLocation = !string.IsNullOrWhiteSpace(service.City) ||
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
}
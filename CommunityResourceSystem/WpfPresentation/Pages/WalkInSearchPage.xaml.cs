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
    /// Created: 03/19/2026
    /// Summary: Code-behind for WalkInSearchPage.xaml. Handles search, filter,
    ///          pagination, and card navigation for CRS-SR-05 (Search for Walk-In
    ///          Services) and CRS-SR-06 (Filter Walk-In Services). Navigates to
    ///          WalkInProviderDetailPage on card click (CRS-SR-07).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class WalkInSearchPage : Page
    {
        private readonly IServiceProviderManager _providerManager;
        private readonly IWalkInPeriodManager _walkInManager;

        private List<WalkInProviderCardViewModel> _allCards = new();
        private List<WalkInProviderCardViewModel> _filteredCards = new();

        // Pagination
        private const int PageSize = 10;
        private int _currentPage = 1;

        // Search placeholder text
        private const string PlaceholderText =
            "Search by name, service type, city...";

        // =====================================================================
        // Constructors
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Default constructor — creates its own manager instances.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInSearchPage()
        {
            _providerManager = new ServiceProviderManager();
            _walkInManager = new WalkInPeriodManager();
            InitializeComponent();
            Loaded += WalkInSearchPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: DI constructor for testing or when managers are injected.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInSearchPage(
            IServiceProviderManager providerManager,
            IWalkInPeriodManager walkInManager)
        {
            _providerManager = providerManager;
            _walkInManager = walkInManager;
            InitializeComponent();
            Loaded += WalkInSearchPage_Loaded;
        }

        // =====================================================================
        // Page Load
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Loads all providers on page entry, populates city dropdown,
        ///          and renders the initial unfiltered card list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void WalkInSearchPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAllProviders();
        }

        private void LoadAllProviders()
        {
            try
            {
                var providers = _providerManager.GetAllServiceProviders()
                    .Where(p => p.Active &&
                        (p.ServiceType.Equals("Walk-in", StringComparison.OrdinalIgnoreCase) ||
                         p.ServiceType.Equals("Emergency", StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                _allCards = BuildCards(providers);

                // Populate city dropdown from full data set
                var cities = providers
                    .Select(p => p.City)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                cmbCity.Items.Clear();
                cmbCity.Items.Add(new ComboBoxItem
                { Content = "All Cities", IsSelected = true });
                foreach (var city in cities)
                    cmbCity.Items.Add(new ComboBoxItem { Content = city });
                cmbCity.SelectedIndex = 0;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading walk-in providers:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =====================================================================
        // Card Builder
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Converts a list of ServiceProvider domain objects to card
        ///          ViewModels, fetching the walk-in period count for each provider.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private List<WalkInProviderCardViewModel> BuildCards(
    List<ServiceProvider> providers)
        {
            var cards = new List<WalkInProviderCardViewModel>();
            foreach (var p in providers)
            {
                int activePeriods = 0;
                try
                {
                    activePeriods = _walkInManager
                        .GetAllWalkInPeriodsByProvider(p.ProviderID)
                        .Count(wp => wp.Active);
                }
                catch (Exception ex)
                {
                    // Walk-in period data unavailable for this provider — default to 0
                    // so the card still renders rather than crashing the entire list.
                    System.Diagnostics.Debug.WriteLine(
                        $"[WalkInSearchPage] Could not load walk-in periods for provider " +
                        $"{p.ProviderID}: {ex.Message}");
                }
                cards.Add(new WalkInProviderCardViewModel(p, activePeriods));
            }
            return cards;
        }

        // =====================================================================
        // Search & Filter Logic
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Applies current search text and all active filter dropdowns to
        ///          _allCards, updates _filteredCards, resets to page 1, and renders.
        ///          Called by search button, filter dropdowns, and clear-filters button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allCards.AsEnumerable();

            // -- keyword search (CRS-SR-05) --
            string keyword = txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(keyword) &&
                !keyword.Equals(PlaceholderText, StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c =>
                    c.OrganizationName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    c.ServiceType.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    c.CityState.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (c.DescriptionExcerpt != null &&
                     c.DescriptionExcerpt.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            // -- service type filter (CRS-SR-06) --
            var serviceTypeItem = cmbServiceType.SelectedItem as ComboBoxItem;
            string serviceType = serviceTypeItem?.Content?.ToString() ?? "";
            if (!string.IsNullOrWhiteSpace(serviceType) &&
                !serviceType.Equals("All Service Types", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c =>
                    c.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase));
            }

            // -- city filter (CRS-SR-06) --
            var cityItem = cmbCity.SelectedItem as ComboBoxItem;
            string city = cityItem?.Content?.ToString() ?? "";
            if (!string.IsNullOrWhiteSpace(city) &&
                !city.Equals("All Cities", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c =>
                    c.City.Equals(city, StringComparison.OrdinalIgnoreCase));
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

            icProviders.ItemsSource = pageItems;

            bool hasResults = pageItems.Count > 0;
            scrollResults.Visibility = hasResults ? Visibility.Visible : Visibility.Collapsed;
            bdrNoResults.Visibility = hasResults ? Visibility.Collapsed : Visibility.Visible;

            // Results summary
            txtResultCount.Text = total == 0
                ? "No walk-in providers found"
                : $"Showing {pageItems.Count} of {total} walk-in provider{(total == 1 ? "" : "s")}";

            // Pagination
            txtPageInfo.Text = $"Page {_currentPage} of {totalPages}";
            btnPrevious.IsEnabled = _currentPage > 1;
            btnNext.IsEnabled = _currentPage < totalPages;
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Clears search placeholder when the text box gains focus.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text.Equals(PlaceholderText))
            {
                txtSearch.Text = string.Empty;
                txtSearch.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Restores search placeholder when the text box loses focus and is empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = PlaceholderText;
                txtSearch.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Triggers search on Enter key press in search box.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Triggers search when the Search button is clicked.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Re-applies filters when any filter dropdown changes (CRS-SR-06).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Clears search text and all filter dropdowns, then reloads the full list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = PlaceholderText;
            txtSearch.Foreground = System.Windows.Media.Brushes.Gray;
            cmbServiceType.SelectedIndex = 0;
            cmbCity.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Navigates to WalkInProviderDetailPage when a provider card is clicked.
        ///          Implements CRS-SR-07 Normal Flow step 1 (user selects provider).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ProviderCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is WalkInProviderCardViewModel card)
            {
                NavigationService?.Navigate(
                    new WalkInProviderDetailPage(
                        card.ProviderID,
                        _providerManager,
                        _walkInManager));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Moves to the previous results page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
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
        /// Created: 03/19/2026
        /// Summary: Moves to the next results page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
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
    // ViewModel — used by the card DataTemplate in the XAML
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Presentation-layer ViewModel for a walk-in provider card in
    ///          WalkInSearchPage. Maps a ServiceProvider domain object plus the
    ///          count of active walk-in periods to bindable display properties.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInProviderCardViewModel
    {
        // Raw provider data (kept for navigation)
        public string ProviderID { get; }
        public string ServiceType { get; }
        public string City { get; }

        // Bindable display properties
        public string OrganizationName { get; }
        public string CityState { get; }
        public string Address { get; }
        public string PhoneNumber { get; }
        public string DescriptionExcerpt { get; }
        public string WalkInPeriodSummary { get; }
        public string UrgencyLabel { get; }
        public string UrgencyBadgeColor { get; }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Maps a ServiceProvider and active period count to display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInProviderCardViewModel(ServiceProvider provider, int activePeriodCount)
        {
            ProviderID = provider.ProviderID;
            OrganizationName = provider.OrganizationName;
            ServiceType = provider.ServiceType;
            City = provider.City;
            CityState = $"{provider.City}, {provider.State}";
            Address = provider.Address ?? "";
            PhoneNumber = provider.PhoneNumber ?? "";

            DescriptionExcerpt = string.IsNullOrWhiteSpace(provider.Description)
                ? "No description available."
                : provider.Description.Length > 120
                    ? provider.Description.Substring(0, 117) + "..."
                    : provider.Description;

            WalkInPeriodSummary = activePeriodCount switch
            {
                0 => "No active walk-in periods",
                1 => "1 active walk-in period",
                _ => $"{activePeriodCount} active walk-in periods"
            };

            // Badge label and color driven by service type
            (UrgencyLabel, UrgencyBadgeColor) = provider.ServiceType switch
            {
                "Emergency" => ("EMERGENCY", "#C0392B"),
                "Walk-in" => ("WALK-IN", "#2C3E50"),
                _ => (provider.ServiceType?.ToUpper() ?? "SERVICE", "#4A90A4")
            };
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Helpers;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/31/2026
    /// Summary: Page that displays all service providers with integrated search and filtering
    ///          capabilities. Features text search, service type filter, city filter, active/
    ///          inactive status filter, results count display, and no results message. Uses
    ///          a two-column grid layout for efficient provider card display with navigation
    ///          to detail pages.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/17/2026
    /// What was Changed: Added ServiceAreas to display item, data mapping, and search filter
    ///                    to support searching providers by their service specialties.
    /// </summary>
    public partial class ViewAllServiceProvidersPage : Page
    {
        private IServiceProviderManager _serviceProviderManager;
        private List<ServiceProviderDisplayItem> _allProviders;
        private List<ServiceProviderDisplayItem> _filteredProviders;
        private readonly UserVM? _currentUser;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Constructor that initializes the page components, creates the
        ///          ServiceProviderManager instance, and loads all service providers
        ///          from the logic layer for display and filtering.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/24/2026
        /// Changes: Added optional currentUser parameter so the logged-in user is
        ///          carried through to ServiceProviderDetailPage for appointment scheduling.
        /// </summary>
        public ViewAllServiceProvidersPage(UserVM? currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _serviceProviderManager = new ServiceProviderManager();
            LoadServiceProviders();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Loads all service providers from the logic layer and converts them to
        ///          display items with UI-specific properties using ServiceProviderUIHelper.
        ///          Handles validation, database, and unexpected errors with appropriate
        ///          user messages. Populates city filter and displays initial results.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/17/2026
        /// Changes: Added ServiceAreas mapping from provider to display item.
        /// </summary>
        private void LoadServiceProviders()
        {
            try
            {
                var providers = _serviceProviderManager.GetAllServiceProviders();
                _allProviders = providers.Select(sp => new ServiceProviderDisplayItem
                {
                    ProviderID = sp.ProviderID,
                    OrganizationName = sp.OrganizationName,
                    ContactName = sp.ContactName,
                    ServiceType = sp.ServiceType,
                    City = sp.City,
                    State = sp.State,
                    Email = sp.Email,
                    PhoneNumber = sp.PhoneNumber,
                    Address = sp.Address,
                    ZipCode = sp.ZipCode,
                    Active = sp.Active,
                    Description = sp.Description,
                    ServiceAreas = sp.ServiceAreas,
                    ServiceTypeBadgeColor = ServiceProviderUIHelper.GetServiceTypeBadgeColor(sp.ServiceType),
                    StatusText = ServiceProviderUIHelper.GetStatusText(sp.Active),
                    StatusColor = ServiceProviderUIHelper.GetStatusBadgeColor(sp.Active),
                    Subtitle = $"{sp.City}, {sp.State} • {sp.ServiceType} Services",
                    ContactInfo = $"Contact: {sp.ContactName}\n" +
                                  $"📧 {sp.Email}\n" +
                                  $"📞 {sp.PhoneNumber}\n" +
                                  $"📍 {sp.Address}, {sp.City}, {sp.State} {sp.ZipCode}"

                }).ToList();

                _filteredProviders = _allProviders.ToList();

                PopulateCityFilter();
                DisplayProviders();
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Dynamically populates the City filter dropdown with unique cities from
        ///          the loaded provider data, sorted alphabetically. Keeps "All Cities" as
        ///          the first option and adds each unique city as a selectable filter option.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateCityFilter()
        {
            // Get unique cities from all providers, sorted alphabetically
            var cities = _allProviders
                .Select(p => p.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            // Keep "All Cities" as first item
            cmbCityFilter.Items.Clear();
            cmbCityFilter.Items.Add(new ComboBoxItem { Content = "All Cities", IsSelected = true });

            // Add each unique city
            foreach (var city in cities)
            {
                cmbCityFilter.Items.Add(new ComboBoxItem { Content = city });
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Displays the filtered provider list by binding to the ItemsControl and
        ///          updates the UI state including results count display and visibility of
        ///          the no results message based on the current filtered provider count.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void DisplayProviders()
        {
            icServiceProviders.ItemsSource = _filteredProviders;

            // Update results count
            if (_filteredProviders.Count == _allProviders.Count)
            {
                txtResultsCount.Text = $"Showing all {_allProviders.Count} providers";
            }
            else
            {
                txtResultsCount.Text = $"Showing {_filteredProviders.Count} of {_allProviders.Count} providers";
            }

            // Show/hide no results message
            if (_filteredProviders.Count == 0)
            {
                scrollProviders.Visibility = Visibility.Collapsed;
                bdrNoResults.Visibility = Visibility.Visible;
            }
            else
            {
                scrollProviders.Visibility = Visibility.Visible;
                bdrNoResults.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Applies all active filters including text search, service type filter,
        ///          city filter, and status filter to the provider list. Filters are applied
        ///          sequentially starting from all providers and calls DisplayProviders to
        ///          refresh the UI with the filtered results.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/17/2026
        /// Changes: Added ServiceAreas to text search filter so users can search
        ///          by provider service specialties (e.g., "dental", "mental health").
        /// </summary>
        private void ApplyFilters()
        {
            _filteredProviders = _allProviders.ToList();

            // Apply text search filter
            string searchText = txtSearchProviders.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText) &&
                searchText != "search by name, type, city, or specialty...")
            {
                _filteredProviders = _filteredProviders.Where(p =>
                    p.OrganizationName.ToLower().Contains(searchText) ||
                    p.ContactName.ToLower().Contains(searchText) ||
                    p.City.ToLower().Contains(searchText) ||
                    p.State.ToLower().Contains(searchText) ||
                    p.Email.ToLower().Contains(searchText) ||
                    p.ServiceType.ToLower().Contains(searchText) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                    (p.ServiceAreas != null && p.ServiceAreas.ToLower().Contains(searchText))
                ).ToList();
            }

            // Apply Service Type filter
            if (cmbServiceTypeFilter.SelectedIndex > 0)
            {
                string serviceType = ((ComboBoxItem)cmbServiceTypeFilter.SelectedItem).Content.ToString();
                _filteredProviders = _filteredProviders.Where(p => p.ServiceType == serviceType).ToList();
            }

            // Apply City filter
            if (cmbCityFilter.SelectedIndex > 0)
            {
                string city = ((ComboBoxItem)cmbCityFilter.SelectedItem).Content.ToString();
                _filteredProviders = _filteredProviders.Where(p => p.City == city).ToList();
            }

            // Apply Status filter
            if (cmbStatusFilter.SelectedIndex > 0)
            {
                string status = ((ComboBoxItem)cmbStatusFilter.SelectedItem).Content.ToString();
                bool activeFilter = status == "Active Only";
                _filteredProviders = _filteredProviders.Where(p => p.Active == activeFilter).ToList();
            }

            DisplayProviders();
        }

        // ==================== EVENT HANDLERS ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the search button click event by applying all current
        ///          filters to refresh the displayed provider list based on the
        ///          search criteria and filter selections.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles selection changes in filter dropdown controls and automatically
        ///          applies filters when dropdowns change. Includes null check to prevent
        ///          errors during initialization before provider data is loaded.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Automatically apply filters when dropdowns change
            if (_allProviders != null) // Prevent errors during initialization
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the clear filters button click event by resetting the search
        ///          text to placeholder, resetting all filter dropdowns to "All" options,
        ///          and reapplying filters to show all providers.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            // Reset search text
            txtSearchProviders.Text = "Search by name, type, city, or specialty...";
            txtSearchProviders.Foreground = new SolidColorBrush(Colors.Gray);

            // Reset all filter dropdowns to first item (All)
            cmbServiceTypeFilter.SelectedIndex = 0;
            cmbCityFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;

            // Reapply filters (will show all)
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles provider card click events by extracting the selected
        ///          ServiceProviderDisplayItem from the clicked border's DataContext
        ///          and navigating to the ServiceProviderDetailPage with the provider ID.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ProviderCard_Click(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;
            if (border != null && border.DataContext is ServiceProviderDisplayItem selectedItem)
            {
                NavigationService.Navigate(new ServiceProviderDetailPage(selectedItem.ProviderID, _currentUser));
            }
        }

        // ==================== SEARCH BOX PLACEHOLDER HANDLING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the search textbox gaining focus by clearing the placeholder
        ///          text and changing the foreground color to black when the user clicks
        ///          in the search box to begin typing.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtSearchProviders_GotFocus(object sender, RoutedEventArgs e)
        {
            // Clear placeholder text when user clicks in search box
            if (txtSearchProviders.Text == "Search by name, type, city, or specialty...")
            {
                txtSearchProviders.Text = "";
                txtSearchProviders.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the search textbox losing focus by restoring the placeholder
        ///          text and gray foreground color if the search box is empty when the
        ///          user clicks away from it.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtSearchProviders_LostFocus(object sender, RoutedEventArgs e)
        {
            // Restore placeholder text if search box is empty
            if (string.IsNullOrWhiteSpace(txtSearchProviders.Text))
            {
                txtSearchProviders.Text = "Search by name, type, city, or specialty...";
                txtSearchProviders.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles key down events in the search textbox and applies filters
        ///          when the user presses Enter, allowing for keyboard-driven search
        ///          without requiring a mouse click on the search button.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtSearchProviders_KeyDown(object sender, KeyEventArgs e)
        {
            // Allow user to press Enter to search
            if (e.Key == Key.Enter)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Display item class for UI binding that lives in the Presentation Layer
        ///          only and contains both data properties from ServiceProvider and UI-specific
        ///          properties like badge colors and formatted display text for efficient
        ///          data binding to the provider card template.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/17/2026
        /// What was Changed: Added ServiceAreas property to support search by specialty.
        /// </summary>
        private class ServiceProviderDisplayItem
        {
            public string ProviderID { get; set; }
            public string OrganizationName { get; set; }
            public string ContactName { get; set; }
            public string ServiceType { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public string ZipCode { get; set; }
            public bool Active { get; set; }
            public string Description { get; set; }
            public string ServiceAreas { get; set; }
            public SolidColorBrush ServiceTypeBadgeColor { get; set; }
            public string StatusText { get; set; }
            public SolidColorBrush StatusColor { get; set; }
            public string Subtitle { get; set; }
            public string ContactInfo { get; set; }
        }
    }
}
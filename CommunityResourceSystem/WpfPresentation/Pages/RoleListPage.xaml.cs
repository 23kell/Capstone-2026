using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for RoleListPage. Loads all system roles and
    ///          applies keyword search (CRS-SYS-81), IsAdmin filter
    ///          (CRS-SYS-64), and active filter (CRS-SYS-80).
    ///          Admin-gated — caller must verify role before navigating here.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class RoleListPage : Page
    {
        private readonly IRoleManager _roleManager;
        private List<RoleCardViewModel> _allCards = new();
        private const string PlaceholderText = "Search by role name...";

        public RoleListPage()
        {
            _roleManager = new RoleManager();
            InitializeComponent();
            Loaded += RoleListPage_Loaded;
        }

        public RoleListPage(IRoleManager roleManager)
        {
            _roleManager = roleManager;
            InitializeComponent();
            Loaded += RoleListPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers role list load on page entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void RoleListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadRoles();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all system roles from the manager, wraps each in a
        ///          RoleCardViewModel, and runs the initial filter pass.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadRoles()
        {
            try
            {
                var roles = _roleManager.GetAllSystemRoles();
                _allCards = roles
                    .Select(r => new RoleCardViewModel(r))
                    .ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading system roles:\n\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Applies keyword search (CRS-SYS-81), admin filter (CRS-SYS-64),
        ///          and active filter (CRS-SYS-80) to the full card list and binds
        ///          results to the ItemsControl. Toggles no-results state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allCards.AsEnumerable();

            // CRS-SYS-81 — keyword search
            string keyword = txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(keyword) &&
                !keyword.Equals(PlaceholderText, StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(r =>
                    r.RoleID.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    r.RoleDescription.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            // CRS-SYS-64 — admin filter
            var adminItem = cmbAdminFilter.SelectedItem as ComboBoxItem;
            string adminFilter = adminItem?.Content?.ToString() ?? "";
            if (adminFilter == "Admin Roles Only")
                filtered = filtered.Where(r => r.IsAdmin);
            else if (adminFilter == "Standard Roles Only")
                filtered = filtered.Where(r => !r.IsAdmin);

            // CRS-SYS-80 — active filter
            var activeItem = cmbActiveFilter.SelectedItem as ComboBoxItem;
            string activeFilter = activeItem?.Content?.ToString() ?? "";
            if (activeFilter == "Active Only")
                filtered = filtered.Where(r => r.RoleActive);
            else if (activeFilter == "Inactive Only")
                filtered = filtered.Where(r => !r.RoleActive);

            var results = filtered.ToList();
            icRoles.ItemsSource = results;

            bool hasResults = results.Count > 0;
            scrollResults.Visibility =
                hasResults ? Visibility.Visible : Visibility.Collapsed;
            bdrNoResults.Visibility =
                hasResults ? Visibility.Collapsed : Visibility.Visible;

            txtResultCount.Text = results.Count switch
            {
                0 => "No roles found",
                1 => "Showing 1 role",
                _ => $"Showing {results.Count} role{(results.Count == 1 ? "" : "s")}"
            };
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Clears placeholder text when the search box receives focus.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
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
        /// Created: 03/20/2026
        /// Summary: Restores placeholder text when the search box loses focus and
        ///          the field is empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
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
        /// Created: 03/20/2026
        /// Summary: Triggers filter application when the user presses Enter in the
        ///          search box.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the Search button click by applying current filters.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
                    => ApplyFilters();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Re-applies filters whenever the admin or active ComboBox
        ///          selection changes. Guard prevents premature calls during load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Resets search text and both filter ComboBoxes to defaults,
        ///          then re-applies filters to restore the full list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = PlaceholderText;
            txtSearch.Foreground = System.Windows.Media.Brushes.Gray;
            cmbAdminFilter.SelectedIndex = 0;
            cmbActiveFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates back in the frame stack when a back entry is available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for a SystemRole in the RoleListPage.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class RoleCardViewModel
    {
        public string RoleID { get; }
        public string RoleDescription { get; }
        public bool IsAdmin { get; }
        public bool RoleActive { get; }
        public string AdminBadgeText { get; }
        public string AdminBadgeColor { get; }
        public string ActiveLabel { get; }
        public string ActiveBadgeColor { get; }

        public RoleCardViewModel(SystemRole r)
        {
            RoleID = r.RoleID;
            RoleDescription = r.RoleDescription;
            IsAdmin = r.IsAdmin;
            RoleActive = r.RoleActive;
            AdminBadgeText = r.IsAdmin ? "ADMIN" : "STANDARD";
            AdminBadgeColor = r.IsAdmin ? "#C0392B" : "#4A90A4";
            ActiveLabel = r.RoleActive ? "Active" : "Inactive";
            ActiveBadgeColor = r.RoleActive ? "#28A745" : "#6C757D";
        }
    }
}
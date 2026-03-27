using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Page for managing user bans and restrictions. Allows administrators to view, add, and lift user bans.
    ///          Includes filtering capabilities to view active, expired, or all bans.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/07/2026
    /// What Was Changed: Replaced direct LoginPage navigate with _parent.RequireLoginThenNavigate in Page_Loaded.
    /// </summary>
    public partial class pgManageBans : Page
    {
        private BanManager _banManager = new BanManager();
        private List<RestrictedUser> _allRestrictions;
        private MainWindow _parent;
        private UserVM _accessToken;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Constructor for pgManageBans.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public pgManageBans(MainWindow parent, UserVM accessToken)
        {
            _parent = parent;
            _accessToken = accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Overloaded constructor for pgManageBans.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public pgManageBans(MainWindow parent)
        {
            _parent = parent;
            _accessToken = parent._accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Default constructor for pgManageBans.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public pgManageBans()
        {
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Constructor for pgManageBans with access token.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public pgManageBans(UserVM? accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the page loaded event. Checks for banned users and verifies
        ///          that the user is authenticated and has the Admin role. If not authenticated,
        ///          stores this page as the pending destination and redirects to login.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with _parent.RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Try to get parent if not set
                if (_parent == null)
                {
                    _parent = Window.GetWindow(this) as MainWindow;
                }

                if (_parent == null)
                {
                    MessageBox.Show("Navigation error: Parent window not found.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Try to get access token from parent if not set
                if (_accessToken == null)
                {
                    _accessToken = _parent._accessToken;
                }

                // Check if user is banned
                if (_accessToken != null && !string.IsNullOrEmpty(_accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
                        if (_parent != null)
                        {
                            _parent.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        }
                        else
                        {
                            MessageBox.Show("You are currently banned from accessing this system.",
                                "Account Restricted", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        return;
                    }
                }

                // Check authentication — redirect to login and return here after
                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to access ban management.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    _parent.RequireLoginThenNavigate(() => new pgManageBans(_parent));
                    return;
                }

                // Check admin authorization
                if (!_accessToken.Roles.Contains("Admin"))
                {
                    MessageBox.Show(
                        "Access denied. Admin role required to manage bans.",
                        "Authorization Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    _parent.FeatureFrame.Navigate(new HomePage(_accessToken));
                    return;
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading page: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the VisibilityChanged event.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void OnVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Auto-refresh when page becomes visible (e.g., returning from add/edit ban page)
            if ((bool)e.NewValue && _parent != null && _accessToken != null)
            {
                try
                {
                    LoadData();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Auto-refresh error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Loads data from the logic layer.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadData()
        {
            try
            {
                _allRestrictions = _banManager.GetAllRestrictions();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading data", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Filters the data displayed in the grid.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ApplyFilter()
        {
            if (_allRestrictions == null) return;

            List<RestrictedUser> filteredList;

            // 0: Active Bans, 1: Unbanned (Lifted/Expired), 2: All Records
            switch (cboFilter.SelectedIndex)
            {
                case 0: // Active (includes Permanent)
                    filteredList = _allRestrictions
                        .Where(r => r.Status == "Active" || r.Status == "Permanent")
                        .ToList();
                    break;
                case 1: // Unbanned (Lifted or Expired)
                    filteredList = _allRestrictions
                        .Where(r => r.Status == "Lifted" || r.Status == "Expired")
                        .ToList();
                    break;
                default: // All
                    filteredList = _allRestrictions;
                    break;
            }

            dgUserList.ItemsSource = filteredList;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the filter selection change.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the Add Ban button.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnAddBan_Click(object sender, RoutedEventArgs e)
        {
            if (_parent != null)
            {
                _parent.FeatureFrame.Navigate(new frmAddEditBan(_parent, _accessToken));
            }
            else
            {
                MessageBox.Show("Navigation error: Parent window not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the Lift Ban button.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnLiftBan_Click(object sender, RoutedEventArgs e)
        {
            if (dgUserList.SelectedItem is RestrictedUser selectedRestriction)
            {
                var result = MessageBox.Show($"Are you sure you want to lift the ban for {selectedRestriction.UserID}?",
                    "Confirm Lift Ban", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_banManager.LiftRestriction(selectedRestriction.RestrictedUserID))
                        {
                            MessageBox.Show("Ban lifted successfully.", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                            // Auto-refresh: Switch filter to "Unbanned/Expired" so admin sees the user moved there
                            cboFilter.SelectedIndex = 1;

                            // Force complete data refresh to ensure latest state
                            LoadData();

                            // Clear selection to prevent confusion
                            dgUserList.SelectedItem = null;
                        }
                        else
                        {
                            MessageBox.Show("Could not lift ban. The restriction may have already been lifted.",
                                "Operation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);

                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error lifting ban: {ex.Message}", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user ban to lift.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for mouse double click on user list.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void dgUserList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgUserList.SelectedItem is RestrictedUser selectedRestriction)
            {
                if (_parent != null)
                {
                    _parent.FeatureFrame.Navigate(new frmAddEditBan(selectedRestriction, _parent, _accessToken));
                }
                else
                {
                    MessageBox.Show("Navigation error: Parent window not found.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
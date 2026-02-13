/*
<Summary>
Creator: 			Yahya Halim 
Created:			01/26/2026
Summary:			Manages user bans.
Last Updated By:	Yahya Halim
Last Updated:		02/12/2026
What Was Changed:	Fixed NullReferenceException in Page_Loaded by properly initializing parent reference.
<Summary>
*/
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
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/12/2026
    /// What Was Changed: Fixed NullReferenceException by properly initializing parent and access token.
    /// </summary>
    public partial class pgManageBans : Page
    {
        private BanManager _banManager = new BanManager();
        private List<RestrictedUser> _allRestrictions;
        private MainWindow _parent;
        private UserVM _accessToken;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Constructor that accepts a parent window for navigation purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added access token parameter to fix null reference issue.
        /// </summary>
        /// <param name="parent">The parent window that hosts this page</param>
        /// <param name="accessToken">The current user's access token</param>
        public pgManageBans(MainWindow parent, UserVM accessToken)
        {
            _parent = parent;
            _accessToken = accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Constructor that accepts a parent window for navigation purposes (backward compatibility).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added overload to maintain backward compatibility.
        /// </summary>
        /// <param name="parent">The parent window that hosts this page</param>
        public pgManageBans(MainWindow parent)
        {
            _parent = parent;
            _accessToken = parent._accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Default constructor for designer support.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Fixed null reference issue by adding designer-only constructor.
        /// </summary>
        public pgManageBans()
        {
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Legacy constructor for compatibility.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated to properly set access token.
        /// </summary>
        public pgManageBans(UserVM? accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            this.IsVisibleChanged += OnVisibleChanged;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Event handler for when the page is loaded. Sets up the UI and loads ban data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/13/2026
        /// What Was Changed: Added auto-refresh when page becomes visible.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Try to get parent if not set
                if (_parent == null)
                {
                    _parent = Window.GetWindow(this) as MainWindow;
                }

                // Try to get access token from parent if not set
                if (_accessToken == null && _parent != null)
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
                            // Fallback if no parent is available
                            MessageBox.Show("You are currently banned from accessing this system.",
                                "Account Restricted", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        return;
                    }
                }

                // Check admin authorization
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to access this page.", "Authentication Required",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    if (_parent != null)
                    {
                        _parent.FeatureFrame.Navigate(new HomePage());
                    }
                    return;
                }

                if (!_accessToken.Roles.Contains("Admin"))
                {
                    MessageBox.Show("Access Denied. Admin role required.", "Authorization Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);

                    if (_parent != null)
                    {
                        _parent.FeatureFrame.Navigate(new HomePage());
                    }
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
        /// Created: 02/13/2026
        /// Summary: Event handler for when the page becomes visible. Auto-refreshes data to show latest changes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/13/2026
        /// What Was Changed: Fixed to use correct WPF event handling.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Dependency property changed event arguments</param>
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
                    // Silently handle refresh errors to avoid disrupting user experience
                    System.Diagnostics.Debug.WriteLine($"Auto-refresh error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Loads all ban data from the backend and applies the current filter.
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
        /// Created: 02/08/2026
        /// Summary: Applies the current filter to the ban data based on the selected index in the combo box.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ApplyFilter()
        {
            if (_allRestrictions == null) return;

            List<RestrictedUser> filteredList;

            // 0: Active, 1: Unbanned/Expired, 2: All
            switch (cboFilter.SelectedIndex)
            {
                case 0: // Active Bans — must be Active AND not expired
                    filteredList = _allRestrictions
                        .Where(r => r.Active
                                    && (r.ExpirationDate == null || r.ExpirationDate > DateTime.Now))
                        .ToList();
                    break;
                case 1: // Unbanned / Expired — lifted (Active == false) OR past expiration
                    filteredList = _allRestrictions
                        .Where(r => !r.Active
                                    || (r.ExpirationDate != null && r.ExpirationDate <= DateTime.Now))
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
        /// Created: 02/08/2026
        /// Summary: Event handler for when the filter selection changes. Applies the new filter.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Selection changed event arguments</param>
        private void cboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Event handler for the Add Ban button click. Navigates to the add/edit ban page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added null check for parent.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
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
        /// Created: 02/08/2026
        /// Summary: Event handler for the Lift Ban button click. Confirms and lifts the selected ban.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/13/2026
        /// What Was Changed: Enhanced auto-refresh functionality and improved user feedback.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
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
                            
                            // Still refresh to show current state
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
        /// Created: 02/08/2026
        /// Summary: Event handler for double-clicking on a user in the grid. Opens the edit ban page for the selected user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added null check for parent.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Mouse button event arguments</param>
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
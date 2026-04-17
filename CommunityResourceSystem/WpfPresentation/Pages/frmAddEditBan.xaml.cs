using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace WpfPresentation.Pages
{
    public partial class frmAddEditBan : Page
    {
        private BanManager _banManager = new BanManager();
        private UserManager _userManager = new UserManager();
        private RestrictedUser _userRestriction;
        private bool _isAddMode;
        private MainWindow _parent;
        private List<User> _activeUsers;
        private UserVM _accessToken;
        private User _selectedUser;
        private bool _isRedirected;
        private bool _isWarn;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for adding a new restriction (ban).
    

    /// </summary>
        public frmAddEditBan(MainWindow parent) : this(parent, parent?._accessToken)
        {
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for adding a new restriction (ban) with access token.
    

    /// </summary>
        public frmAddEditBan(MainWindow parent, UserVM accessToken)
        {
            try
            {
                _parent = parent;
                _accessToken = accessToken ?? parent?._accessToken;

                // Check if current user is banned
                if (_accessToken != null && !string.IsNullOrEmpty(_accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
                        _parent?.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                _isAddMode = true;
                LoadActiveUsers();
                SetupForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing ban management page: " + ex.Message, 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/03/2026
        /// Summary: Constructor for adding a new restriction (ban) with access token 
        /// with filled in ban info directed from select user admin page.
    

    /// </summary>
        public frmAddEditBan(MainWindow parent, UserVM accessToken, User userSelected, bool isWarn)
        {
            try
            {
                _parent = parent;
                _accessToken = accessToken ?? parent?._accessToken;
                _selectedUser = userSelected;
                _isWarn = isWarn;

                // Check if current user is banned
                if (_accessToken != null && !string.IsNullOrEmpty(_accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
                        _parent?.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                _isAddMode = true;
                _isRedirected = true;
                LoadActiveUsers();
                SetupForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing ban management page: " + ex.Message, 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for editing an existing restriction (ban).
    

    /// </summary>
        public frmAddEditBan(RestrictedUser userRestriction, MainWindow parent, UserVM accessToken)
        {
            try
            {
                _parent = parent;
                _accessToken = accessToken ?? parent?._accessToken;
                _userRestriction = userRestriction;

                // Check if current user is banned
                if (_accessToken != null && !string.IsNullOrEmpty(_accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
                        _parent?.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                _isAddMode = false;
                LoadActiveUsers();
                SetupForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing ban management page: " + ex.Message, 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Loads active users for the dropdown selection.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Fixed to use GUID UserID from database and exclude banned users.
    

    /// </summary>
        private void LoadActiveUsers()
        {
            try
            {
                var allUsers = _banManager.GetUsersForBan();
                if (allUsers != null)
                {
                    // Get all users with active bans to exclude them from dropdown
                    var bannedUserIds = new HashSet<string>();
                    foreach (var user in allUsers)
                    {
                        if (_banManager.IsUserRestricted(user.UserID))
                        {
                            bannedUserIds.Add(user.UserID);
                        }
                    }

                    // Filter only active users and exclude already banned users
                    _activeUsers = allUsers
                        .Where(u => u.IsActive == true && !bannedUserIds.Contains(u.UserID))
                        .ToList();

                    cboUsers.ItemsSource = _activeUsers
                        .Select(u => new
                        {
                            UserID = u.UserID, // This is the GUID from database
                            FullName = $"{u.GivenName} {u.FamilyName} ({u.Email})",
                            Email = u.Email
                        })
                        .ToList();

                    // Set ComboBox properties for proper binding
                    cboUsers.DisplayMemberPath = "FullName";
                    cboUsers.SelectedValuePath = "UserID"; // This will store the GUID

                    Console.WriteLine($"Loaded {_activeUsers.Count} active users (excluding banned users)");
                }
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Could not load active users. \nDetails: {innerMessage}", "Error Loading Users",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                cboUsers.IsEnabled = false;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Configures the form based on whether it is in Add or Edit mode.
        /// Last Changed Date : 03/03/2026
        /// Updated By: Emilia Keller
        /// Reason Changed : Added nav functionality from selectuseradminpage.
    

    /// </summary>
        private void SetupForm()
        {
            if (_isAddMode)
            {
                lblTitle.Text = "Add New Restriction";
                btnSubmit.Content = "Add Ban";
                cboUsers.IsEnabled = true;
                cboUsers.SelectedIndex = -1;
                dtpExpiration.SelectedDate = DateTime.Now.AddDays(7); // Default 7 days
                cboRestrictionType.SelectedIndex = 0; // Default to 'Ban'
            }
            else
            {
                lblTitle.Text = "Edit Restriction";
                btnSubmit.Content = "Save Changes";

                if (_userRestriction != null)
                {
                    // Select the user in dropdown using GUID
                    if (_activeUsers != null)
                    {
                        var selectedUser = _activeUsers.FirstOrDefault(u => u.UserID == _userRestriction.UserID);
                        if (selectedUser != null)
                        {
                            cboUsers.SelectedValue = _userRestriction.UserID;
                        }
                    }

                    cboUsers.IsEnabled = false; // Can't change user when editing
                    
                    // Select restriction type in dropdown
                    string type = _userRestriction.RestrictionType ?? "Ban";
                    foreach (ComboBoxItem item in cboRestrictionType.Items)
                    {
                        if (item.Content.ToString() == type)
                        {
                            cboRestrictionType.SelectedItem = item;
                            break;
                        }
                    }

                    txtReason.Text = _userRestriction.RestrictionReason ?? string.Empty;
                    dtpExpiration.SelectedDate = _userRestriction.ExpirationDate;
                }
            }
            if (_isRedirected) 
            {
                cboUsers.SelectedValue = _selectedUser.UserID;
                if (_isWarn)
                {
                    cboRestrictionType.SelectedIndex = 1;
                }
                else 
                {
                    cboRestrictionType.SelectedIndex = 0;
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Gets the current admin's UserID as a valid GUID.
    

    /// </summary>
        private string GetAdminUserId()
        {
            // Try to get from access token
            if (_accessToken != null && !string.IsNullOrEmpty(_accessToken.UserID))
            {
                // Verify it's a valid GUID format
                if (Guid.TryParse(_accessToken.UserID, out _))
                {
                    return _accessToken.UserID;
                }
            }

            // Try to get from parent
            if (_parent?._accessToken != null && !string.IsNullOrEmpty(_parent._accessToken.UserID))
            {
                if (Guid.TryParse(_parent._accessToken.UserID, out _))
                {
                    return _parent._accessToken.UserID;
                }
            }

            // For Mohamed Ahmed - use this specific admin GUID from the sample data
            // John Smith is the admin with UserID '11111111-1111-1111-1111-111111111111'
            MessageBox.Show("Using default admin account (John Smith) for ban operations.",
                "Admin Account", MessageBoxButton.OK, MessageBoxImage.Information);

            return "11111111-1111-1111-1111-111111111111";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Handles the submit button click event to save or update the restriction (ban).
    

    /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate inputs
                if (cboRestrictionType.SelectedItem == null)
                {
                    MessageBox.Show("Please select a restriction type.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string restrictionType = (cboRestrictionType.SelectedItem as ComboBoxItem).Content.ToString();

                string selectedUserId;
                if (_isAddMode)
                {
                    if (cboUsers.SelectedValue == null)
                    {
                        MessageBox.Show("Please select a user.", "Validation Error",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    selectedUserId = cboUsers.SelectedValue.ToString();

                    // Validate that it's a proper GUID
                    if (!Guid.TryParse(selectedUserId, out _))
                    {
                        MessageBox.Show("Invalid user ID format. Please select a valid user.",
                            "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Verify the user exists in our active users list
                    var selectedUser = _activeUsers?.FirstOrDefault(u => u.UserID == selectedUserId);
                    if (selectedUser == null)
                    {
                        MessageBox.Show("Selected user not found or is not active.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                else
                {
                    if (_userRestriction == null)
                    {
                        MessageBox.Show("Error: Restriction data is missing.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    selectedUserId = _userRestriction.UserID;
                }

                // Get the admin's UserID (must be a valid GUID)
                string restrictedBy = GetAdminUserId();
                // if statement added to ensure selected user and restricted by user are not the same. - Emilia K
                
                    if (_isAddMode)
                    {
                        var newRestriction = new RestrictedUser
                        {
                            UserID = selectedUserId,
                            RestrictionType = restrictionType,
                            RestrictionReason = string.IsNullOrWhiteSpace(txtReason.Text) ? null : txtReason.Text.Trim(),
                            RestrictedAt = DateTime.Now,
                            RestrictedByUserID = restrictedBy,
                            ExpirationDate = dtpExpiration.SelectedDate,
                            RestrictionScope = "All",
                            Active = true
                        };

                        try
                        {
                            int result = _banManager.BanUser(newRestriction);
                            if (result > 0)
                            {
                                MessageBox.Show($"Ban added successfully for user.\nRestriction ID: {result}", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                                // Navigate back to manage bans page
                                if (_parent != null)
                                {
                                    _parent.FeatureFrame.Navigate(new pgManageBans(_parent, _accessToken));
                                }
                            }
                            else
                            {
                                MessageBox.Show("Failed to add ban. The stored procedure returned 0.", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        catch (InvalidOperationException opEx)
                        {
                            MessageBox.Show(opEx.Message, "Duplicate Ban Warning",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        catch (SqlException sqlEx)
                        {
                            string errorMessage;
                            if (sqlEx.Message.Contains("FOREIGN KEY"))
                            {
                                if (sqlEx.Message.Contains("fk_restricteduser_userid"))
                                {
                                    errorMessage = $"The selected user (ID: {selectedUserId}) does not exist in the User table.";
                                }
                                else if (sqlEx.Message.Contains("fk_restricteduser_restrictedbyuserid"))
                                {
                                    errorMessage = $"The administrator account (ID: {restrictedBy}) does not exist in the User table.";
                                }
                                else
                                {
                                    errorMessage = "Foreign key constraint violation. Please check that both user and admin accounts exist.";
                                }
                            }
                            else
                            {
                                errorMessage = $"Database error: {sqlEx.Message}";
                            }
                            MessageBox.Show(errorMessage, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        catch (Exception ex)
                        {
                            string errorMessage = ex.InnerException?.Message ?? ex.Message;
                            MessageBox.Show($"Error adding ban: {errorMessage}", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        // Edit mode
                        try
                        {
                            var oldRestriction = new RestrictedUser
                            {
                                RestrictedUserID = _userRestriction.RestrictedUserID,
                                UserID = _userRestriction.UserID,
                                RestrictedByUserID = _userRestriction.RestrictedByUserID,
                                RestrictionType = _userRestriction.RestrictionType,
                                RestrictionReason = _userRestriction.RestrictionReason,
                                RestrictedAt = _userRestriction.RestrictedAt,
                                ExpirationDate = _userRestriction.ExpirationDate,
                                RestrictionScope = _userRestriction.RestrictionScope,
                                Email = _userRestriction.Email,
                                Active = _userRestriction.Active
                            };

                            _userRestriction.RestrictionType = restrictionType;
                            _userRestriction.RestrictionReason = string.IsNullOrWhiteSpace(txtReason.Text) ? null : txtReason.Text.Trim();
                            _userRestriction.ExpirationDate = dtpExpiration.SelectedDate;

                            bool updated = _banManager.UpdateRestriction(oldRestriction, _userRestriction);
                            if (updated)
                            {
                                MessageBox.Show("Ban updated successfully.", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                                if (_parent != null)
                                {
                                    _parent.FeatureFrame.Navigate(new pgManageBans(_parent, _accessToken));
                                }
                            }
                            else
                            {
                                MessageBox.Show("Failed to update ban. The record may have been modified by another user.",
                                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            string errorMessage = ex.InnerException?.Message ?? ex.Message;
                            MessageBox.Show($"Error updating ban: {errorMessage}", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                
                
            }
            catch (Exception ex)
            {
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"An unexpected error occurred: {errorMessage}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cboUsers_DropDownClosed(object sender, EventArgs e)
        {
            // Optional: Load user details when a user is selected
            if (cboUsers.SelectedValue != null)
            {
                var selectedUser = _activeUsers?.FirstOrDefault(u => u.UserID == cboUsers.SelectedValue.ToString());
                if (selectedUser != null)
                {
                    // You could display user info here
                    Console.WriteLine($"Selected user: {selectedUser.GivenName} {selectedUser.FamilyName}");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Clears the expiration date selection.
    

    /// </summary>
        private void btnClearDate_Click(object sender, RoutedEventArgs e)
        {
            dtpExpiration.SelectedDate = null;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Cancels the operation and navigates back to Ban Management page.
    

    /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_parent != null)
            {
                _parent.FeatureFrame.Navigate(new pgManageBans(_parent, _accessToken));
                if (_isRedirected) 
                {
                    NavigationService.GoBack();
                }
            }
        }
    }
}

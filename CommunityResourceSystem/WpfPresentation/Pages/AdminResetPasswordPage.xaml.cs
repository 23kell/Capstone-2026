// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        Code-behind for AdminResetPasswordPage.xaml. Lets a System
//                 Administrator search for any user and set a new password on
//                 their behalf without requiring the user to initiate a reset.
//                 Loads all users on page load, filters by the search box in
//                 real time, reveals the password-entry panel when a row is
//                 selected, validates minimum length (8 chars) and password
//                 match, then delegates hashing + persistence to
//                 IPasswordResetTokenManager.ResetUserPasswordViaEmail.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Interaction logic for the Admin Reset Password page. Allows an
    ///          administrator to search for any user account and directly set a
    ///          new password for them. Uses IPasswordResetTokenManager for
    ///          password hashing and persistence so the logic is consistent with
    ///          the existing email-based OTP reset flow (same stored procedure).
    /// </summary>
    public partial class AdminResetPasswordPage : Page
    {
        private readonly MainWindow _parent;
        private readonly UserVM _accessToken;
        private readonly IUserManager _userManager;
        private readonly IPasswordResetTokenManager _passwordResetTokenManager;

        private List<User> _allUsers = new();
        private User? _selectedUser;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Constructs the page, validates the Admin role, initialises
        ///          managers, and loads the full user list into the DataGrid.
        /// </summary>
        public AdminResetPasswordPage(MainWindow parent, UserVM accessToken)
        {
            InitializeComponent();
            _parent       = parent;
            _accessToken  = accessToken;
            _userManager  = new UserManager();
            _passwordResetTokenManager = new PasswordResetTokenManager();

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You do not have permission to reset user passwords.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            LoadUsers();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Retrieves all users from the logic layer and binds them to
        ///          the DataGrid. Caches the full list so search can filter
        ///          client-side without a round-trip per keystroke.
        /// </summary>
        private void LoadUsers()
        {
            try
            {
                _allUsers        = _userManager.GetUsers();
                dgUsers.ItemsSource = _allUsers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load users.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Filters the cached user list by name or email as the admin
        ///          types. Resets the selection panel when the filter changes.
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string term = txtSearch.Text.Trim().ToLower();
            dgUsers.ItemsSource = string.IsNullOrEmpty(term)
                ? _allUsers
                : _allUsers.Where(u =>
                    (u.GivenName  ?? "").ToLower().Contains(term) ||
                    (u.FamilyName ?? "").ToLower().Contains(term) ||
                    (u.Email      ?? "").ToLower().Contains(term))
                  .ToList();

            HideResetPanel();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Clears the search box and restores the full user list.
        /// </summary>
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            dgUsers.ItemsSource = _allUsers;
            HideResetPanel();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Reveals the password-entry panel when a user row is selected
        ///          and populates the label with the selected user's name and email.
        /// </summary>
        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = dgUsers.SelectedItem as User;

            if (_selectedUser == null)
            {
                HideResetPanel();
                return;
            }

            txtSelectedUser.Text =
                $"Resetting password for:  {_selectedUser.GivenName} {_selectedUser.FamilyName}  —  {_selectedUser.Email}";

            ClearErrors();
            pwdNew.Clear();
            pwdConfirm.Clear();
            pnlReset.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Validates the two password fields (min length, match) then
        ///          calls ResetUserPasswordViaEmail to hash and persist the new
        ///          password. Shows a success dialog and collapses the panel on
        ///          success, or displays inline errors on failure.
        /// </summary>
        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            ClearErrors();

            string newPassword     = pwdNew.Password;
            string confirmPassword = pwdConfirm.Password;
            bool valid = true;

            if (newPassword.Length < 8)
            {
                lblNewError.Text = "Password must be at least 8 characters.";
                valid = false;
            }

            if (confirmPassword != newPassword)
            {
                lblConfirmError.Text = "Passwords do not match.";
                valid = false;
            }

            if (!valid) return;

            MessageBoxResult confirm = MessageBox.Show(
                $"Reset the password for:\n\n  {_selectedUser.GivenName} {_selectedUser.FamilyName}  ({_selectedUser.Email})\n\n" +
                "This will take effect immediately. Continue?",
                "Confirm Password Reset",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                bool success = _passwordResetTokenManager.ResetUserPasswordViaEmail(
                    _selectedUser.UserID!, newPassword);

                if (success)
                {
                    MessageBox.Show(
                        $"Password for {_selectedUser.GivenName} {_selectedUser.FamilyName} has been reset successfully.\n\n" +
                        "Please notify the user of their new password through a secure channel.",
                        "Password Reset Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    HideResetPanel();
                    dgUsers.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show(
                        "The password could not be updated. The account may be inactive.",
                        "Reset Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while resetting the password:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Collapses the reset panel and clears the DataGrid selection.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            dgUsers.SelectedItem = null;
            HideResetPanel();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates back to the Admin Panel page.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new AdminPanelPage(_parent, _accessToken));
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private void HideResetPanel()
        {
            pnlReset.Visibility = Visibility.Collapsed;
            _selectedUser = null;
            ClearErrors();
        }

        private void ClearErrors()
        {
            lblNewError.Text     = "";
            lblConfirmError.Text = "";
        }
    }
}

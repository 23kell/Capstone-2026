// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Code-behind for ViewAccountPage.xaml (CRS-SYS-121).
//                  Read-only display of the signed-in user's profile.
//                  Loads data from the UserVM access token and optionally
//                  re-queries IUserManager for any fields that may not be
//                  carried on the access token (phone, address, zip).
//                  Edit Profile button navigates to AddEditUserAccount in
//                  edit mode; Change Password button navigates to ChangePassword.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: Code-behind for the View My Account page (CRS-SYS-121).
    ///          Displays the signed-in user's identity, contact info,
    ///          roles, and active status in a read-only layout.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ViewAccountPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IUserManager _userManager;
        private readonly MainWindow _mainWindow;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Default constructor used by MainWindow's navigation
        ///          handler. Creates a real UserManager internally.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ViewAccountPage(MainWindow mainWindow, UserVM accessToken)
        {
            _mainWindow = mainWindow;
            _accessToken = accessToken;
            _userManager = new UserManager();

            InitializeComponent();
            Loaded += ViewAccountPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: DI-style constructor for unit tests / mocking. Lets
        ///          tests inject a fake IUserManager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ViewAccountPage(
            MainWindow mainWindow,
            UserVM accessToken,
            IUserManager userManager)
        {
            _mainWindow = mainWindow;
            _accessToken = accessToken;
            _userManager = userManager;

            InitializeComponent();
            Loaded += ViewAccountPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Page Loaded handler — triggers the initial data load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ViewAccountPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProfile();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Populates the page fields from the logged-in UserVM.
        ///          Attempts to supplement with a fresh UserManager lookup
        ///          to pick up any fields not carried on the access token.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadProfile()
        {
            if (_accessToken == null)
            {
                ShowError("You must be signed in to view your account.");
                return;
            }

            // ── Prime from the access token (what we already have) ──
            string givenName = _accessToken.GivenName ?? string.Empty;
            string familyName = _accessToken.FamilyName ?? string.Empty;
            string email = _accessToken.Email ?? string.Empty;
            string phone = string.Empty;
            string street = string.Empty;
            string zip = string.Empty;
            bool isActive = true;
            List<string> roles = (_accessToken.Roles ?? new List<string>())
                                     .Where(r => !string.IsNullOrWhiteSpace(r))
                                     .Distinct()
                                     .ToList();

            // ── Refresh from DB for fields not always on the token ──
            try
            {
                var full = _userManager.GetUserByEmail(email);
                if (full != null)
                {
                    if (!string.IsNullOrWhiteSpace(full.GivenName))
                        givenName = full.GivenName;
                    if (!string.IsNullOrWhiteSpace(full.FamilyName))
                        familyName = full.FamilyName;
                    if (!string.IsNullOrWhiteSpace(full.PhoneNumber))
                        phone = full.PhoneNumber;
                    if (!string.IsNullOrWhiteSpace(full.ZipCode))
                        zip = full.ZipCode;
                    if (!string.IsNullOrWhiteSpace(full.StreetAddress))
                        street = full.StreetAddress;
                    isActive = full.IsActive;
                }
            }
            catch (Exception ex)
            {
                // Soft-fail: we still have the token data to show.
                ShowError($"Some profile data could not be refreshed: {ex.Message}");
            }

            // ── Bind to visual elements ──
            txtAvatarInitial.Text = string.IsNullOrWhiteSpace(givenName)
                ? (string.IsNullOrWhiteSpace(email) ? "?" : email.Substring(0, 1).ToUpper())
                : givenName.Substring(0, 1).ToUpper();

            string fullName = $"{givenName} {familyName}".Trim();
            txtFullName.Text = string.IsNullOrWhiteSpace(fullName) ? "—" : fullName;
            txtEmailHeader.Text = string.IsNullOrWhiteSpace(email) ? "—" : email;

            txtGivenName.Text = string.IsNullOrWhiteSpace(givenName) ? "—" : givenName;
            txtFamilyName.Text = string.IsNullOrWhiteSpace(familyName) ? "—" : familyName;
            txtEmail.Text = string.IsNullOrWhiteSpace(email) ? "—" : email;
            txtPhoneNumber.Text = string.IsNullOrWhiteSpace(phone) ? "—" : phone;
            txtStreetAddress.Text = string.IsNullOrWhiteSpace(street) ? "—" : street;
            txtZipCode.Text = string.IsNullOrWhiteSpace(zip) ? "—" : zip;
            txtUserID.Text = string.IsNullOrWhiteSpace(_accessToken.UserID)
                ? "—"
                : _accessToken.UserID;

            // Status pill
            if (isActive)
            {
                txtStatusPill.Text = "Active";
                brdStatusPill.Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#5CB85C"));
            }
            else
            {
                txtStatusPill.Text = "Inactive";
                brdStatusPill.Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#6C757D"));
            }

            // Roles
            if (roles.Count > 0)
            {
                icRoles.ItemsSource = roles;
                icRoles.Visibility = Visibility.Visible;
                txtNoRoles.Visibility = Visibility.Collapsed;
            }
            else
            {
                icRoles.ItemsSource = null;
                icRoles.Visibility = Visibility.Collapsed;
                txtNoRoles.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Displays an inline error banner at the bottom of the content area.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ShowError(string message)
        {
            txtError.Text = message;
            pnlError.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Navigates to AddEditUserAccount in edit mode so the user can
        ///          update their profile. Uses NavigationService.Navigate so the
        ///          existing MainWindow FeatureFrame back-stack behaves correctly.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnEditProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(
                    new AddEditUserAccount(_mainWindow, _accessToken));
            }
            catch (Exception ex)
            {
                ShowError($"Unable to open the Edit Profile page: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Navigates to the ChangePassword page so the user can update
        ///          their password.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(
                    new ChangePassword(_accessToken, _userManager));
            }
            catch (Exception ex)
            {
                ShowError($"Unable to open the Change Password page: {ex.Message}");
            }
        }
    }
}

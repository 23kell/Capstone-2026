using Azure.Core;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Security.Authentication;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfPresentation.Controls;
using WpfPresentation.Features.DonationRequest;
using WpfPresentation.Features.MODULE;
using WpfPresentation.Pages;
using WpfPresentation.Themes;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/23/2026
    /// Summary: Main window class that provides the primary user interface for the Community Support System,
    ///          including navigation, authentication, and access to service provider management features.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/11/2026
    /// What was Changed: Added RequireLoginThenNavigate for redirect-after-login support across all
    ///                   protected handlers. Standardized all authentication MessageBox calls to use
    ///                   "Authentication Required" title and MessageBoxImage.Information.
    ///                   Fixed duplicate method definitions, syntax error in mnuViewMyRequests_Click,
    ///                   and missing Admin role check in mnuAdminPanelPage_Click lambda.
    /// </summary>
    public partial class MainWindow : Window
    {
        private IUserManager _userManager;
        internal UserVM _accessToken = null;
        private bool _isBannedMode = false;
        private IDonationManager _donationManager;
        private IAnnouncementManager _announcementManager;
        private IProviderRestrictionManager _providerRestrictionManager;
        private IVolunteerManager _volunteerManager;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/05/2026
        /// Summary: Stores a pending page factory and navigates to the login page.
        ///          After successful login, LoginPage will invoke the factory and navigate
        ///          to the originally requested page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        internal Func<Page> _pendingNavigation = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageFactory"></param>
        internal void RequireLoginThenNavigate(Func<Page> pageFactory)
        {
            _pendingNavigation = pageFactory;
            FeatureFrame.Navigate(new LoginPage(this));
        }


        public MainWindow()
        {
            _userManager = new UserManager();
            _announcementManager = new AnnouncementManager();
            _providerRestrictionManager = new ProviderRestrictionManager();
            _volunteerManager = new VolunteerManager();
            InitializeComponent();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LogOut();
            try
            {
                List<ProviderRestriction> expiredRestrictions = _providerRestrictionManager.GetExpiredProviderRestrictions();
                foreach (var restriction in expiredRestrictions)
                {
                    _providerRestrictionManager.DeactivateProviderRestriction(restriction.RestrictionID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an error disabling some restrictions, " + ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Navigates to a page for a user to change their password.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox.
        /// </summary>
        private void mnuChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to change your password.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ChangePassword(_accessToken, _userManager));
                return;
            }

            FeatureFrame.Navigate(new ChangePassword(_accessToken, _userManager));
        }

        private void mnuPrivacyPolicy_Click(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/09/2026
        /// Summary: This method handles the About drop down menu click and displays the AboutPage.xaml.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/09/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void mnuAbout_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.Owner = this;
            aboutWindow.ShowDialog();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Handles the Search button click in the MainWindow header (CRS-SYS-101).
        ///          Reads the query from txtSearch, validates it is non-empty, then
        ///          navigates to SearchResultsPage with injected managers.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ExecuteSearch();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Handles Enter key press in the txtSearch TextBox (CRS-SYS-101).
        ///          Triggers search on Enter so users don't have to click the button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                ExecuteSearch();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Core search dispatch method — reads txtSearch, validates the query is
        ///          non-empty, then navigates FeatureFrame to SearchResultsPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ExecuteSearch()
        {
            var query = txtSearch?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a search term.", "Search",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var serviceProviderManager = new ServiceProviderManager();
            var serviceListManager = new ServiceListManager();

            FeatureFrame.Navigate(
                new SearchResultsPage(query, serviceProviderManager, serviceListManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Handles the Settings menu click event (CRS-SYS-103). Navigates to
        ///          UserSettingsPage with a new IUserSettingsManager instance. Login is
        ///          required — settings are user-specific.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuSettings_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access your settings.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                    new UserSettingsPage(_accessToken, new UserSettingsManager()));
                return;
            }

            FeatureFrame.Navigate(new UserSettingsPage(_accessToken, new UserSettingsManager()));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Handles the Help → Contact Us menu click (CRS-SYS-102).
        ///          Opens the ContactWindow as a modal dialog. No login required
        ///          because contact information is static and public-facing.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuContactUs_Click(object sender, RoutedEventArgs e)
        {
            var contactWindow = new ContactWindow();
            contactWindow.Owner = this;
            contactWindow.ShowDialog();
        }


        ///<summary>
        /// Creator: Yahya Halim
        /// Created: 01/29/2026
        /// Summary: This method handles the Where to Donate button click event and navigates
        ///          to the Where to Donate page.
        /// Last updated by:
        /// Last updated:
        /// Changes: Initial Creation.
        ///</summary>
        private void btnDonate_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new pgWhereToDonate(this));
        }

        ///<summary>
        /// Creator: Yahya Halim
        /// Created: 01/29/2026
        /// Summary: This method handles the Donation Manage button click event and navigates
        ///          to the Donation Manager page. Authentication is enforced on the page itself
        ///          via Page_Loaded; no additional check is required here.
        /// Last updated by: Yahya Halim
        /// Last updated: 01/29/2026
        /// Changes: Initial Creation.
        ///</summary>
        private void mnuDonation_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new pgManageDonations(this));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Navigates to the Schedule Drop-off page for donors to schedule
        ///          a time to drop off their donations at a warehouse.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void mnuScheduleDropOff_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to schedule a drop-off time.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgScheduleDropOff(_accessToken, this));
                return;
            }

            FeatureFrame.Navigate(new pgScheduleDropOff(_accessToken, this));
        }

        /// <summary>
        /// Creator: Yahya Halim (implemented by Antigravity)
        /// Created: 04/17/2026
        /// Summary: Navigates to the View Drop-off Appointments page for the logged-in user.
        /// </summary>
        private void mnuViewDropOffAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your drop-off appointments.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgViewDropOffAppointments(_accessToken, this));
                return;
            }

            FeatureFrame.Navigate(new pgViewDropOffAppointments(_accessToken, this));
        }

        ///<summary>
        /// Creator: Yahya Halim
        /// Created: 01/29/2026
        /// Summary: This method handles the Ban User Manage button click event and checks if the user
        ///          is an admin before navigating to the ban management page.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication and authorization MessageBoxes.
        ///</summary>
        private void mnuBan_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access ban management.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "Access denied. Admin role required to manage bans.",
                            "Authorization Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new pgManageBans(this);
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Admin role required to manage bans.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new pgManageBans(this));
        }

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method handles the login button click event and either navigates
        ///          to the login page or logs the current user out depending on the button state.
        /// Last updated by:
        /// Last updated:
        /// Changes: btnLogin_Click Initial Creation.
        ///</summary>
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (btnLogin.Content.ToString().Equals("Log Out"))
            {
                LogOut();
            }
            else
            {
                FeatureFrame.Navigate(new LoginPage(this));
            }
        }

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method logs the current user out of the application and resets
        ///          the UI to its default state.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/13/2026
        /// Changes: Clearing navigation history and removing options of go back.
        ///</summary>
        public void LogOut()
        {
            _accessToken = null;
            btnLogin.Content = "Log In";
            btnLogin.IsDefault = true;
            txtStatusMessage.Text = "Welcome. Please Sign in to continue.";

            // CRS-SYS-103: Reset appearance to defaults on logout so the
            // next user always starts from the clean light/medium state.
            // Their own saved preference will be applied by SetUpUI()
            // after they successfully log in.
            ThemeManager.ApplyTheme("light");
            FontSizeManager.ApplyFontSize("medium");

            ResetUIMode();

            FeatureFrame.Navigate(new HomePage());

            while (FeatureFrame.CanGoBack)
            {
                FeatureFrame.RemoveBackEntry();
            }
        }

        private void btnForClients_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnServices_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnHelp_Click(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the For Providers button click event, checks if the user
        ///          is authenticated, and displays a context menu with provider management options
        ///          if the user is logged in. Redirects to the login page if not authenticated.
        ///          Note: This handler intentionally uses a direct LoginPage navigate rather than
        ///          RequireLoginThenNavigate — the button opens a context menu for authenticated
        ///          users, so there is no single pending destination to redirect to.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/29/2026
        /// Changes: Removed errant ClassProvidersHubPage navigation and unused Frame
        ///          instantiation that Abe placed inside this handler by mistake.
        /// </summary>
        private void btnProviders_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access provider features.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            Button btn = sender as Button;
            if (btn != null && btn.ContextMenu != null)
            {
                btn.ContextMenu.PlacementTarget = btn;
                btn.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                btn.ContextMenu.IsOpen = true;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the Create Provider menu item click event, checks if the user
        ///          is authenticated, sets the current user ID on the create page, and navigates
        ///          to the ManageServiceProviderPage in CREATE mode.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuCreateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create a provider account.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var page = new ManageServiceProviderPage();
                    page.CurrentUserId = _accessToken.UserID;
                    return page;
                });
                return;
            }

            var createPage = new ManageServiceProviderPage();
            createPage.CurrentUserId = _accessToken.UserID;
            FeatureFrame.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the View All Providers menu item click event, checks if the user
        ///          is authenticated, and navigates to the ViewAllServiceProvidersPage.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuViewAllProviders_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllServiceProvidersPage());
                return;
            }

            FeatureFrame.Navigate(new ViewAllServiceProvidersPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the Update Provider menu item click event, checks if the user
        ///          is authenticated, and navigates to the ViewAllServiceProvidersPage where the user
        ///          can select a provider to update.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuUpdateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to update providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    MessageBox.Show(
                        "Please select a provider from the list to update.",
                        "Select Provider",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return new ViewAllServiceProvidersPage();
                });
                return;
            }

            MessageBox.Show(
                "Please select a provider from the list to update.",
                "Select Provider",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            FeatureFrame.Navigate(new ViewAllServiceProvidersPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the Deactivate Provider menu item click event, checks if the user
        ///          is authenticated, and navigates to the ViewAllServiceProvidersPage where the user
        ///          can select a provider to deactivate.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuDeactivateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to deactivate providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    MessageBox.Show(
                        "Please select a provider from the list to deactivate.",
                        "Select Provider",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return new ViewAllServiceProvidersPage();
                });
                return;
            }

            MessageBox.Show(
                "Please select a provider from the list to deactivate.",
                "Select Provider",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            FeatureFrame.Navigate(new ViewAllServiceProvidersPage());
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuPreferences_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuTermsAndConditions_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuExit_Click(object sender, RoutedEventArgs e)
        {

        }

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method handles navigation events for the feature frame and
        ///          updates the UI when a user is authenticated.
        /// Last updated by:
        /// Last updated:
        /// Changes: FeatureFrame_Navigated Initial Creation.
        ///</summary>
        private void FeatureFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (_accessToken != null)
            {
                SetUpUI();
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method configures the user interface based on the authenticated
        ///          user's roles and displays a personalized welcome message.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: CRS-SYS-103 — Added theme reload from database after login.
        ///                   Loads the logged-in user's saved Theme preference via
        ///                   UserSettingsManager and applies it via ThemeManager.
        ///                   Falls back to AppPreferences (IsolatedStorage) on error.
        ///                   Also updates statMessage references to txtStatusMessage.Text
        ///                   so the status bar text respects the DynamicResource foreground.
        /// </summary>
        private void SetUpUI()
        {
            btnLogin.Content = "Log Out";

            // ── CRS-SYS-103: Reload user's saved theme from database after login ──
            // This ensures the theme set in UserSettingsPage is restored when the
            // user logs in, even if it wasn't applied via AppPreferences on startup.
            try
            {
                var settingsManager = new UserSettingsManager();
                var settings = settingsManager.GetOrCreateUserSettings(_accessToken.UserID);
                ThemeManager.ApplyTheme(settings.Theme);
                FontSizeManager.ApplyFontSize(settings.FontSize);
                AppPreferences.Save(settings.Theme, settings.FontSize);
            }
            catch (Exception)
            {
                ThemeManager.ApplyTheme(AppPreferences.LoadTheme());
                FontSizeManager.ApplyFontSize(AppPreferences.LoadFontSize());
            }
            // ── end CRS-SYS-103 theme reload ─────────────────────────────────────

            if (_accessToken == null || _accessToken.Roles == null || _accessToken.Roles.Count == 0)
            {
                txtStatusMessage.Text = "No roles assigned.";
                return;
            }

            if (_accessToken.Roles.Contains("Banned"))
            {
                ShowBannedUserMode();
                return;
            }
            else
            {
                ResetUIMode();
            }

            // Check for warnings
            var banManager = new BanManager();
            var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
            string warningMessage = "";
            if (activeRestrictions != null && activeRestrictions.Any(r => r.RestrictionType == "Warning"))
            {
                var warning = activeRestrictions.First(r => r.RestrictionType == "Warning");
                warningMessage = $" [WARNING: {warning.RestrictionReason}]";
            }

            // Set up notification center for authenticated user
            if (_accessToken != null)
            {
                notificationCenter.SetCurrentUser(_accessToken.UserID);
            }

            string roleList = "";
            for (int i = 0; i < _accessToken.Roles.Count; i++)
            {
                roleList += _accessToken.Roles[i];

                if (i < _accessToken.Roles.Count - 2)
                {
                    roleList += ", ";
                }
                else if (i == _accessToken.Roles.Count - 2)
                {
                    if (_accessToken.Roles.Count > 2)
                    {
                        roleList += ", ";
                    }
                    roleList += "and ";
                }

            }
            txtStatusMessage.Text = "Hi, " + _accessToken.GivenName + "." + " You are signed in as: " + roleList + "." + warningMessage;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/05/2026
        /// Summary: Opens the vehicle page associated with the logged in user.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuVehicles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view vehicles.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new VehicleListPage(new VehicleManager(), _accessToken));
                return;
            }

            FeatureFrame.Navigate(new VehicleListPage(new VehicleManager(), _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/14/2026
        /// Summary: Opens the community post page from the file menu.
        /// Last updated by: Blake Blong
        /// Last updated: N/A
        /// Changes: 
        /// </summary>
        private void mnuPosts_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view posts.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new PostListPage(new PostManager(), _accessToken));
                return;
            }

            FeatureFrame.Navigate(new PostListPage(new PostManager(), _accessToken));
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/10/2026
        /// Summary: Navigates to the AddEditUserAccount page to let the user sign up.
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/10/2026
        /// Changes: Initial Creation.
        ///</summary>
        private void mnuAddAccount_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new AddEditUserAccount(this));
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: Takes the user to their account settings.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        ///</summary>
        private void mnuEditAccount_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to edit your account.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AddEditUserAccount(this, _accessToken));
                return;
            }

            FeatureFrame.Navigate(new AddEditUserAccount(this, _accessToken));
        }

        private void mnuServiceAreaList_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new ViewListOfServiceAreasPage(_accessToken));
        }

        private void mnuCreateServiceArea_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || !_accessToken.Roles.Contains("Admin"))
            {
                FeatureFrame?.Navigate(new ViewListOfServiceAreasPage(_accessToken));
            }
            else
            {
                FeatureFrame.Navigate(new CreateEditServiceAreaPage(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/10/2026
        /// Summary: Sends the user to a create meeting page.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuCreateMeeting_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create a meeting.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "Access denied. Admin role required to create a meeting.",
                            "Authorization Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new CreateOrEditMeetingPage(_accessToken);
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Admin role required to create a meeting.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new CreateOrEditMeetingPage(_accessToken));
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/10/2026
        /// Summary: Sends the user to a view meeting detail page.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuViewMeetingDetail_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view meeting details.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewDetailMeetingPage());
                return;
            }

            FeatureFrame.Navigate(new ViewDetailMeetingPage());
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03/2026
        /// Summary: This method navigates to the Education List
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void mnuViewAllEducation_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new EducationList());
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: This method navigates to the View All Courses page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuViewAllCourses_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view all courses.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllCourses(_accessToken.UserID));
                return;
            }

            FeatureFrame.Navigate(new ViewAllCourses(_accessToken.UserID));
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: This method navigates to the Add A Course page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuAddACourse_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to add a new course.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AddACourse(_accessToken.UserID));
                return;
            }

            FeatureFrame.Navigate(new AddACourse(_accessToken.UserID));
        }

        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 02/08/2026
        /// Summary: Event Listener for Announcement Navigation Double Click.
        /// Last Updated By: Robert Biggart
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnAnnouncementNavigation_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Announcement mockExistingAnnouncement = new Announcement()
            {
                AnnouncementID = "eeeeeeee-1111-eeee-1111-eeeeeeee1111",
                AnnouncementTitle = "Faked Announcement (GUI Mock)",
                AnnouncementDetails = "Details of Faked Announcement (GUI Mock)",
                AnnouncementType = "Update",
                Importance = "Low",
                Location = "Pella, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                Addressees = "Class 7",
            };

            Announcement existingAnnouncement = _announcementManager.GetAnnouncementByID("6f9612fc-8b82-dd51-b42d-00c04fc924fd");

            // Add Announcement Test
            //FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager));

            // Update Announcement Mock
            // FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager, mockExistingAnnouncement));
            // Update Announcement Test
            FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager, existingAnnouncement));
        }

        ///<summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-13
        /// Summary: Temporary Location for View Perishable Locations.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///</summary>
        private void mnuPreishableLocation_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view storage locations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewPerishableLocations(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new ViewPerishableLocations(_accessToken));
        }

        ///<summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-13
        /// Summary: Temporary Location for View Item Locations.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///</summary>
        private void mnuItemLocation_Checked(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view storage locations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewItemLocations(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new ViewItemLocations(_accessToken));
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Click event that redirects the user to the sponsors page if the user is logged in.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///</summary>
        private void mnuViewSponsors_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view sponsors.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SponsorPage());
                return;
            }

            FeatureFrame.Navigate(new SponsorPage());
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Click event that redirects the user to the Add/edit sponsors page if the user is logged in.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/11/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox.
        /// </summary>
        private void mnuAddSponsors_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to add or edit a sponsor.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var createPage = new AddEditSponsorPage();
                    createPage.UserId = _accessToken.UserID;
                    return createPage;
                });
                return;
            }

            var createPage = new AddEditSponsorPage();
            createPage.UserId = _accessToken.UserID;
            FeatureFrame.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Navigates to a page where you can view a list of meetings.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuViewMeetings_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view meetings.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new MeetingList(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new MeetingList(_accessToken));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Navigates to the Donation Approval page for authorized managers.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication and authorization MessageBoxes.
        /// </summary>
        private void mnuDonationApproval_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to manage donation approvals.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Manager") && !_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "Access denied. Manager or Admin role required to approve donations.",
                            "Authorization Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new pgDonationApproval(this);
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Manager") && !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Manager or Admin role required to approve donations.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new pgDonationApproval(this));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Processes expired donation requests and sends email notifications
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        private void mnuProcessExpiredRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to process expired requests.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (!_accessToken.Roles.Contains("Manager") && !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Manager or Admin role required to process expired requests.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            try
            {
                var expirationService = new DonationRequestExpirationService();
                int processedCount = expirationService.ProcessExpiredDonationRequests(30);

                MessageBox.Show(
                    $"Successfully processed {processedCount} expired donation request(s). Email notifications have been sent.",
                    "Process Complete",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error processing expired requests: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/13/2026
        /// Summary: This method handles the checks if the user is authenticated, and navigates
        ///          to the SelectUsersAdminPage where the admin can select a user to view details.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuSelectUsersAdminPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access the user admin page.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SelectUsersAdminPage());
                return;
            }

            FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        private void mnuAccountRecovery_Click(object sender, RoutedEventArgs e)
        {
            ModalHost.Content = new AccountRecoveryControl(new PasswordResetTokenManager());
            ModalHost.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/19/2026
        /// Summary: Handles the View My Requests click event. Verifies the user is authenticated and,
        ///          if logged in, navigates to display the logged-in user's requests.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/11/2026
        /// What Was Changed: Fixed syntax error in MessageBox.Show call (misplaced semicolon).
        ///                   Replaced bare return with RequireLoginThenNavigate.
        ///                   Removed unnecessary else. Standardized authentication MessageBox.
        /// </summary>
        private void mnuViewMyRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your requests.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllRequestsRecipientPage(_accessToken!.UserID));
                return;
            }

            FeatureFrame.Navigate(new ViewAllRequestsRecipientPage(_accessToken.UserID));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/19/2026
        /// Summary: Handles the View User Details click event. Verifies authentication and Admin role,
        ///          then navigates to the SelectUsersAdminPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced bare return with RequireLoginThenNavigate.
        ///                   Standardized authentication and authorization MessageBoxes.
        ///                   Removed duplicate stub definition.
        /// </summary>
        private void mnuViewUsersDetails_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view user details.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "Access denied. Admin role required to view user details.",
                            "Authorization Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new SelectUsersAdminPage();
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Admin role required to view user details.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/19/2026
        /// Summary: Handles the Modify System Roles click event. Verifies authentication and Admin role,
        ///          then navigates to the ModifySystemRoles page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced bare return with RequireLoginThenNavigate.
        ///                   Standardized authentication and authorization MessageBoxes.
        /// </summary>
        private void mnuModifySystemRoles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to modify system roles.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "Access denied. Admin role required to modify system roles.",
                            "Authorization Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new ModifySystemRoles();
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access denied. Admin role required to modify system roles.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new ModifySystemRoles());
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/17/2026
        /// Summary: This method handles the Events menu click event. It verifies that the user
        ///          is logged in and navigates to the EventsPage if authorized.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced bare return with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuEvents_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to view events.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new EventsPage(_accessToken));
                    return;
                }

                FeatureFrame.Navigate(new EventsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Events Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 02/20/2026
        /// Summary: Handles click event for accessing the inventory view.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuViewInventory_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view inventory.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewInventory());
                return;
            }

            FeatureFrame.Navigate(new ViewInventory());
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates the application back to the Home page.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added a helper method to navigate back to the home page.
        /// </summary>
        public void NavigateToHome()
        {
            FeatureFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
            FeatureFrame.Navigate(new HomePage());
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/17/2026
        /// Summary: Handles the File menu click for the Class Providers Hub feature.
        ///          Verifies user authentication and navigates to ClassProvidersHubPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuClassProvidersHub_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access the Class Providers Hub.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ClassProvidersHubPage());
                return;
            }

            FeatureFrame.Navigate(new ClassProvidersHubPage());
        }


        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/27/2026
        /// Summary: Navigates to ProfileImagePage when the Profile Image menu item is clicked. If the user is not authenticated, navigates to LoginPage.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/27/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        /// <param name="sender">Menu item that triggered the click event.</param>
        /// <param name="e">Routed event arguments.</param>
        private void mnuProfileImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check authentication
                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to manage your profile image.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }

                FeatureFrame.Navigate(new ProfileImagePage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating to the Profile Image page.\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Handles navigation to the Create Notice page. Ensures the user is authenticated
        ///          before allowing access to the notice creation feature.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void mnuNoticePage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check authentication before allowing access to the Create Notice feature
                if (Object.Equals(_accessToken, null))
                {
                    MessageBox.Show(
                        "Please log in to create notices.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Redirect user to login page if not authenticated
                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }

                FeatureFrame.Navigate(new CreateNoticePage(_accessToken, new NoticeManager(new NoticeAccessor())));

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating to the Create Notice page.\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/03/2026
        /// Summary: Handles navigation to the View Notices page so administrators can view all system notifications.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/03/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void mnuViewNoticesPage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ensure the user is authenticated before allowing access to the notifications list
                if (Object.Equals(_accessToken, null))
                {
                    MessageBox.Show(
                        "Please log in to view notifications.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Redirect user to login page if they are not authenticated
                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }

                // Navigate to the View Notices page for authenticated users
                FeatureFrame.Navigate(new ViewNoticesPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating to the View Notices page.\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/16/2026
        /// Summary: Handles the Walk-in Period List menu click event.
        ///          Checks authentication, looks up the user's provider profile,
        ///          and navigates to the WalkInPeriodListPage for CRS-SP-14 / CRS-SP-15.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuWalkInPeriodListPage_Click(object sender, RoutedEventArgs e)
        {
            if (Object.Equals(_accessToken, null))
            {
                MessageBox.Show(
                    "Please log in to view walk-in periods.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    IServiceProviderManager providerManager = new ServiceProviderManager();
                    var providers = providerManager.GetServiceProvidersByUserId(_accessToken.UserID);
                    if (Object.Equals(providers, null) || providers.Count.Equals(0))
                    {
                        MessageBox.Show(
                            "No service provider profile found for your account.\nPlease create a provider profile first.",
                            "No Provider Found",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new WalkInPeriodListPage(providers[0].ProviderID);
                });
                return;
            }

            try
            {
                IServiceProviderManager providerManager = new ServiceProviderManager();
                var providers = providerManager.GetServiceProvidersByUserId(_accessToken.UserID);

                if (Object.Equals(providers, null) || providers.Count.Equals(0))
                {
                    MessageBox.Show(
                        "No service provider profile found for your account.\nPlease create a provider profile first.",
                        "No Provider Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                string providerID = providers[0].ProviderID;
                FeatureFrame.Navigate(new WalkInPeriodListPage(providerID));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading provider information:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/16/2026
        /// Summary: Handles the Manage Walk-in Period menu click event.
        ///          Checks authentication, looks up the user's provider profile,
        ///          and navigates to the ManageWalkInPeriodPage in Create mode for CRS-SP-13.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuManageWalkInPeriodPage_Click(object sender, RoutedEventArgs e)
        {
            if (Object.Equals(_accessToken, null))
            {
                MessageBox.Show(
                    "Please log in to manage walk-in periods.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    IServiceProviderManager providerManager = new ServiceProviderManager();
                    var providers = providerManager.GetServiceProvidersByUserId(_accessToken.UserID);
                    if (Object.Equals(providers, null) || providers.Count.Equals(0))
                    {
                        MessageBox.Show(
                            "No service provider profile found for your account.\nPlease create a provider profile first.",
                            "No Provider Found",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new ManageWalkInPeriodPage(providers[0].ProviderID);
                });
                return;
            }

            try
            {
                IServiceProviderManager providerManager = new ServiceProviderManager();
                var providers = providerManager.GetServiceProvidersByUserId(_accessToken.UserID);

                if (Object.Equals(providers, null) || providers.Count.Equals(0))
                {
                    MessageBox.Show(
                        "No service provider profile found for your account.\nPlease create a provider profile first.",
                        "No Provider Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                string providerID = providers[0].ProviderID;
                FeatureFrame.Navigate(new ManageWalkInPeriodPage(providerID));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading provider information:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This button brings the user to the manage waste log page.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        ///</summary>
        private void mnuManageWasteLogs_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to manage waste logs.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ManageWasteLogPage());
                return;
            }

            FeatureFrame.Navigate(new ManageWasteLogPage());
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Handles click event for viewing donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void mnuViewDonationRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view donation requests.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewDonationRequestsForUser(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new ViewDonationRequestsForUser(_accessToken));
        }

        ///<summary>
        /// Creator: Edward McKeown, Caspian Wilson
        /// Created: 02/12/2026
        /// Summary: This method checks to see if you are logged in first then directs you
        ///          to the Receiving Record list if you have proper credentials.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        ///</summary>
        private void mnuViewReceivingRecordList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view the receiving record list.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    MessageBox.Show(
                        "Authentication Validated",
                        "Receiving Record List Access Permitted",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return new ReceivingRecordList(_accessToken);
                });
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ReceivingRecordList(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Navigates to the Check In Donation page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation - Add menu and navigation for Check in Donation
        /// </summary>
        private void mnuCheckInDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to check in donations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            FeatureFrame.Navigate(new CheckInDonationWindow(_accessToken));
        }


        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Navigates to the AcceptedDonationList page to view items.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuAcceptedDonationList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view accepted donations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AcceptedDonationList(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new AcceptedDonationList(_accessToken));
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Handles the Create Donation Request menu item click. Verifies the user is
        ///          authenticated and navigates to the CreateDonationRequestPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        /// </summary>
        private void mnuCreateDonationRequest_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create a donation request.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new CreateDonationRequestPage(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new CreateDonationRequestPage(_accessToken));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/18/2026
        /// Summary: Hides and disables all navigation, menus, and sidebar controls
        ///          when a banned user is logged in.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed: Initial Creation.
        /// </summary>
        public void ShowBannedUserMode()
        {
            _isBannedMode = true;
            mainMenu.Visibility = Visibility.Collapsed;
            headerGrid.Visibility = Visibility.Collapsed;
            navBar.Visibility = Visibility.Collapsed;
            sidebarBorder.Visibility = Visibility.Collapsed;

            menuRow.Height = new GridLength(0);
            headerRow.Height = new GridLength(0);
            navRow.Height = new GridLength(0);
            sidebarColumn.Width = new GridLength(0);
            tabsetRow.Height = new GridLength(0);

            txtStatusMessage.Text = "Account Restricted. Access to application features is disabled.";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/18/2026
        /// Summary: Resets the UI components to their default visible/enabled state.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed: Initial Creation.
        /// </summary>
        public void ResetUIMode()
        {
            _isBannedMode = false;
            mainMenu.Visibility = Visibility.Visible;
            headerGrid.Visibility = Visibility.Visible;
            navBar.Visibility = Visibility.Visible;
            sidebarBorder.Visibility = Visibility.Visible;

            menuRow.Height = new GridLength(25);
            headerRow.Height = new GridLength(70);
            navRow.Height = new GridLength(65);
            sidebarColumn.Width = new GridLength(250);
            tabsetRow.Height = new GridLength(45);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Temporary Location for View Appointment Services.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/11/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox. Removed duplicate definition.
        /// </summary>
        private void mnuAppointmentServices_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your appointment slots.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    List<ServiceProvider> providers = new ServiceProviderManager().GetServiceProvidersByUserId(_accessToken.UserID);
                    return new ViewAppointmentServices(providers[0]);
                });
                return;
            }

            List<ServiceProvider> providers = new ServiceProviderManager().GetServiceProvidersByUserId(_accessToken.UserID);
            FeatureFrame.Navigate(new ViewAppointmentServices(providers[0]));
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/04/2026
        /// Summary: Navigates to the CreateReferral page.
        /// Last updated by: Celeste Brammer
        /// Last updated: 03/04/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void mnuCreateReferral_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to create a referral.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new CreateReferralRecord(_accessToken));
                    return;
                }

                FeatureFrame.Navigate(new CreateReferralRecord(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Referral Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/03/2026
        /// Summary: This method handles the Shipments menu click event. It verifies that the user
        ///          is logged in and navigates to the ShipmentPage if authorized.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Replaced bare return with RequireLoginThenNavigate.
        ///          Standardized authentication MessageBox.
        /// </summary>
        private void mnuShipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to view shipments.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new ShipmentPage(_accessToken));
                    return;
                }

                FeatureFrame.Navigate(new ShipmentPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Shipments Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/03/2026
        /// Summary: Handles the View All Provider Restrictions menu click event.
        ///          Verifies authentication and navigates to ViewAllProviderRestrictions.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox.
        /// </summary>
        private void mnuViewAllProviderRestrictions_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view provider restrictions.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllProviderRestrictions(_accessToken));
                return;
            }

            FeatureFrame.Navigate(new ViewAllProviderRestrictions(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: This method handles the Admin Panel menu click, checks if the user
        ///          is authenticated and has the Admin role, and navigates to the AdminPanelPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/11/2026
        /// What was Changed: Added Admin role check inside RequireLoginThenNavigate lambda
        ///                   to match the authenticated code path.
        /// </summary>
        private void mnuAdminPanelPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access the Admin Panel.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin"))
                    {
                        MessageBox.Show(
                            "You do not have permission to access the Admin Panel.\nAdmin role required.",
                            "Access Denied",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new AdminPanelPage(this, _accessToken);
                });
                return;
            }

            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You do not have permission to access the Admin Panel.\nAdmin role required.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            FeatureFrame.Navigate(new AdminPanelPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-24
        /// Summary: Temporary Location for Create an Appointment Service.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/11/2026
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox. Removed duplicate definition.
        /// </summary>
        private void mnuCreateAppointmentService_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create an appointment.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    List<ServiceProvider> providers = new ServiceProviderManager().GetServiceProvidersByUserId(_accessToken.UserID);
                    return new CreateAppointmentServicePage(providers[0].ProviderID);
                });
                return;
            }

            List<ServiceProvider> providers = new ServiceProviderManager().GetServiceProvidersByUserId(_accessToken.UserID);
            FeatureFrame.Navigate(new CreateAppointmentServicePage(providers[0].ProviderID));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Temporary Location for View Appointment Services.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 2026-03-23
        /// What Was Changed: Replaced direct LoginPage navigate with RequireLoginThenNavigate.
        ///                   Standardized authentication MessageBox. Removed duplicate definition.
        /// </summary>
        private void mnuAllAppointmentServices_Click(object sender, RoutedEventArgs e)
		{
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view all appointment services.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    return new ViewAllAppointmentServices();
                });
                return;
            }
            FeatureFrame.Navigate(new ViewAllAppointmentServices());
		}

		/// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Navigates user to view their accepted requests, only if the user
        ///                     is a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
         private void mnuAcceptedRequestList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view accepted requests.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    try
                    {
                        var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                        return new ViewAcceptedRequestList(_accessToken, volunteer);
                    }
                    catch (AuthenticationException ex)
                    {
                        MessageBox.Show("You must be a volunteer to view this page");
                        return new HomePage(_accessToken);
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null)
                        {
                            MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                        }
                        else
                        {
                            MessageBox.Show(ex.Message);
                        }
                        return new HomePage(_accessToken);
                    }
                });
                return;
            }
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                FeatureFrame.Navigate(new ViewAcceptedRequestList(_accessToken, volunteer));
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show("You must be a volunteer to view this page");
                FeatureFrame.Navigate(new HomePage(_accessToken));
            }
        }
        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 03/06/2026
        /// Summary: This method handles the navigation to the modify dependency groups page. It checks if the user is authentic
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 03/06/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void mnuModifyDependencyGroups_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                "You need to be logged to access this page...");
                return;
            }
            else if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You need to have Admin privileges to access this page...");
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ModifyDependencyGroups());
            }
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Handles the Find Walk-In Services menu click event.
        ///          Navigates to WalkInSearchPage (CRS-SR-05 / CRS-SR-06).
        ///          No login required — public browse page for people
        ///          seeking immediate help.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuWalkInSearch_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new WalkInSearchPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the Featured Services menu click event.
        ///          Navigates to FeaturedServicesPage (CRS-SYS-02).
        ///          No login required — guest-facing page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuFeaturedServices_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new FeaturedServicesPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the My Referrals menu click event. Navigates to
        ///          ReferralListPage showing all referrals submitted by the
        ///          logged-in user. Implements CRS-SYS-56.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuMyReferrals_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your referrals.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ReferralListPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ReferralListPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the System Roles menu click event. Verifies the user
        ///          is logged in and has the Admin role before navigating to
        ///          RoleListPage (CRS-SYS-64, CRS-SYS-80, CRS-SYS-81).
        ///          Non-admin users receive an Access Denied message.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuSystemRoles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access System Roles.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new RoleListPage());
                return;
            }
            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show("You must be an Admin to access System Roles.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new RoleListPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the Announcement Subscription menu click event.
        ///          Navigates to SubscribeAnnouncementsPage where the logged-in
        ///          Referral Recipient can manage their announcement group
        ///          preferences. Implements CRS-SR-42 (Subscribe for Announcements).
        ///          Login required — subscription preferences are user-specific.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuAnnouncementSubscription_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access Announcement Subscriptions.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SubscribeAnnouncementsPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new SubscribeAnnouncementsPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Navigates to ResourceUpdateListPage (CRS-SP-45/46/47/44/48/49).
        ///          Login required — Non-provider service coordinator.
        ///          Staff/Admin users will additionally see Create, Edit, and
        ///          Deactivate controls once the page loads.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuResourceUpdates_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view resource updates.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ResourceUpdateListPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ResourceUpdateListPage(_accessToken));
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/21/2026
        /// Summary: This button brings the user to the manage Ship To Page.
        /// Last updated by: Camren Munn
        /// Last updated: 03/21/2026
        /// Changes: Initial Creation
        /// </summary>
        private void mnuManageShipTo_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to Manage Your Shipping Addresses",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            FeatureFrame.Navigate(new ManageShipTo(_accessToken));
        }



        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This button brings the user to view a list of section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation
        /// </summary>
        private void mnuViewSectionUsers_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view section users.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SectionUserPage());
                return;
            }
            FeatureFrame.Navigate(new SectionUserPage());
		}


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: This button brings an admin to the deactivate user page
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void mnuDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to delete a user.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new DeleteUser(_userManager, _accessToken));
                return;
            }
            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show("You must be an Admin to delete a user.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new DeleteUser(_userManager, _accessToken));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Navigates to the Donation Offers catalog page for users to browse
        ///          available donations and request items.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation - UC-ADO-01 WPF Donation Offers
        /// </summary>
        private void mnuDonationOffers_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new pgDonationOffers(_accessToken, this));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Navigates to the Review Donation Offers page for managers to 
        ///          approve or decline donation offers (UC-ADO-01).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation - UC-ADO-01 WPF Review Donation Offers
        /// </summary>
        private void mnuReviewDonationOffers_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to review donation offers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgReviewDonationOffers(_accessToken, this));
                return;
            }

            // Check if user has Manager, Admin, or Receiving Clerk role
            if (!_accessToken.Roles.Contains("Manager") && 
                !_accessToken.Roles.Contains("Admin") && 
                !_accessToken.Roles.Contains("Receiving Clerk"))
            {
                MessageBox.Show(
                    "Access denied. Manager, Admin, or Receiving Clerk role required to review donation offers.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new pgReviewDonationOffers(_accessToken, this));
        }

        ///<summary>
        /// Creator: Abe Kidane
        /// Created: 04/15/2026
        /// Summary: This button brings the user to the manage Ship To Page.
        /// Last updated by: Abe Kidane
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation
        /// </summary>
        private void mnuMySignedUpSections_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FeatureFrame.Navigate(new MySignedUpSectionsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open your signed-up sections page.\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/14/2026
        /// Summary: Navigates the user to the NoticeSettingsPage where they can enable or disable notices.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/14/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void mnuNoticeSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FeatureFrame.Navigate(new NoticeSettingsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error opening Notice Settings.\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

		/// <summary>
        /// Creator: Lawson brandenburg
        /// Created: 04/12/2026
        /// Summary: The dev access for viewing all requests.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 04/12/2026
        /// Changes: Initial Creation
        /// </summary>
        private void mnuViewAllRequestsCoordinator_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view all requests",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            FeatureFrame.Navigate(new ViewAllVolunteerRequestsPage(_accessToken));
        }
    }
}
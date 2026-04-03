using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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
using WpfPresentation.Features.DonationRequest;
using WpfPresentation.Features.MODULE;
using WpfPresentation.Pages;
using WpfPresentation.Controls;
using System.Security.Authentication;
using WpfPresentation.Themes;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/23/2026
    /// Summary: Main window class that provides the primary user interface for the Community Support System,
    ///          including navigation, authentication, and access to service provider management features.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 01/31/2026
    /// What was Changed: Added Service Provider Functionality
    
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

        public MainWindow()
        {
            _userManager = new UserManager();
            _announcementManager = new AnnouncementManager();
            _providerRestrictionManager = new ProviderRestrictionManager();
            _volunteerManager = new VolunteerManager();
            InitializeComponent();
        }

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

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Navigates to a page for a user to change their password
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void mnuChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                        "Please log in to change password.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ChangePassword(_accessToken, _userManager));
            }
        }

        private void mnuPrivacyPolicy_Click(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/09/2026
        /// Summary: This method handles the About drop down menu click and displays the AboutPage.xaml 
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
        /// Summary: This method handles the Where to Donation button click event and either navigates
        ///          to the Where to Donation page or logs the current user out depending on the button state.
        /// Last updated by:
        /// Last updated: 
        /// Changes:Initial Creation.
        
    /// </summary>
        private void btnDonate_Click(object sender, RoutedEventArgs e)
        {

            FeatureFrame.Navigate(new pgWhereToDonate(this));

        }
        ///<summary>
        /// Creator: Yahya Halim
        /// Created: 01/29/2026
        /// Summary: This method handles the Donation Manage button click event and either navigates
        ///          to the Donation Manager page or logs the current user out depending on the button state.
        /// Last updated by:
        /// Last updated: 
        /// Changes:Initial Creation.
        
    /// </summary>
        private void mnuDonation_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new pgManageDonations(this));
        }
        ///<summary>
        /// Creator: Yahya Halim
        /// Created: 01/29/2026
        /// Summary: This method handles the Ban User Manage button click event and checks if the user
        ///          is an admin before navigating to the ban management page.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/14/2026
        /// Changes: Fixed NullReferenceException and added proper authentication checks.
        
    /// </summary>
        private void mnuBan_Click(object sender, RoutedEventArgs e)
        {
            // Check if user is logged in
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access ban management features.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Check if user has Admin role
            if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "Access Denied. Admin role required to manage bans.",
                    "Authorization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            // Navigate to ban management page
            FeatureFrame.Navigate(new pgManageBans(this));
        }

        private void RequireLoginThenNavigate(Func<Page> pageFactory)
        {
            if (_accessToken == null)
            {
                FeatureFrame.Navigate(new LoginPage(this));
            }
            else
            {
                FeatureFrame.Navigate(pageFactory());
            }
        }

        private void mnuAdminPanelPage_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new AdminPanelPage(_accessToken));
        }

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method handles the login button click event and either navigates
        ///          to the login page or logs the current user out depending on the button state.
        /// Last updated by:
        /// Last updated: 
        /// Changes: btnLogin_Click Initial Creation.
        
    /// </summary>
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
        /// Changes: Clearing navigation history and removing options of go back
        
    /// </summary>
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

            // Remove all back/forward entries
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
        /// Last updated by: Edward McKeown

        /// Last updated: 03/29/2026
        /// Changes: Removed errant ClassProvidersHubPage navigation and unused Frame
        ///          instantiation that Abe placed inside this handler by mistake.
        /// </summary>

        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        
    /// </summary>

        private void btnProviders_Click(object sender, RoutedEventArgs e)
        {
            // Check if user is logged in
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

            /// <summary>
            /// <Summary>
            /// Creator: Abraham Kidane
            /// Created: 02/08/2026
            /// Summary: Handles the Providers button click by creating a navigation frame, hiding navigation UI, navigating to the ClassProvidersHubPage, and displaying it in the FeatureContentArea.
            /// Last Updated By: Abraham Kidane
            /// Last Updated: 02/12/2026
            /// What Was Changed: Made the method more concise by directly using the existing FeatureFrame for navigation instead of creating a new Frame

            
    /// </summary>

            Frame frame = new Frame();
            // Navigate in the visible frame (NOT a new Frame)
            FeatureFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
            FeatureFrame.Navigate(new ClassProvidersHubPage());

        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the Create Provider menu item click event, checks if the user
        ///          is authenticated, sets the current user ID on the create page, and navigates
        ///          to the ManageServiceProviderPage in CREATE mode.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuCreateProvider_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create a provider account.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Navigate to Manage page in CREATE mode
            var createPage = new ManageServiceProviderPage();
            createPage.CurrentUserId = _accessToken.UserID; // Set the user ID via property
            FeatureFrame.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: This method handles the View All Providers menu item click event, checks if the user
        ///          is authenticated, and navigates to the ViewAllServiceProvidersPage to display the
        ///          complete list of service providers.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuViewAllProviders_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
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
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuUpdateProvider_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to update providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Navigate to View All page where they can select a provider to update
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
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuDeactivateProvider_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to deactivate providers.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Navigate to View All page where they can select a provider to deactivate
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
        
    /// </summary>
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
        /// Last updated by:
        /// Last updated: 
        /// Changes: 
        
    /// </summary>
        private void mnuVehicles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("You must be logged in to view vehicles!", "Access denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            var vehiclePage = new VehicleListPage(new VehicleManager(), _accessToken);
            this.FeatureFrame.Navigate(vehiclePage);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/10/2026
        /// Summary: Navigates to the AddEditUserAccount page to let the user sign up     
        /// Last updated by: Celeste Brammer
        /// Last updated: 2/10/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuAddAccount_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new AddEditUserAccount(this));
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 2/11/2026
        /// Summary: Takes the user to their account settings
        /// Last updated by: Celeste Brammer
        /// Last updated: 2/11/2026
        /// Changes: Takes user directly to editing their account
        
    /// </summary>
        private void mnuEditAccount_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("You must be logged in to edit an account");
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new AddEditUserAccount(this, _accessToken));
            }
        }

        private void mnuServiceAreaList_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new ViewListOfServiceAreasPage(_accessToken));
        }

        private void mnuCreateServiceArea_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || !_accessToken.Roles.Contains("Admin"))
            {
                // go away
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
        /// exists only to allow navigation until it can be properly wired up.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/11/2026
        /// Changes: Added navigation to login page if user is not logged in.
        
    /// </summary>
        private void mnuCreateMeeting_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show("Login to create a meeting");
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new CreateOrEditMeetingPage(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/10/2026
        /// Summary: Sends the user to a view meeting detail page.
        /// exists only to allow navigation until it can be properly wired up.
        ///Last updated by: Lawson Brandenburg
        /// Last updated: 02/11/2026
        /// Changes: Added navigation to login page if user is not logged in.
        
    /// </summary>
        private void mnuViewMeetingDetail_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please login to view meeting details.");
                FeatureFrame.Navigate(new LoginPage(this));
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
        /// Summary: This method navigates to the View All Courses page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-13
        /// What Was Changed: Added to cloned project
        
    /// </summary>
        private void mnuViewAllCourses_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view all courses.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            //// pass the user ID into view all courses
            FeatureFrame.Navigate(new ViewAllCourses(_accessToken.UserID));
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: This method navigates to the Add A Course page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-13
        /// What Was Changed: Added to cloned project
		
    /// </summary>
        private void mnuAddACourse_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to add a new course.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            FeatureFrame.Navigate(new AddACourse(_accessToken.UserID));
        }


        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 02/08/2026
        /// Summary: Event Listeiner for Announcement Navigation Double Click
        /// Last Updated By: Robert Biggart
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void btnAnnouncementNavigation_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Edit Announcment Mock

            // Real Database ID (Delete before shipping)
            // 466-03bfa9043698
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
            // Update Announcment Test
            FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager, existingAnnouncement));


        }


        ///<summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-13
        /// Summary: Temporary Location for View Perishable Locations
        /// Last updated by: Hunter Jordan
        /// Last updated: 2026-02-13
        /// Changes: Initial Creation
        
    /// </summary>
        private void mnuPreishableLocation_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view storage locations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ViewPerishableLocations(_accessToken));
            }
        }

        ///<summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-13
        /// Summary: Temporary Location for View Item Locations
        /// Last updated by: Hunter Jordan
        /// Last updated: 2026-02-13
        /// Changes: Initial Creation
        
    /// </summary>
        private void mnuItemLocation_Checked(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view storage locations.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ViewItemLocations(_accessToken));
            }
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Click event that redirects the user to the sponsors page if the user is logged in.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: Ported over to the new clone.
        
    /// </summary>
        private void mnuViewSponsors_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view sponsors.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new SponsorPage());
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/06/2026
        /// Summary: Handles the Manage Donation Drives menu item click. Verifies the
        ///          user is authenticated and has the correct Role (Sponsor Relations).
        /// Last Updated: 03/06/2026
        
    /// </summary>
        private void mnuManageDonationDrives_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to manage donation drives.");
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            // Actor check: Sponsor Relations or Admin
            if (!_accessToken.Roles.Contains("Sponsor Relations") && !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show("Access Denied. Sponsor Relations role required.", "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            FeatureFrame.Navigate(new pgManageDonationDrives(this));
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Navigates to a page where you can view a list of meetings
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        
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
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new MeetingList(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Navigates to the Donation Approval page for authorized managers.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void mnuDonationApproval_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to manage donations.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            if (!_accessToken.Roles.Contains("Manager") && !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show("You do not have permission to approve donations.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            FeatureFrame.Navigate(new pgDonationApproval(this));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/13/2026
        /// Summary: This method handles the checks if the user
        ///          is authenticated, and navigates to the SelectUsersAdminPage where the admin
        ///          can select a User to view details.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuSelectUsersAdminPage_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to Select Users Admin Page.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new SelectUsersAdminPage());
            }
        }

        private void mnuAccountRecovery_Click(object sender, RoutedEventArgs e)
        {
            ModalHost.Content = new AccountRecoveryControl(new PasswordResetTokenManager());
            ModalHost.Visibility = Visibility.Visible;
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/19/2026
        /// Summary: Handles the Requests_Click event. Verifies the user is authenticated and,
        ///          if logged in, navigates to the ViewAllRequestsRecipientPage to display the
        ///          logged-in user's requests. If not authenticated, shows a message and redirects
        ///          the user to the LoginPage.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/19/2026
        /// What Was Changed: Initial Creation (wired up navigation to "My Requests" page).
        
    /// </summary>

        private void mnuViewMyRequests_Click(object sender, RoutedEventArgs e)
		{
        if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your requests.");
                return;
            }
            else
            {
                FeatureFrame.Navigate(new SelectUsersAdminPage());
            }
		}
		private void mnuViewUsersDetails_Click(object sender, RoutedEventArgs e)

        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "You need to be logged in to access this page");
                return;
            }
            else if (!_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You need to have Admin privileges to access this page");
                return;
            }
            else
            {
                FeatureFrame.Navigate(new SelectUsersAdminPage());
            }

        }

        private void mnuModifySystemRoles_Click(object sender, RoutedEventArgs e)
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
                FeatureFrame.Navigate(new ModifySystemRoles());
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/17/2026
        /// Summary: This method handles the Events menu click event. It verifies that the user
        ///          is logged in by checking the access token and navigates to the EventsPage
        ///          if authorized. If the user is not logged in, an access denied message is displayed.
        /// Last updated by:
        /// Last updated:
        /// Changes: mnuEvents_Click Initial Creation.
        
    /// </summary>
        private void mnuEvents_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("You must be logged in to view events.", "Access Denied",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Navigate the Frame to EventsPage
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
        /// Summary: Handles click event for accessing the inventory view
        /// Last updated by: Asle Hagen
        /// Last updated: 02/20/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuViewInventory_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to View Inventory.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ViewInventory());
            }
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates the application back to the Home page by using the shared
        ///          FeatureFrame, hiding the navigation UI, and loading the HomePage.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/12/2026
        /// What Was Changed: added a helper method to navigate back to the home page and used it in the return button click .
        /// </Summary>
        
    /// </summary>
        public void NavigateToHome()
        {
            FeatureFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
            FeatureFrame.Navigate(new HomePage());   // or your real first page
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/17/2026
        /// Summary: Handles the File menu click for the Class Providers Hub feature.
        ///          This method verifies user authentication and navigates to the
        ///          ClassProvidersHubPage using the shared FeatureFrame for testing
        ///          and feature access as required by project guidelines.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/17/2026
        /// What Was Changed: Added authentication check and navigation logic for the
        ///                   Class Providers Hub feature accessible from the File menu.
        /// </Summary>
        
    /// </summary>
        private void mnuClassProvidersHub_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to access the Class Providers Hub.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            
            FeatureFrame.Navigate(new ClassProvidersHubPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/16/2026
        /// Summary: Handles the Walk-in Period List menu click event.
        ///          Checks authentication, looks up the user's provider profile,
        ///          and navigates to the WalkInPeriodListPage for CRS-SP-14 / CRS-SP-15.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/16/2026
        /// What Was Changed: Initial Creation.
        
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
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Look up the user's provider ID from ServiceProvider table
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

                // If user has one provider, go directly; if multiple, use the first (or let them choose)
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
        /// Last Updated: 02/16/2026
        /// What Was Changed: Initial Creation.
        
    /// </summary>
        private void mnuManageWalkInPeriodPage_Click(object sender, RoutedEventArgs e)
        {
            if (Object.Equals(_accessToken, null))
            {
                MessageBox.Show(
                    "Please log in to view walk-in periods.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            // Look up the user's provider ID from ServiceProvider table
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

                // If user has one provider, go directly; if multiple, use the first (or let them choose)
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
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        
    /// </summary>
        private void mnuManageWasteLogs_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to add a new course.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            FeatureFrame.Navigate(new ManageWasteLogPage());
        }

        ///<summary>
        /// Creator: Edward Mkeown, Caspian Wilson
        /// Created: 02/12/2026
        /// Summary: This method checks to see if you are logged in first
        /// then it will direct you to the Receiving Record list if you have proper credentials.
        /// Last updated by: Caspian Wilson
        /// Last updated: 
        /// Changes: LogOut Initial Creation.
        
    /// </summary>
        private void mnuViewReceivingRecordList_Click(object sender, RoutedEventArgs e)
        {
            /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 02/12/2026
            if (_accessToken == null)
            {
                MessageBox.Show("Login required to view ",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            MessageBox.Show(
                "Authentication Validated",
                "Receiving Record List Access Permitted",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            FeatureFrame.Navigate(new ReceivingRecordList(_accessToken));
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Navigates to the AcceptedDonationList page to view items
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial Creation.
        
    /// </summary>
        private void mnuAcceptedDonationList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view items.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new AcceptedDonationList(_accessToken));
            }
        }
		
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Handles the Create Donation Request menu item click. Verifies the
        ///          user is authenticated and navigates to the
        ///          CreateDonationRequestPage passing the logged-in user's access token.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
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
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
				FeatureFrame.Navigate(new CreateDonationRequestPage(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Handles the View Request Status menu item click. Verifies the
        ///          user is authenticated and navigates to the ViewRequestStatus page.
        /// Last Updated: 03/05/2026
        
    /// </summary>
        private void mnuViewRequestStatus_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your request status.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }

            FeatureFrame.Navigate(new pgViewRequestStatus(_accessToken));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/18/2026
        /// Summary: Hides and disables all navigation, menus, and sidebar controls
        ///          when a banned user is logged in.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void ShowBannedUserMode()
        {
            _isBannedMode = true;
            mainMenu.Visibility = Visibility.Collapsed;
            headerGrid.Visibility = Visibility.Collapsed;
            navBar.Visibility = Visibility.Collapsed;
            sidebarBorder.Visibility = Visibility.Collapsed;

            // Adjust layout to give full space to FeatureFrame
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
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void ResetUIMode()
        {
            _isBannedMode = false;
            mainMenu.Visibility = Visibility.Visible;
            headerGrid.Visibility = Visibility.Visible;
            navBar.Visibility = Visibility.Visible;
            sidebarBorder.Visibility = Visibility.Visible;

            // Restore layout sizes
            menuRow.Height = new GridLength(25);
            headerRow.Height = new GridLength(70);
            navRow.Height = new GridLength(65);
            sidebarColumn.Width = new GridLength(250);
            tabsetRow.Height = new GridLength(45);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/04/2026
        /// Summary: Navigates to the CreateReferral page
        /// Last updated by: Celeste Brammer
        /// Last updated: 03/04/2026
        /// Changes: Initial Creation.
        /// </summary
        private void mnuCreateReferral_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to create a referral",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
			}
            else
            {
                FeatureFrame.Navigate(new CreateReferralRecord(_accessToken));
            }
		}
        /// <summary>
        /// Creator: Mohmed Ahmed 
        /// Created: 03/03/2026
        /// Summary: This method handles the Shipments menu click Shipment. It verifies that the user
        ///          is logged in by checking the access token and navigates to the ShipmentPage
        ///          if authorized. If the user is not logged in, an access denied message is displayed.
        /// Last updated by:
        /// Last updated:
        /// Changes: mnuShipment_Click Initial Creation.
        
    /// </summary>
        private void mnuShipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("You must be logged in to view Shipments.", "Access Denied",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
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

        private void mnuViewAllProviderRestrictions_Click(object sender, RoutedEventArgs e)
        {
            string providerID = null;
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to see the View all provider restrictions page.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            else
            {
                FeatureFrame.Navigate(new ViewAllProviderRestrictions(_accessToken));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles the Donation Requirements menu item click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
        
    /// </summary>
        private void mnuDonationRequirements_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to the Donation Requirements page
                FeatureFrame.Navigate(new DonationRequirementsPage(this));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening donation requirements: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
    }
}

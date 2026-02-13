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
using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private IUserManager _userManager;
        internal UserVM _accessToken = null;
        public MainWindow()
        {
            _userManager = new UserManager();
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LogOut();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void mnuChangePassword_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuPrivacyPolicy_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuAbout_Click(object sender, RoutedEventArgs e)
        {

        }

        private void mnuDonation_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {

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
        /// Last updated by:
        /// Last updated: 
        /// Changes: LogOut Initial Creation.
        /// </summary>
        public void LogOut()
        {
            _accessToken = null;
            btnLogin.Content = "Log In";
            btnLogin.IsDefault = true;
            statMessage.Content = "Welcome. Please Sign in to continue.";
            FeatureFrame.Navigate(new HomePage());
        }
       
        private void btnForClients_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnServices_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDonate_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnHelp_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnProviders_Click(object sender, RoutedEventArgs e)
        {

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

        private void mnuContactUs_Click(object sender, RoutedEventArgs e)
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
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method configures the user interface based on the authenticated user's roles
        ///          and displays a personalized welcome message.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SetUpUI Initial Creation.
        /// </summary>
        private void SetUpUI()
        {
            btnLogin.Content = "Log Out";

            if (_accessToken == null || _accessToken.Roles == null || _accessToken.Roles.Count == 0)
            {
                statMessage.Content = "No roles assigned.";
                return;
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
            statMessage.Content = "Hi, " + _accessToken.GivenName + "." + " You are signed in as: " + roleList + ".";
        }

        ///<summary>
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
                return;
            }

            var vehiclePage = new VehicleListPage(new VehicleManager(), _accessToken);
            this.FeatureFrame.Navigate(vehiclePage);
        }
    }
}
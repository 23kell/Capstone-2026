using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/29/2026
    /// Summary: This class represents the login page of the application and 
    ///          handles user authentication.
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 03/03/2026
    /// Changes: Updated page to add a list of restrictions to _accessToken.
    /// </summary>
    public partial class LoginPage : Page
    {
        private IUserManager _userManager;

        private IProviderRestrictionManager _providerRestrictionManager;
        private UserVM _accessToken = null;
        private MainWindow _parent = null;
        public LoginPage(MainWindow parent)
        {
            _parent = parent;
            _userManager = new UserManager();
            _providerRestrictionManager = new ProviderRestrictionManager();
            InitializeComponent();
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method handles the login button click event and 
        ///          attempts to authenticate the user.
        ///          When valid credentials are provided, navigates to HomePage
        ///          with the authenticated UserVM so the dashboard displays
        ///          personalized content.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/03/2026
        /// Changes: Changed _accessToken so that it would get a list of restrictions to follow it.
        /// </summary>
        private void btnConfirmLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text;
            string password = pwdPassword.Password;

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email cannot be empty.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password cannot be empty.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                pwdPassword.Focus();
                return;
            }

            try
            {
                _accessToken = _userManager.LoginUser(email, password);

                if (_accessToken != null)
                {
                    _parent._accessToken = _accessToken;
                    _accessToken.Restrictions = _providerRestrictionManager.GetAllProviderRestrictionsByUserID(_accessToken.UserID);

                    if (_accessToken.Roles.Contains("Banned"))
                    {
                        try
                        {
                            var banManager = new BanManager();
                            var restrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
                            _parent.ShowBannedUserMode();
                            NavigationService?.Navigate(new BannedUserPage(_parent, restrictions));
                        }
                        catch (Exception)
                        {
                            // If restriction details fail to load, proceed to banned page with empty list
                            _parent.ShowBannedUserMode();
                            NavigationService?.Navigate(new BannedUserPage(_parent, new List<RestrictedUser>()));
                        }
                    }
                    else
                    {
                        // Navigate to HomePage with the authenticated user
                        NavigationService?.Navigate(new HomePage(_accessToken));
                    }
                }
                else
                {
                    MessageBox.Show("Bad Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        ///<summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: This method handles the KeyDown event for email and password fields.
        ///          When the Enter key is pressed, it triggers the login process.
        /// Last updated by:Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Input_KeyDown Initial Creation.
        /// </summary>
        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if Enter key was pressed
            if (e.Key == Key.Enter)
            {
                // Trigger the login button click
                btnConfirmLogin_Click(sender, new RoutedEventArgs());

                // Mark the event as handled to prevent default behavior
                e.Handled = true;
            }
        }

        private void forgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ModalHost.Content = new AccountRecoveryControl(new PasswordResetTokenManager());
            ModalHost.Visibility = Visibility.Visible;
        }
    }
}

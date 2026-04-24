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
    /// Last updated by: Edward McKeown
    /// Last updated: 03/07/2026
    /// Changes: Merged Lawson's restriction loading (_providerRestrictionManager,
    ///          _accessToken.Restrictions) and forgotPassword_Click with
    ///          Edward's redirect-after-login (pending navigation) logic.
    ///</summary>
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
        /// Summary: Handles the login button click. Validates input, authenticates the user,
        ///          loads provider restrictions onto the token, then follows one of three paths:
        ///          (1) Banned user  — show banned mode and navigate to BannedUserPage.
        ///          (2) Pending navigation exists — clear it and navigate to the stored destination.
        ///          (3) Normal login — navigate to HomePage.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/07/2026
        /// Changes: Added _providerRestrictionManager restriction loading (Lawson 03/03/2026).
        ///          Retained redirect-after-login pending navigation path (Edward 03/05/2026).
        ///</summary>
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

                    // Load provider restrictions onto the token so downstream pages can use them
                    _accessToken.Restrictions = _providerRestrictionManager
                        .GetAllProviderRestrictionsByUserID(_accessToken.UserID);

                    // PATH 1 — Banned user: blocked from the app entirely.
                    //           Pending navigation is intentionally skipped.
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
                            // If restriction details fail to load, navigate with an empty list
                            _parent.ShowBannedUserMode();
                            NavigationService?.Navigate(new BannedUserPage(_parent, new List<RestrictedUser>()));
                        }
                        return;
                    }

                    // PATH 2 — A page was requested before the user was logged in.
                    //           Clear the pending factory and navigate to that destination.
                    if (_parent._pendingNavigation != null)
                    {
                        Func<Page> pendingNav = _parent._pendingNavigation;
                        _parent._pendingNavigation = null;  // clear before invoking
                        Page destination = pendingNav.Invoke();
                        NavigationService?.Navigate(destination);
                        return;
                    }

                    // PATH 3 — Normal login with no pending destination.
                    NavigationService?.Navigate(new HomePage(_accessToken));
                }
                else
                {
                    MessageBox.Show("Bad Username or Password.", "Login Failed",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message,
                    "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        ///<summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Handles the KeyDown event for the email and password fields.
        ///          Pressing Enter triggers the login process.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        ///</summary>
        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnConfirmLogin_Click(sender, new RoutedEventArgs());
                e.Handled = true;
            }
        }

        ///<summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Handles the Sign Up hyperlink click. Navigates to the
        ///          AddEditUserAccount page in create mode (no access token),
        ///          allowing a new user to register for an account.
        /// Last updated by: Edward McKeown
        /// Last updated: 04/08/2026
        /// Changes: Initial Creation.
        ///</summary>
        private void lnkSignUp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddEditUserAccount(_parent));
        }

        ///<summary>
        /// Creator: Edward McKeown
        /// Created: 03/05/2026
        /// Summary: Opens the account recovery modal in the parent MainWindow,
        ///          allowing the user to reset their password without leaving the login page.
        /// Last updated by: Edward McKeown
        /// Last updated: 03/05/2026
        /// What Was Changed: Updated PasswordResetTokenManager construction to read SMTP
        ///                   credentials from App.config via System.Configuration.ConfigurationManager
        ///                   in the WPF presentation layer rather than relying on the manager
        ///                   to read App.config directly. Resolves namespace collision between
        ///                   System.Configuration.ConfigurationManager and
        ///                   Microsoft.Extensions.Configuration.ConfigurationManager in LogicLayer.
        /// </summary>
        private void forgotPassword_Click(object sender, RoutedEventArgs e)
        {
            var manager = new PasswordResetTokenManager(
                fromEmail: System.Configuration.ConfigurationManager.AppSettings["EmailSettings:FromEmail"],
                smtpPassword: System.Configuration.ConfigurationManager.AppSettings["EmailSettings:SmtpPassword"],
                smtpHost: System.Configuration.ConfigurationManager.AppSettings["EmailSettings:SmtpHost"],
                smtpPort: System.Configuration.ConfigurationManager.AppSettings["EmailSettings:SmtpPort"]
            );
            _parent.ModalHost.Content = new AccountRecoveryControl(manager);
            _parent.ModalHost.Visibility = Visibility.Visible;
        }
    }
}
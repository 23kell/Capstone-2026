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

namespace WpfPresentation
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/29/2026
    /// Summary: This class represents the login page of the application and 
    ///          handles user authentication.
    /// Last updated by:
    /// Last updated: 
    /// Changes: LoginPage Initial Creation.
    /// </summary>
    public partial class LoginPage : Page
    {
        private IUserManager _userManager;
        private UserVM _accessToken = null;
        private MainWindow _parent = null;
        public LoginPage(MainWindow parent)
        {
            _parent = parent;
            _userManager = new UserManager();   
            InitializeComponent();
        }
        //<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method handles the login button click event and 
        ///          attempts to authenticate the user.
        /// when valid credentials are provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: btnConfirmLogin_Click Initial Creation.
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
                    MessageBox.Show("Login successful");

                    // Navigate to HomePage 
                    NavigationService?.Navigate(new HomePage());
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
    }
}

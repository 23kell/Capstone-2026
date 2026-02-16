using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 02/10/2026
    /// Summary: WPF Page for a user to change their password
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 02/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ChangePassword : Page
    {

        private UserVM _accessToken;
        private IUserManager _userManager;

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Constructor for change password window, user must be logged in to access,
        ///          must pass in an IUserManager
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ChangePassword(UserVM accessToken, IUserManager userManager)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _userManager = userManager;

        }
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Attempts to change a users password as long as
        ///          the data entered is valid
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Clearing any old errors
            lblCurrentPasswordError.Content = "";
            lblNewPasswordError.Content = "";
            lblRetypePasswordError.Content = "";

            string oldPassword = pwdCurrentPassword.Password.Trim();
            string newPassword = pwdNewPassword.Password.Trim();
            string retypePassword = pwdRetypePassword.Password.Trim();
            // Seeing if any of the inputs are empty
            if(oldPassword == "")
            {
                lblCurrentPasswordError.Content = "Must enter current password.";
                pwdCurrentPassword.Focus();
            } else if(newPassword == "")
            {
                lblNewPasswordError.Content = "Must enter new password.";
                pwdNewPassword.Focus();
            } else if(retypePassword == "")
            {
                lblRetypePasswordError.Content = "Must retype new password";
                pwdRetypePassword.Focus();
            } else
            {
                // Checking to see if the current password is correct for the logged in user
                if (_userManager.AuthenticateUser(_accessToken.Email, oldPassword))
                {
                    // Seeing if the new and retyped passwords match
                    if (newPassword == retypePassword)
                    {
                        // Source - https://stackoverflow.com/a/21456918
                        // Posted by Srinivas, modified by community. See post 'Timeline' for change history
                        // Retrieved 2026-01-29, License - CC BY-SA 4.0
                        // Regex for seeing if password has at least - 
                        // one uppercase, one lowercase, one number, one special character, and 8 characters long
                        string passwordRegex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";

                        // Seeing if the new password fits the requirements
                        if (Regex.IsMatch(newPassword, passwordRegex))
                        {
                            _userManager.ResetPassword(_accessToken.UserID, oldPassword, newPassword);
                            MessageBox.Show("Password reset!");
                            NavigationService.GoBack();
                        }
                        else
                        {
                            lblNewPasswordError.Content = "Password does not meet minimum requirements.";
                            pwdNewPassword.Clear();
                            pwdNewPassword.Focus();
                        }
                    }
                    else
                    {
                        lblRetypePasswordError.Content = "New and retyped passwords are not the same.";
                        pwdRetypePassword.Clear();
                        pwdNewPassword.Focus();
                    }
                }
                else
                {
                    lblCurrentPasswordError.Content = "Incorrect password.";
                    pwdCurrentPassword.Focus();
                }
            }
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Attempts to return to the previous page
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}

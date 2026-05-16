using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/27/2026
    /// Summary: for a user to reset their password via OTP email verification
    /// Last Updated By: Former Team Member
    /// Last Updated: 02/27/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ChangePasswordOTP : Page
    {
        private UserVM _accessToken;
        private IPasswordResetTokenManager _passwordResetTokenManager;

        public ChangePasswordOTP(UserVM accessToken, IPasswordResetTokenManager passwordResetTokenManager)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _passwordResetTokenManager = passwordResetTokenManager;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            lblNewPasswordError.Content = "";
            lblRetypePasswordError.Content = "";

            string newPassword = pwdNewPassword.Password.Trim();
            string retypePassword = pwdRetypePassword.Password.Trim();

            if (newPassword == "")
            {
                lblNewPasswordError.Content = "Must enter new password.";
                pwdNewPassword.Focus();
                return;
            }

            if (retypePassword == "")
            {
                lblRetypePasswordError.Content = "Must retype new password.";
                pwdRetypePassword.Focus();
                return;
            }

            if (newPassword != retypePassword)
            {
                lblRetypePasswordError.Content = "New and retyped passwords are not the same.";
                pwdRetypePassword.Clear();
                pwdNewPassword.Focus();
                return;
            }

            // source - https://stackoverflow.com/a/21456918
            string passwordRegex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";

            if (!Regex.IsMatch(newPassword, passwordRegex))
            {
                lblNewPasswordError.Content = "Password does not meet minimum requirements.";
                pwdNewPassword.Clear();
                pwdNewPassword.Focus();
                return;
            }

            try
            {
                bool success = _passwordResetTokenManager.ResetUserPasswordViaEmail(_accessToken.UserID, newPassword);

                if (success)
                {
                    MessageBox.Show(
                        "Password reset successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to reset password. Please try again.",
                        "Operation Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while resetting the password:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
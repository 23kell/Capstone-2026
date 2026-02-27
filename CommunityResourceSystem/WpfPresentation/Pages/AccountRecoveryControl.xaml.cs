using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;      // AccountRecovery 
using System.Net.Mail;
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
using LogicLayerInterfaces; // AccountRecovery
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for AccountRecoveryControl.xaml
    /// </summary>
    public partial class AccountRecoveryControl : UserControl
    {
        IPasswordResetTokenManager _passwordResetTokenManager;

        public AccountRecoveryControl(IPasswordResetTokenManager passwordResetTokenManager)
        {
            InitializeComponent();
            _passwordResetTokenManager = passwordResetTokenManager;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ((ContentControl)Parent).Visibility = Visibility.Collapsed;
        }



        private void SendRecovery_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter an email address.");
                return;
            }

            // get the email from txtbox
            string email = txtEmail.Text.Trim();

            //
            try
            {
                bool sent = _passwordResetTokenManager.SendOTP(email);

                if (sent)
                {
                    pnlEmail.Visibility = Visibility.Collapsed;
                    pnlOTP.Visibility = Visibility.Visible;

                    MessageBox.Show(
                        "Recovery email sent successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Failed to send recovery email. Please check the address and try again.",
                        "Operation Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while sending the recovery email:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ConfirmOTP_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOTP.Text))
            {
                MessageBox.Show("Please enter your recovery code.");
                txtOTP.Focus();
                return;
            }

            string email = txtEmail.Text.Trim();
            string otpCode = txtOTP.Text.Trim();

            try
            {
                UserVM userVM = _passwordResetTokenManager.VerifyOTP(email, otpCode);

                if (userVM != null)
                {
                    ((ContentControl)Parent).Visibility = Visibility.Collapsed;
                    var parentWindow = Window.GetWindow(this) as MainWindow;
                    if (parentWindow != null)
                    {
                        parentWindow.FeatureFrame.Navigate(new ChangePasswordOTP(userVM, new PasswordResetTokenManager()));

                    }
                }
                else
                {
                    MessageBox.Show(
                        "Invalid or expired code. Please try again.",
                        "Invalid Code",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while verifying the code:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
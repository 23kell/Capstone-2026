using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/27/2026
    /// Summary: Code-behind for the Account Recovery modal in the WPF application (CMW-SYS-05).
    ///          Presents a two-panel flow: email entry (pnlEmail) then OTP verification (pnlOTP).
    ///          If the manager cannot send an email (SMTP unconfigured or delivery failed),
    ///          the fallback OTP is read from IPasswordResetTokenManager.LastFallbackOtp and
    ///          displayed in a message box so the feature still works on any machine.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Fixed duplicate else-block syntax error. Added fallback OTP display
    ///                   via IPasswordResetTokenManager.LastFallbackOtp so the feature works
    ///                   when SMTP credentials are not configured.
    /// </summary>
    public partial class AccountRecoveryControl : UserControl
    {
        private readonly IPasswordResetTokenManager _passwordResetTokenManager;

        public AccountRecoveryControl(IPasswordResetTokenManager passwordResetTokenManager)
        {
            InitializeComponent();
            _passwordResetTokenManager = passwordResetTokenManager;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Collapses the modal when the user clicks Cancel.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes.
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ((ContentControl)Parent).Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Handles the Send Recovery Code button click.
        ///          Calls IPasswordResetTokenManager.SendOTP with the entered email.
        ///
        ///          TWO OUTCOMES:
        ///            EMAIL SENT     → hide pnlEmail, show pnlOTP, confirm with MessageBox.
        ///            EMAIL NOT SENT → hide pnlEmail, show pnlOTP, display OTP code directly
        ///                             in a MessageBox (fallback for unconfigured / demo env).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Fixed duplicate else-block syntax error. Added fallback OTP display.
        /// </summary>
        private void SendRecovery_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Please enter an email address.",
                    "Input Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string email = txtEmail.Text.Trim();

            try
            {
                bool emailSent = _passwordResetTokenManager.SendOTP(email);

                // Always advance to the OTP entry panel — the code is in the DB regardless
                pnlEmail.Visibility = Visibility.Collapsed;
                pnlOTP.Visibility = Visibility.Visible;

                if (emailSent)
                {
                    MessageBox.Show(
                        $"A recovery code has been sent to {email}.\n\nCheck your inbox and enter the code below.",
                        "Recovery Email Sent",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    // SMTP not configured or delivery failed — show the code directly
                    string fallbackOtp = _passwordResetTokenManager.LastFallbackOtp;

                    string message = string.IsNullOrWhiteSpace(fallbackOtp)
                        ? "Email could not be sent and no fallback code is available.\n\n" +
                          "Please ask your administrator to configure SMTP settings."
                        : $"Email delivery is not configured for this environment.\n\n" +
                          $"Your recovery code is:\n\n" +
                          $"        {fallbackOtp}\n\n" +
                          "Copy this code and enter it in the field below.";

                    MessageBox.Show(
                        message,
                        "Recovery Code (Demo Mode)",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while generating your recovery code:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Handles the Verify Code button click. Calls VerifyOTP with the
        ///          email and entered code. On success, closes the modal and navigates
        ///          to ChangePasswordOTP. On failure, shows an error.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes — doc header updated.
        /// </summary>
        private void ConfirmOTP_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOTP.Text))
            {
                MessageBox.Show(
                    "Please enter your recovery code.",
                    "Input Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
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
                        parentWindow.FeatureFrame.Navigate(
                            new ChangePasswordOTP(userVM, new PasswordResetTokenManager()));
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
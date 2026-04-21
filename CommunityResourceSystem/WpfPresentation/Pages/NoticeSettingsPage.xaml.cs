using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/14/2026
    /// Summary: Code-behind for NoticeSettingsPage that loads the current user's notice preference and lets the user turn notices on or off.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/14/2026
    /// What Was Changed: Removed return navigation logic and updated status text to clearly show ON/OFF.
    /// </summary>
    public partial class NoticeSettingsPage : Page
    {
        private readonly INoticeManager _noticeManager;
        private readonly UserVM _accessToken;

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Initializes the notice settings page, creates the notice manager, and stores the current user's access token.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added constructor documentation.
        /// </summary>
        public NoticeSettingsPage(UserVM accessToken)
        {
            InitializeComponent();
            _noticeManager = new NoticeManager();
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Event handler that runs when the page loads and displays the user's current notice setting.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadNoticeStatus();
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the current user's ID from the access token and shows a message if the user is not logged in.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private string GetCurrentUserId()
        {
            if (_accessToken == null || string.IsNullOrWhiteSpace(_accessToken.UserID))
            {
                MessageBox.Show(
                    "Please log in before changing notice settings.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return null;
            }

            return _accessToken.UserID;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Loads the current notice preference for the logged-in user and updates the status text on the page.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void LoadNoticeStatus()
        {
            try
            {
                string userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(userId))
                {
                    return;
                }

                bool enabled = _noticeManager.GetNotificationStatus(userId);

                txtCurrentStatus.Text = enabled
                    ? "Current Setting: Notices are ON"
                    : "Current Setting: Notices are OFF";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading notice settings.\n" + ex.Message,
                    "Notice Preferences",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Turns notices on for the current user by calling the shared update method with a true value.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            UpdateNoticeStatus(true);
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Turns notices off for the current user by calling the shared update method with a false value.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            UpdateNoticeStatus(false);
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Updates the current user's notice preference, refreshes the displayed status text, and shows the result message.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void UpdateNoticeStatus(bool enabled)
        {
            try
            {
                string userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(userId))
                {
                    return;
                }

                int rowsAffected = _noticeManager.UpdateNotificationStatus(userId, enabled);

                if (rowsAffected > 0)
                {
                    txtCurrentStatus.Text = enabled
                        ? "Current Setting: Notices are ON"
                        : "Current Setting: Notices are OFF";

                    MessageBox.Show(
                        enabled ? "Notices turned ON." : "Notices turned OFF.",
                        "Notice Preferences",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Notice setting was not updated.",
                        "Notice Preferences",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while updating notice settings.\n" + ex.Message,
                    "Notice Preferences",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
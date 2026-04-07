using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/02/2026
    /// Summary: Code-behind for ViewNoticesPage. Loads and displays active notices for administrators.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Removed direct DataAccessLayer usage from the presentation layer and updated the page to use NoticeManager only.
    /// </Summary>
    /// </summary>
    public partial class ViewNoticesPage : Page
    {
        private UserVM _accessToken;
        private INoticeManager _noticeManager;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Initializes the View Notices page for an authenticated admin user.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Removed direct accessor creation from the presentation layer.
        /// </Summary>
        /// </summary>
        public ViewNoticesPage(UserVM accessToken)
        {
            try
            {
                InitializeComponent();

                _accessToken = accessToken;
                _noticeManager = new NoticeManager();

                cboTargetType.SelectedIndex = 0;

                LoadNotices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the View Notices page.\n" + ex.Message,
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadNotices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while refreshing notices.\n" + ex.Message,
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Loads the active notices into the data grid using the selected filter values.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added support for refreshing the grid after notice actions.
        /// </Summary>
        /// </summary>
        private void LoadNotices()
        {
            if (Object.Equals(_accessToken, null))
            {
                MessageBox.Show(
                    "Please log in to view notifications.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            string targetType = GetSelectedTargetType();
            string targetId = txtTargetId.Text;

            if (string.IsNullOrWhiteSpace(targetId))
            {
                targetId = null;
            }
            else
            {
                targetId = targetId.Trim();
            }

            List<Notice> notices = _noticeManager.GetActiveNotices(targetType, targetId);

            dgNotices.ItemsSource = notices;

            if (Object.Equals(notices, null) || notices.Count == 0)
            {
                MessageBox.Show(
                    "No active notifications were found.",
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Returns the selected target type value from the filter combo box.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private string GetSelectedTargetType()
        {
            ComboBoxItem selected = cboTargetType.SelectedItem as ComboBoxItem;

            if (Object.Equals(selected, null))
            {
                return null;
            }

            string value = selected.Content.ToString();

            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (value == "All")
            {
                return null;
            }

            return value;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Returns the currently selected Notice from the notices grid.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added shared selection logic for details, edit, and deactivate actions.
        /// </Summary>
        /// </summary>
        private Notice GetSelectedNotice()
        {
            Notice selectedNotice = dgNotices.SelectedItem as Notice;

            if (Object.Equals(selectedNotice, null))
            {
                MessageBox.Show(
                    "Please select a notice first.",
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            return selectedNotice;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Navigates to the Notice Details page for the selected notice.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Notice selectedNotice = GetSelectedNotice();

                if (Object.Equals(selectedNotice, null))
                {
                    return;
                }

                this.NavigationService?.Navigate(new NoticeDetailsPage(_accessToken, selectedNotice.NoticeID));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while opening notice details.\n" + ex.Message,
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Navigates to the Edit Notice page for the selected notice.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Notice selectedNotice = GetSelectedNotice();

                if (Object.Equals(selectedNotice, null))
                {
                    return;
                }

                this.NavigationService?.Navigate(new EditNoticePage(_accessToken, selectedNotice.NoticeID));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while opening the edit notice page.\n" + ex.Message,
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Deactivates the selected notice after confirmation and refreshes the notices list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Notice selectedNotice = GetSelectedNotice();

                if (Object.Equals(selectedNotice, null))
                {
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    "Are you sure you want to deactivate the selected notice?",
                    "Deactivate Notice",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                int rowsAffected = _noticeManager.DeactivateNotice(selectedNotice.NoticeID);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "Notice deactivated successfully.",
                        "Deactivate Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadNotices();
                }
                else
                {
                    MessageBox.Show(
                        "Notice was not deactivated.",
                        "Deactivate Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while deactivating the notice.\n" + ex.Message,
                    "Deactivate Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Object.Equals(this.NavigationService, null) == false)
                {
                    if (this.NavigationService.CanGoBack)
                    {
                        this.NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating back.\n" + ex.Message,
                    "View Notices",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/11/2026
    /// Summary: Code-behind for EditNoticePage. Loads an existing notice and saves administrator changes.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Removed direct DataAccessLayer usage from the presentation layer and updated the page to use NoticeManager only.
    /// </Summary>
    /// </summary>
    public partial class EditNoticePage : Page
    {
        private UserVM _accessToken;
        private INoticeManager _noticeManager;
        private Notice _notice;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Initializes the Edit Notice page for the selected notice id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Removed direct accessor creation from the presentation layer.
        /// </Summary>
        /// </summary>
        public EditNoticePage(UserVM accessToken, string noticeId)
        {
            try
            {
                InitializeComponent();

                _accessToken = accessToken;
                _noticeManager = new NoticeManager();
                _notice = _noticeManager.GetNoticeById(noticeId);

                LoadNotice();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the Edit Notice page.\n" + ex.Message,
                    "Edit Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Loads the selected notice values into the edit controls.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/13/2026
        /// What Was Changed: Got rid of starts at and ends at because it breaks my code and is not necesary for my feature.
        /// </Summary>
        /// </summary>
        private void LoadNotice()
        {
            if (Object.Equals(_notice, null))
            {
                MessageBox.Show(
                    "The selected notice could not be found.",
                    "Edit Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            txtNoticeTitle.Text = _notice.Title;

            SplitBody(_notice.Body, out string subheading, out string content);
            txtSubheading.Text = subheading;
            txtContent.Text = content;
            txtTargetId.Text = _notice.TargetID;
            chkActive.IsChecked = _notice.Active;

            SetSelectedTargetType(_notice.TargetType);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Saves administrator changes to the selected notice.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added saving for TargetType, TargetID, StartsAt, and EndsAt and redirected to the refreshed view page after save.
        /// </Summary>
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Object.Equals(_accessToken, null))
                {
                    MessageBox.Show(
                        "Please log in to edit notices.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                if (Object.Equals(_notice, null))
                {
                    MessageBox.Show(
                        "The selected notice could not be found.",
                        "Edit Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                string title = txtNoticeTitle.Text;
                string subheading = txtSubheading.Text;
                string content = txtContent.Text;

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show(
                        "Notice Title is required.",
                        "Edit Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show(
                        "Content is required.",
                        "Edit Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                _notice.Title = title.Trim();
                _notice.Body = BuildBody(subheading, content);
                _notice.TargetType = GetSelectedTargetType();
                _notice.TargetID = string.IsNullOrWhiteSpace(txtTargetId.Text) ? null : txtTargetId.Text.Trim();
                bool active = true;

                int rowsAffected = _noticeManager.UpdateNotice(_notice);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "Notice updated successfully.",
                        "Edit Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.NavigationService?.Navigate(new ViewNoticesPage(_accessToken));
                }
                else
                {
                    MessageBox.Show(
                        "Notice was not updated.",
                        "Edit Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while updating the notice.\n" + ex.Message,
                    "Edit Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private string GetSelectedTargetType()
        {
            ComboBoxItem selectedItem = cboTargetType.SelectedItem as ComboBoxItem;

            if (Object.Equals(selectedItem, null))
            {
                return "System";
            }

            return selectedItem.Content.ToString();
        }

        private void SetSelectedTargetType(string targetType)
        {
            foreach (ComboBoxItem item in cboTargetType.Items)
            {
                if (item.Content.ToString() == targetType)
                {
                    cboTargetType.SelectedItem = item;
                    return;
                }
            }

            cboTargetType.SelectedIndex = 0;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Builds a notice body from the optional subheading and required content values.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private string BuildBody(string subheading, string content)
        {
            string cleanSubheading = string.IsNullOrWhiteSpace(subheading) ? "" : subheading.Trim();
            string cleanContent = content.Trim();

            if (string.IsNullOrWhiteSpace(cleanSubheading))
            {
                return cleanContent;
            }

            return cleanSubheading + "\n\n" + cleanContent;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Splits a notice body into subheading and content for editing display.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void SplitBody(string body, out string subheading, out string content)
        {
            subheading = "";
            content = "";

            if (string.IsNullOrWhiteSpace(body))
            {
                return;
            }

            string[] parts = body.Split(new string[] { "\n\n" }, 2, StringSplitOptions.None);

            if (parts.Length == 2)
            {
                subheading = parts[0];
                content = parts[1];
            }
            else
            {
                content = body;
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Object.Equals(this.NavigationService, null) == false && this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating back.\n" + ex.Message,
                    "Edit Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
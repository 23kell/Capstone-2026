using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/02/2026
    /// Summary: Code-behind for CreateNoticePage. Creates system notices and saves them using NoticeManager.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/26/2026
    /// What Was Changed: Removed direct accessor creation from the presentation layer so the page uses only INoticeManager.
    /// </Summary>
    /// </summary>
    public partial class CreateNoticePage : Page
    {
        private UserVM _accessToken;
        private readonly INoticeManager _noticeManager;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Initializes the CreateNoticePage with the current user and a notice manager dependency.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: Updated constructor to receive INoticeManager instead of creating NoticeAccessor in the page.
        /// </Summary>
        /// </summary>
        public CreateNoticePage(UserVM accessToken, INoticeManager noticeManager)
        {
            try
            {
                InitializeComponent();

                _accessToken = accessToken;
                _noticeManager = noticeManager;

                chkActive.IsChecked = true;
                cboTargetType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the Create Notice page.\n" + ex.Message,
                    "Create Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Validates notice input, builds a Notice object, and saves it through the notice manager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: Continued using only the manager for save operations.
        /// </Summary>
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Object.Equals(_accessToken, null))
                {
                    MessageBox.Show(
                        "Please log in to create notices.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                string createdByUserId = _accessToken.UserID;
                string title = txtNoticeTitle.Text;
                string subheading = txtSubheading.Text;
                string content = txtContent.Text;

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show(
                        "Notice Title is required.",
                        "Create Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show(
                        "Content is required.",
                        "Create Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                bool active = true;
                string body = BuildBody(subheading, content);
                string targetType = GetSelectedTargetType();
                string targetId = string.IsNullOrWhiteSpace(txtTargetId.Text) ? null : txtTargetId.Text.Trim();

                Notice notice = new Notice
                {
                    NoticeID = Guid.NewGuid().ToString().ToLower(),
                    Title = title.Trim(),
                    Body = body,
                    TargetType = targetType,
                    TargetID = targetId,
                    CreatedByUserID = createdByUserId,
                    Active = active
                };

                int rowsAffected = _noticeManager.CreateNotice(notice);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "Notice saved successfully.",
                        "Create Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.NavigationService?.Navigate(new ViewNoticesPage(_accessToken));
                }
                else
                {
                    MessageBox.Show(
                        "Notice was not saved.",
                        "Create Notice",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while saving the notice.\n" + ex.Message,
                    "Create Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Returns the currently selected target type from the combo box or System when nothing is selected.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: No functional changes.
        /// </Summary>
        /// </summary>
        private string GetSelectedTargetType()
        {
            ComboBoxItem selectedItem = cboTargetType.SelectedItem as ComboBoxItem;

            if (Object.Equals(selectedItem, null))
            {
                return "System";
            }

            return selectedItem.Content.ToString();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Combines optional subheading text with required content to build the notice body.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: No functional changes.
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
        /// Created: 03/02/2026
        /// Summary: Clears all notice form inputs and resets controls to default values.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: No functional changes.
        /// </Summary>
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while clearing the form.\n" + ex.Message,
                    "Create Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Navigates back to the previous page when navigation history exists.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: No functional changes.
        /// </Summary>
        /// </summary>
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
                    "Create Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/02/2026
        /// Summary: Resets the Create Notice form fields to their starting values.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/26/2026
        /// What Was Changed: Cleaned up commented date-picker lines.
        /// </Summary>
        /// </summary>
        private void ClearForm()
        {
            txtNoticeTitle.Text = "";
            txtSubheading.Text = "";
            txtContent.Text = "";
            txtTargetId.Text = "";
            cboTargetType.SelectedIndex = 0;
            chkActive.IsChecked = true;
        }
    }
}
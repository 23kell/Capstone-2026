using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/11/2026
    /// Summary: Code-behind for NoticeDetailsPage. Loads and displays the full details of a selected notice.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Removed direct DataAccessLayer usage from the presentation layer and updated constructors to depend only on INoticeManager.
    /// </Summary>
    /// </summary>
    public partial class NoticeDetailsPage : Page
    {
        private UserVM _accessToken;
        private INoticeManager _noticeManager;
        private string _noticeId;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Initializes the Notice Details page for the selected notice id using the default NoticeManager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Removed direct accessor creation from the presentation layer.
        /// </Summary>
        /// </summary>
        public NoticeDetailsPage(UserVM accessToken, string noticeId) : this(accessToken, noticeId, new NoticeManager())
        {
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes the Notice Details page for the selected notice id using an injected notice manager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public NoticeDetailsPage(UserVM accessToken, string noticeId, INoticeManager noticeManager)
        {
            try
            {
                InitializeComponent();

                _accessToken = accessToken;
                _noticeManager = noticeManager;
                _noticeId = noticeId;

                LoadNotice();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the Notice Details page.\n" + ex.Message,
                    "Notice Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Loads the selected notice into the details page controls.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Continued using NoticeManager only for notice retrieval.
        /// </Summary>
        /// </summary>
        private void LoadNotice()
        {
            if (Object.Equals(_accessToken, null))
            {
                MessageBox.Show(
                    "Please log in to view notice details.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            Notice notice = _noticeManager.GetNoticeById(_noticeId);

            if (Object.Equals(notice, null))
            {
                MessageBox.Show(
                    "The selected notice could not be found.",
                    "Notice Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            txtTitle.Text = notice.Title;
            txtBody.Text = notice.Body;
            txtTargetType.Text = notice.TargetType;
            txtTargetId.Text = notice.TargetID;
            // txtStartsAt.Text = notice.StartsAt.HasValue ? notice.StartsAt.Value.ToString() : "";
            // txtEndsAt.Text = notice.EndsAt.HasValue ? notice.EndsAt.Value.ToString() : "";
            chkActive.IsChecked = notice.Active;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Returns the user to the previous page when navigation history exists.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Updated message formatting to match current presentation style.
        /// </Summary>
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Object.Equals(this.NavigationService, null) == false && this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                    return;
                }

                MessageBox.Show(
                    "No previous page to return to.\nPlease use the main navigation.",
                    "Notice Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while navigating back.\n" + ex.Message,
                    "Notice Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
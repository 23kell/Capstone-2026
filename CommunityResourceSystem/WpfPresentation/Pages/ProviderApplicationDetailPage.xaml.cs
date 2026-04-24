using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for ProviderApplicationDetailPage.
    ///                     Displays all fields of a single ServiceProviderApplication
    ///                     and allows an Admin to Approve or Deny it.
    ///                     Approve/Deny panel is hidden for already-reviewed applications.
    ///                     CRS-SYS-105 — View Service Provider Application Details.
    ///                     CRS-SYS-106 — Approve or Deny a Service Provider Application.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Fixed CS1503 — changed _accessToken field and constructor
    ///                     parameter type from UserClaim to UserVM to match
    ///                     MainWindow._accessToken used throughout the WPF project.
    /// </summary>
    public partial class ProviderApplicationDetailPage : Page
    {
        private readonly IServiceProviderApplicationManager _manager;
        private readonly UserVM _accessToken;
        private readonly ServiceProviderApplication _application;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Receives the full domain object from the list
        ///                     page to avoid a redundant database round-trip.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ProviderApplicationDetailPage(UserVM accessToken,
                                             ServiceProviderApplication application)
        {
            InitializeComponent();

            _accessToken = accessToken;
            _application = application;
            _manager = new ServiceProviderApplicationManager();

            Loaded += (s, e) => PopulateFields();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Populates all display fields from the domain object and
        ///                     adjusts UI state based on application status.
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void PopulateFields()
        {
            // Status banner
            txtStatusBadge.Text = _application.Status;

            if (_application.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
            {
                bdrStatusBanner.Background = new SolidColorBrush(Color.FromRgb(212, 237, 218));
                txtStatusBadge.Foreground = new SolidColorBrush(Color.FromRgb(21, 87, 36));
                txtReviewedInfo.Text = _application.ReviewedAt.HasValue
                    ? $"Reviewed {_application.ReviewedAt.Value:MMM d, yyyy}"
                    : "";
            }
            else if (_application.Status.Equals("Denied", StringComparison.OrdinalIgnoreCase))
            {
                bdrStatusBanner.Background = new SolidColorBrush(Color.FromRgb(248, 215, 218));
                txtStatusBadge.Foreground = new SolidColorBrush(Color.FromRgb(114, 28, 36));
                txtReviewedInfo.Text = _application.ReviewedAt.HasValue
                    ? $"Reviewed {_application.ReviewedAt.Value:MMM d, yyyy}"
                    : "";
                if (!string.IsNullOrWhiteSpace(_application.ReviewNotes))
                {
                    txtReviewedInfo.Text += $"  |  Notes: {_application.ReviewNotes}";
                }
            }

            // Org info
            txtOrgName.Text = _application.OrganizationName;
            txtServiceType.Text = _application.ServiceType;
            txtContactName.Text = _application.ContactName;
            txtEmail.Text = _application.Email;
            txtPhone.Text = _application.PhoneNumber;
            txtWebsite.Text = string.IsNullOrWhiteSpace(_application.Website)
                                    ? "Not provided" : _application.Website;

            // Location
            txtLocation.Text = $"{_application.Address}, {_application.City}, " +
                               $"{_application.State} {_application.ZipCode}";

            // Optional fields
            txtOperatingHours.Text = string.IsNullOrWhiteSpace(_application.OperatingHours)
                                     ? "Not provided" : _application.OperatingHours;

            txtDescription.Text = string.IsNullOrWhiteSpace(_application.Description)
                                   ? "Not provided" : _application.Description;

            txtSubmittedAt.Text = $"Application #{_application.ApplicationID} " +
                                  $"— Submitted {_application.SubmittedAt:MMM d, yyyy h:mm tt}";

            // Hide the review panel and action buttons for already-reviewed applications
            if (!_application.IsPending)
            {
                bdrReviewPanel.Visibility = Visibility.Collapsed;
                btnApprove.Visibility = Visibility.Collapsed;
                btnDeny.Visibility = Visibility.Collapsed;
                txtStatusMessage.Text = "This application has already been reviewed.";
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approves the application after confirming with the admin.
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Approve the application from '{_application.OrganizationName}'?\n\n" +
                "This will create an active Service Provider record and cannot be undone.",
                "Confirm Approval",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                string notes = string.IsNullOrWhiteSpace(txtReviewNotes.Text)
                               ? null : txtReviewNotes.Text.Trim();

                _manager.ApproveApplication(
                    _application.ApplicationID, _accessToken.UserID, notes);

                MessageBox.Show(
                    $"'{_application.OrganizationName}' has been approved and added as an active Service Provider.",
                    "Application Approved",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (InvalidOperationException ioex)
            {
                txtStatusMessage.Text = ioex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denies the application after confirming with the admin.
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnDeny_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Deny the application from '{_application.OrganizationName}'?\n\n" +
                "The applicant will not be added as a Service Provider.",
                "Confirm Denial",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                string notes = string.IsNullOrWhiteSpace(txtReviewNotes.Text)
                               ? null : txtReviewNotes.Text.Trim();

                _manager.DenyApplication(
                    _application.ApplicationID, _accessToken.UserID, notes);

                MessageBox.Show(
                    $"The application from '{_application.OrganizationName}' has been denied.",
                    "Application Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (InvalidOperationException ioex)
            {
                txtStatusMessage.Text = ioex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Navigates back to the application list.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void txtBackLink_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Back button click — same as the header back link.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
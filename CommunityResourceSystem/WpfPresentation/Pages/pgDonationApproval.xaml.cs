using System;
using System.Collections.Generic;
using System.Linq;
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
using DataAccessFakes;
using DataAccessLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Page that displays and manages pending donations for approval
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public partial class pgDonationApproval : Page
    {
        private IDonationManager _donationManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Initializes the donation approval page and sets up the donation manager
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="parent">The main window reference used for navigation</param>
        public pgDonationApproval(MainWindow parent)
        {
            InitializeComponent();
            _parent = parent;
            var accessor = new DonationAccessor();
            var notificationManager = new NotificationManager();
            _donationManager = new DonationManager(accessor, notificationManager);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Event handler that runs when page loads, refreshes both donation lists
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                RefreshPendingList();
                RefreshPausedRescheduledList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation approval page: " + ex.Message,
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Retrieves and displays paused and rescheduled donations
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void RefreshPausedRescheduledList()
        {
            try
            {
                if (_donationManager == null || dgPausedRescheduledDonations == null)
                {
                    return;
                }

                var allDonations = _donationManager.GetAllDonations();

                // Filter for paused and pending (rescheduled) donations
                var pausedRescheduledDonations = allDonations?
                    .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                               (d.Status.Equals("Paused", StringComparison.OrdinalIgnoreCase) ||
                                d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)))
                    .ToList() ?? new List<Donation>();

                dgPausedRescheduledDonations.ItemsSource = pausedRescheduledDonations;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading paused/rescheduled donations: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles double-click on paused/rescheduled donations grid to view details
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void dgPausedRescheduledDonations_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            btnViewDetails_Click(sender, e);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles view details button click for paused/rescheduled donations
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    if (_donationManager == null || _parent == null)
                    {
                        return;
                    }

                    var allDonations = _donationManager.GetAllDonations();
                    var donation = allDonations?.FirstOrDefault(d => d.DonationID == donationID);

                    if (donation != null)
                    {
                        // Navigate to donation details page
                        _parent.FeatureFrame.Navigate(new frmDonationDetails(donation, _parent));
                    }
                    else
                    {
                        MessageBox.Show("Donation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error viewing donation details: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Refreshes only the pending donations list
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Split from original RefreshList method, added documentation
        /// </summary>
        private void RefreshPendingList()
        {
            try
            {
                if (_donationManager == null || dgPendingDonations == null)
                {
                    return;
                }

                var allDonations = _donationManager.GetAllDonations();

                // Add null check and case-insensitive filtering
                var pendingDonations = allDonations?
                    .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                               d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    .ToList() ?? new List<Donation>();

                dgPendingDonations.ItemsSource = pendingDonations;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation queue: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles double-click event on donation grid to view donation details
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void dgPendingDonations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (dgPendingDonations.SelectedItem is Donation selectedDonation && _parent != null)
                {
                    // Navigate to donation details page
                    _parent.FeatureFrame.Navigate(new frmDonationDetails(selectedDonation, _parent));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening donation details: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles approve button click, confirms with user and updates donation status to approved
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                if (MessageBox.Show("Are you sure you want to approve this donation?", "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager?.ApproveDonation(donationID) == true)
                        {
                            MessageBox.Show("Donation approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList(); // Also refresh the other tab
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve donation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error approving donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles decline button click, confirms with user and updates donation status to declined
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                if (MessageBox.Show("Are you sure you want to decline this donation?", "Confirm Decline", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager?.DeclineDonation(donationID) == true)
                        {
                            MessageBox.Show("Donation declined.", "Declined", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList(); // Also refresh the other tab
                        }
                        else
                        {
                            MessageBox.Show("Failed to decline donation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error declining donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles filter radio button changes for paused/rescheduled donations
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void rbFilter_CheckedChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if donation manager is initialized
                if (_donationManager == null)
                {
                    return;
                }

                // Check if radio buttons are initialized
                if (rbAll == null || rbPaused == null || dgPausedRescheduledDonations == null)
                {
                    return;
                }

                var allDonations = _donationManager.GetAllDonations();
                IEnumerable<Donation> filteredDonations;

                if (rbAll.IsChecked == true)
                {
                    filteredDonations = allDonations?
                        .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                                   (d.Status.Equals("Paused", StringComparison.OrdinalIgnoreCase) ||
                                    d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)))
                        .ToList() ?? new List<Donation>();
                }
                else if (rbPaused.IsChecked == true)
                {
                    filteredDonations = allDonations?
                        .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                                   d.Status.Equals("Paused", StringComparison.OrdinalIgnoreCase))
                        .ToList() ?? new List<Donation>();
                }
                else // rbRescheduled is checked
                {
                    filteredDonations = allDonations?
                        .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                                   d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        .ToList() ?? new List<Donation>();
                }

                dgPausedRescheduledDonations.ItemsSource = filteredDonations;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering donations: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles edit button click for paused/rescheduled donations
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnEditDonation_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    if (_donationManager == null || _parent == null)
                    {
                        return;
                    }

                    var allDonations = _donationManager.GetAllDonations();
                    var donation = allDonations?.FirstOrDefault(d => d.DonationID == donationID);

                    if (donation != null)
                    {
                        // Navigate to edit donation page
                        _parent.FeatureFrame.Navigate(new frmAddEditDonation(donation, _parent));
                    }
                    else
                    {
                        MessageBox.Show("Donation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error editing donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles quick approve button click for paused/rescheduled donations
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnQuickApprove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    if (_donationManager == null)
                    {
                        return;
                    }

                    if (MessageBox.Show("Are you sure you want to approve this donation?", "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        if (_donationManager.ApproveDonation(donationID))
                        {
                            MessageBox.Show("Donation approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve donation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RefreshDeactivationList()
        {
            try
            {
                if (_donationManager == null || dgDeactivationRequests == null)
                {
                    return;
                }

                var allRequests = _donationManager.GetAllDeactivationRequests();

                IEnumerable<DeactivationRequestDetail> filteredRequests;

                if (rbPendingDeactivation.IsChecked == true)
                {
                    filteredRequests = allRequests?
                        .Where(r => r != null && r.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        .ToList() ?? new List<DeactivationRequestDetail>();
                }
                else
                {
                    filteredRequests = allRequests ?? new List<DeactivationRequestDetail>();
                }

                dgDeactivationRequests.ItemsSource = filteredRequests;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading deactivation requests: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void rbDeactivationFilter_CheckedChanged(object sender, RoutedEventArgs e)
        {
            RefreshDeactivationList();
        }

        private void btnRefreshDeactivation_Click(object sender, RoutedEventArgs e)
        {
            RefreshDeactivationList();
        }

        private void dgDeactivationRequests_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            btnViewDeactivationDetails_Click(sender, e);
        }

        private void btnApproveDeactivation_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string requestID)
            {
                if (MessageBox.Show("Are you sure you want to approve this deactivation request?", "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var result = _donationManager?.AdminApproveDeactivation(requestID, _parent._accessToken.UserID, "Approved via Donation Approval page");
                        if (result?.Success == true)
                        {
                            MessageBox.Show("Deactivation request approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshDeactivationList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve deactivation request: " + (result?.Message ?? "Unknown error"), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error approving deactivation request: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnRejectDeactivation_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string requestID)
            {
                if (MessageBox.Show("Are you sure you want to reject this deactivation request?", "Confirm Rejection", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var result = _donationManager?.AdminRejectDeactivation(requestID, _parent._accessToken.UserID, "Rejected via Donation Approval page");
                        if (result?.Success == true)
                        {
                            MessageBox.Show("Deactivation request rejected.", "Rejected", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshDeactivationList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to reject deactivation request: " + (result?.Message ?? "Unknown error"), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error rejecting deactivation request: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnViewDeactivationDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string requestID)
            {
                try
                {
                    if (_donationManager == null || _parent == null)
                    {
                        return;
                    }

                    var allRequests = _donationManager.GetAllDeactivationRequests();
                    var request = allRequests?.FirstOrDefault(r => r.DeactivationRequestID == requestID);

                    if (request != null)
                    {
                        MessageBox.Show($"Request ID: {request.DeactivationRequestID}\nDonation ID: {request.DonationID}\nStatus: {request.Status}\nReason: {request.RequestReason}",
                            "Deactivation Request Details", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Deactivation request not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error viewing deactivation request details: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
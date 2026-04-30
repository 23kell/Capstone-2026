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
    /// Creator:          Yahya Halim
    /// Created:          02/03/2026
    /// Summary:          Page that displays and manages pending donations for approval.
    ///                   Contains three tabs: Pending Approvals, Paused and Rescheduled,
    ///                   and Deactivation Requests. Each tab uses a master-detail DataGrid
    ///                   where clicking a row expands a detail panel and clicking the
    ///                   selected row again collapses it.
    /// Last Updated By:  Yahya Halim
    /// Last Updated:     03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/27/2026
    /// What Was Changed: Added PreviewMouseDown deselect-to-collapse handlers for all
    ///                   three DataGrids (dgPendingDonations_PreviewMouseDown,
    ///                   dgPausedRescheduledDonations_PreviewMouseDown,
    ///                   dgDeactivationRequests_PreviewMouseDown) matching the pattern
    ///                   from ViewItemLocations. Updated RefreshPendingList and
    ///                   RefreshPausedRescheduledList to set SelectedIndex = -1 after
    ///                   loading so no row is pre-selected or pre-expanded on load.
    ///                   Updated dgPendingDonations_MouseDoubleClick to use the
    ///                   Tag-based donationID lookup pattern consistent with Tab 2.
    ///                   Standardized summary block format.
    /// </summary>
    public partial class pgDonationApproval : Page
    {
        private IDonationManager _donationManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Initializes the donation approval page and sets up the donation manager.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        /// <param name="parent">The main window reference used for navigation.</param>
        public pgDonationApproval(MainWindow parent)
        {
            InitializeComponent();
            _parent = parent;
            var accessor = new DonationAccessor();
            var notificationManager = new NotificationManager();
            _donationManager = new DonationManager();
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Event handler that runs when page loads; refreshes both donation lists.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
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
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Retrieves and displays paused and rescheduled donations.
        ///                   Sets SelectedIndex = -1 so no row is pre-expanded on load.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Added SelectedIndex = -1 after binding ItemsSource so the
        ///                   detail panel is not auto-expanded when the page opens.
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

                var pausedRescheduledDonations = allDonations?
                    .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                               (d.Status.Equals("Paused", StringComparison.OrdinalIgnoreCase) ||
                                d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)))
                    .ToList() ?? new List<Donation>();

                dgPausedRescheduledDonations.ItemsSource = pausedRescheduledDonations;
                dgPausedRescheduledDonations.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading paused/rescheduled donations: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Handles double-click on paused/rescheduled grid to view donation details.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void dgPausedRescheduledDonations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            btnViewDetails_Click(sender, e);
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Handles the View Details button click for paused/rescheduled donations.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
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
                        _parent.FeatureFrame.Navigate(new frmDonationDetails(donation, _parent));
                    }
                    else
                    {
                        MessageBox.Show("Donation not found.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error viewing donation details: " + ex.Message,
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Retrieves and displays pending donations.
        ///                   Sets SelectedIndex = -1 so no row is pre-expanded on load.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Added SelectedIndex = -1 after binding ItemsSource so the
        ///                   detail panel is not auto-expanded when the page opens.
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

                var pendingDonations = allDonations?
                    .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                               d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    .ToList() ?? new List<Donation>();

                dgPendingDonations.ItemsSource = pendingDonations;
                dgPendingDonations.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation queue: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles double-click on the pending donations grid to view donation details.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Updated to use SelectedItem lookup consistent with Tab 2
        ///                   double-click navigation pattern.
        /// </summary>
        private void dgPendingDonations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (dgPendingDonations.SelectedItem is Donation selectedDonation && _parent != null)
                {
                    _parent.FeatureFrame.Navigate(new frmDonationDetails(selectedDonation, _parent));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening donation details: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Approve button click; confirms with user and updates
        ///                   donation status to Approved.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                if (MessageBox.Show("Are you sure you want to approve this donation?",
                    "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager?.ApproveDonation(donationID) == true)
                        {
                            MessageBox.Show("Donation approved successfully.", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve donation.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error approving donation: " + ex.Message,
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Decline button click; confirms with user and updates
        ///                   donation status to Declined.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                if (MessageBox.Show("Are you sure you want to decline this donation?",
                    "Confirm Decline", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager?.DeclineDonation(donationID) == true)
                        {
                            MessageBox.Show("Donation declined.", "Declined",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to decline donation.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error declining donation: " + ex.Message,
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Handles filter radio button changes for the Paused and
        ///                   Rescheduled tab; filters the DataGrid by status selection.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void rbFilter_CheckedChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_donationManager == null)
                {
                    return;
                }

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
                else
                {
                    filteredDonations = allDonations?
                        .Where(d => d != null && !string.IsNullOrEmpty(d.Status) &&
                                   d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        .ToList() ?? new List<Donation>();
                }

                dgPausedRescheduledDonations.ItemsSource = filteredDonations;
                dgPausedRescheduledDonations.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering donations: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Handles Edit button click for paused/rescheduled donations;
        ///                   navigates to the Add/Edit Donation form.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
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
                        _parent.FeatureFrame.Navigate(new frmAddEditDonation(donation, _parent));
                    }
                    else
                    {
                        MessageBox.Show("Donation not found.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error editing donation: " + ex.Message,
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          03/02/2026
        /// Summary:          Handles Quick Approve button click for paused/rescheduled donations.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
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

                    if (MessageBox.Show("Are you sure you want to approve this donation?",
                        "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question)
                        == MessageBoxResult.Yes)
                    {
                        if (_donationManager.ApproveDonation(donationID))
                        {
                            MessageBox.Show("Donation approved successfully.", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshPendingList();
                            RefreshPausedRescheduledList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve donation.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving donation: " + ex.Message,
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // PreviewMouseDown deselect-to-collapse handlers
        // Pattern from ViewItemLocations — clicking an already-selected row
        // deselects it, collapsing the RowDetailsTemplate expansion panel.
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/27/2026
        /// Summary:          Handles PreviewMouseLeftButtonDown on the Pending Approvals
        ///                   DataGrid. If the user clicks an already-selected row,
        ///                   deselects it so the RowDetailsTemplate collapses.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void dgPendingDonations_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var row = ItemsControl.ContainerFromElement(
                dgPendingDonations,
                e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
            {
                return;
            }

            if (row.IsSelected)
            {
                dgPendingDonations.SelectedIndex = -1;
                e.Handled = true;
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/27/2026
        /// Summary:          Handles PreviewMouseLeftButtonDown on the Paused and Rescheduled
        ///                   DataGrid. If the user clicks an already-selected row,
        ///                   deselects it so the RowDetailsTemplate collapses.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void dgPausedRescheduledDonations_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var row = ItemsControl.ContainerFromElement(
                dgPausedRescheduledDonations,
                e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
            {
                return;
            }

            if (row.IsSelected)
            {
                dgPausedRescheduledDonations.SelectedIndex = -1;
                e.Handled = true;
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/27/2026
        /// Summary:          Handles PreviewMouseLeftButtonDown on the Deactivation Requests
        ///                   DataGrid. If the user clicks an already-selected row,
        ///                   deselects it so the RowDetailsTemplate collapses.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void dgDeactivationRequests_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var row = ItemsControl.ContainerFromElement(
                dgDeactivationRequests,
                e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
            {
                return;
            }

            if (row.IsSelected)
            {
                dgDeactivationRequests.SelectedIndex = -1;
                e.Handled = true;
            }
        }
    }
}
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
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class pgDonationApproval : Page
    {
        private IDonationManager _donationManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Initializes the donation approval page and sets up the donation manager
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Created: 02/03/2026
        /// Summary: Event handler that runs when page loads, refreshes the donation list
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Retrieves all donations from database and filters to show only pending ones in the data grid
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void RefreshList()
        {
            try
            {
                var allDonations = _donationManager.GetAllDonations();
                
                // Add null check and case-insensitive filtering
                var pendingDonations = allDonations?
                    .Where(d => d != null && !string.IsNullOrEmpty(d.Status) && 
                               d.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    .ToList() ?? new List<Donation>();
                
                dgPendingDonations.ItemsSource = pendingDonations;

                if (pendingDonations.Count == 0)
                {
                    // Optionally show a message or just leave empty
                }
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void dgPendingDonations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (dgPendingDonations.SelectedItem is Donation selectedDonation)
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
                        if (_donationManager.ApproveDonation(donationID))
                        {
                            MessageBox.Show("Donation approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshList();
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
                        if (_donationManager.DeclineDonation(donationID))
                        {
                            MessageBox.Show("Donation declined.", "Declined", MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshList();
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
    }
}
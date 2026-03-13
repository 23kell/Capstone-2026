using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Linq;
using System.Windows.Media;
using DataAccessFakes;
using DataAccessLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Interaction logic for pgManageDonations.xaml. Allows viewing, editing, and deleting donations with selection features.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public partial class pgManageDonations : Page
    {
        private IDonationManager _donationManager;
        private MainWindow _parent;
        private IServiceProviderManager _serviceProviderManager;
        private IEnumerable<Donation> _allDonations;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Constructor for pgManageDonations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="parent">The main window reference for navigation</param>
        public pgManageDonations(MainWindow parent)
        {
            try
            {
                _parent = parent ?? throw new ArgumentNullException(nameof(parent));

                var accessor = new DonationAccessor();
                var notificationManager = new NotificationManager();
                _donationManager = new DonationManager(accessor, notificationManager);
                _serviceProviderManager = new ServiceProviderManager();

                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing donation management page: {ex.Message}",
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Page loaded event handler that refreshes the donation list.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                refreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading donation management page: {ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Refreshes the donation list by reloading data from the manager.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void refreshList()
        {
            try
            {
                if (_parent._accessToken == null)
                {
                    icDonations.ItemsSource = null;
                    return;
                }

                _allDonations = _donationManager.GetDonationsByUser(_parent._accessToken.UserID);
                icDonations.ItemsSource = _allDonations;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading donations: {ex.Message}");
                icDonations.ItemsSource = null;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Select All checkbox click event for bulk operations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void chkSelectAll_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = chkSelectAll.IsChecked == true;
            // Note: Since we're using ItemsControl, we can't directly access checkboxes
            // This functionality would need to be implemented differently
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles individual donation checkbox check events.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void chkDonation_Checked(object sender, RoutedEventArgs e)
        {
            // Implementation for individual checkbox selection
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles individual donation checkbox uncheck events.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void chkDonation_Unchecked(object sender, RoutedEventArgs e)
        {
            // Implementation for individual checkbox selection
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Add Donation button click event to navigate to the add donation form.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnAddDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_parent._accessToken == null)
            {
                MessageBox.Show("Please log in to add donations.");
                return;
            }
            if (!_parent._accessToken.IsActive)
            {
                MessageBox.Show("Only active users can add donations.", "Inactive Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _parent.FeatureFrame.Navigate(new frmAddEditDonation(_parent));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Edit Donation action (toolbar button).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnEditDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_parent._accessToken == null)
            {
                MessageBox.Show("Please log in to edit donations.");
                return;
            }
            if (!_parent._accessToken.IsActive)
            {
                MessageBox.Show("Only active users can edit donations.", "Inactive Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            refreshList();
            MessageBox.Show("Please use the 'Edit' button on each donation card to edit.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Delete Donation action (toolbar button).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnDeleteDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_parent._accessToken == null || !_parent._accessToken.IsActive)
            {
                MessageBox.Show("Only active logged-in users can deactivate donations.");
                return;
            }

            // Since we don't have a direct way to select items in ItemsControl,
            // we'll just refresh the list to show current donations
            refreshList();
            MessageBox.Show("Please use the 'Edit' button on each donation card to deactivate.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Refresh button event handler to reload the donation list.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Redirects to donation listing view after verifying login.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnViewDonations_Click(object sender, RoutedEventArgs e)
        {
            if (_parent._accessToken == null)
            {
                MessageBox.Show("Please log in to view donations.", "Log In Required", MessageBoxButton.OK, MessageBoxImage.Information);
                _parent.FeatureFrame.Navigate(new LoginPage(_parent));
                return;
            }

            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Data grid double click handler to view donation details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void dgDonations_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            btnViewDetails_Click(sender, e);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Navigation handler for viewing a specific donation card.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnViewDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                var donations = icDonations.ItemsSource as IEnumerable<Donation>;
                var selectedDonation = donations?.FirstOrDefault(d => d.DonationID == donationID);

                if (selectedDonation != null)
                {
                    _parent.FeatureFrame.Navigate(new frmDonationDetails(selectedDonation, _parent));
                }
                else
                {
                    MessageBox.Show("Could not find the selected donation.");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Handles receipt button click to show donation receipt pop-up.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnViewReceiptFromCard_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    // Create and show receipt pop-up for the selected donation
                    var receiptWindow = new Window
                    {
                        Title = "Donation Receipt",
                        Content = new frmDonationReceipt(_parent, donationID),
                        Width = 800,
                        Height = 700,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        ResizeMode = ResizeMode.CanResize,
                        ShowInTaskbar = true
                    };

                    receiptWindow.Owner = _parent;
                    receiptWindow.ShowDialog();

                    System.Diagnostics.Debug.WriteLine($"Receipt pop-up shown for donation: {donationID}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error showing receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    System.Diagnostics.Debug.WriteLine($"Error showing receipt pop-up: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Helper method to find child controls by name in the visual tree.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <typeparam name="T">The type of control to find</typeparam>
        /// <param name="parent">The parent dependency object to search from</param>
        /// <param name="childName">The name of the child control to find</param>
        /// <returns>The found control of type T, or null if not found</returns>
        private T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            try
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    var child = VisualTreeHelper.GetChild(parent, i);
                    if (child is T && (child as FrameworkElement)?.Name == childName)
                    {
                        return (T)child;
                    }

                    var childOfChild = FindChild<T>(child, childName);
                    if (childOfChild != null)
                    {
                        return childOfChild;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error finding child control: {ex.Message}",
                           "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Handles deactivate donation button click from card.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed to use correct RemoveDonation method
        /// </summary>
        private void btnDeactivateDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    var result = MessageBox.Show($"Are you sure you want to deactivate donation {donationID}?",
                        "Confirm Deactivation", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        var success = _donationManager.RemoveDonation(donationID);
                        if (success)
                        {
                            MessageBox.Show($"Donation {donationID} has been deactivated successfully.",
                                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            refreshList(); // Refresh the donation list
                        }
                        else
                        {
                            MessageBox.Show($"Failed to deactivate donation {donationID}.",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deactivating donation: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Handles approve donation button click from card.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnApproveDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                try
                {
                    var result = MessageBox.Show($"Are you sure you want to approve donation {donationID}?",
                        "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        var success = _donationManager.ApproveDonation(donationID);
                        if (success)
                        {
                            MessageBox.Show($"Donation {donationID} has been approved successfully!\n\nA receipt has been generated and the donor has been notified.",
                                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            refreshList(); // Refresh the donation list
                        }
                        else
                        {
                            MessageBox.Show($"Failed to approve donation {donationID}.",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error approving donation: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Handles deactivate selected donations button click from toolbar.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed to process all selected donations from checkboxes
        /// </summary>
        private void btnDeactivateSelected_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get all selected donation IDs from checkboxes
                var selectedDonationIDs = new List<string>();

                // Find all checked checkboxes in the donation cards
                foreach (var item in icDonations.Items)
                {
                    if (item is Donation donation)
                    {
                        // Find the checkbox for this donation
                        var container = icDonations.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;
                        if (container != null)
                        {
                            var checkBox = FindChild<CheckBox>(container, "chkDonation");
                            if (checkBox != null && checkBox.IsChecked == true)
                            {
                                selectedDonationIDs.Add(donation.DonationID);
                            }
                        }
                    }
                }

                if (selectedDonationIDs.Count == 0)
                {
                    MessageBox.Show("Please select at least one donation to deactivate.",
                        "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show($"Are you sure you want to deactivate {selectedDonationIDs.Count} selected donation(s)?",
                    "Confirm Deactivation", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var successCount = 0;
                    var errorCount = 0;

                    foreach (var donationID in selectedDonationIDs)
                    {
                        try
                        {
                            var success = _donationManager.RemoveDonation(donationID);
                            if (success)
                            {
                                successCount++;
                            }
                            else
                            {
                                errorCount++;
                            }
                        }
                        catch
                        {
                            errorCount++;
                        }
                    }

                    // Show results
                    string message;
                    if (errorCount == 0)
                    {
                        message = $"Successfully deactivated {successCount} donation(s).";
                        MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else if (successCount == 0)
                    {
                        message = $"Failed to deactivate {errorCount} donation(s).";
                        MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                        message = $"Successfully deactivated {successCount} donation(s), but failed to deactivate {errorCount} donation(s).";
                        MessageBox.Show(message, "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    refreshList(); // Refresh the donation list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deactivating selected donations: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Navigation handler for editing a specific donation card.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnEditDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag is string donationID)
            {
                var donations = icDonations.ItemsSource as IEnumerable<Donation>;
                var selectedDonation = donations?.FirstOrDefault(d => d.DonationID == donationID);

                if (selectedDonation != null)
                {
                    if (_parent._accessToken == null)
                    {
                        MessageBox.Show("Please log in to edit donations.");
                        return;
                    }
                    if (!_parent._accessToken.IsActive)
                    {
                        MessageBox.Show("Only active users can edit donations.", "Inactive Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _parent.FeatureFrame.Navigate(new frmAddEditDonation(selectedDonation, _parent));
                }
                else
                {
                    MessageBox.Show("Could not find the selected donation.");
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/27/2026
        /// Summary: Applies the current filter to the donations list based on selected status.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void ApplyFilter()
        {
            if (_allDonations == null)
            {
                icDonations.ItemsSource = null;
                return;
            }

            var selectedItem = cmbStatusFilter.SelectedItem as ComboBoxItem;
            if (selectedItem == null)
            {
                icDonations.ItemsSource = _allDonations;
                return;
            }

            string filterTag = selectedItem.Tag as string;
            IEnumerable<Donation> filteredDonations;

            switch (filterTag)
            {
                case "All":
                    filteredDonations = _allDonations;
                    break;
                case "Complete":
                    filteredDonations = _allDonations.Where(d => d.Status == "Completed");
                    break;
                case "Pending":
                    filteredDonations = _allDonations.Where(d => d.Status == "Pending");
                    break;
                case "Approved":
                    filteredDonations = _allDonations.Where(d => d.Status == "Approved");
                    break;
                case "Paused":
                    filteredDonations = _allDonations.Where(d => d.Status == "Paused");
                    break;
                case "Rescheduled":
                    filteredDonations = _allDonations.Where(d => d.Status == "Pending");
                    break;
                case "Declined":
                    filteredDonations = _allDonations.Where(d => d.Status == "Declined");
                    break;
                case "Inactive":
                    filteredDonations = _allDonations.Where(d => !d.Active);
                    break;
                default:
                    filteredDonations = _allDonations;
                    break;
            }

            icDonations.ItemsSource = filteredDonations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/27/2026
        /// Summary: Handles the Filter button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/27/2026
        /// Summary: Handles the Clear Filter button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0; // Select "All"
            ApplyFilter();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles the Pause Donation button click event from donation cards.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Pause/Reschedule Feature
        /// </summary>
        private void btnPauseDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                if (button?.Tag == null) return;

                string donationID = button.Tag.ToString();
                var donation = _allDonations.FirstOrDefault(d => d.DonationID == donationID);

                if (donation == null)
                {
                    MessageBox.Show("Donation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Navigate to reschedule page with pause focus
                var reschedulePage = new frmDonationReschedule(donation, _parent._accessToken.UserID, _donationManager);
                this.NavigationService.Navigate(reschedulePage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening pause donation page: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles the Reschedule Donation button click event from donation cards.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Pause/Reschedule Feature
        /// </summary>
        private void btnRescheduleDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                if (button?.Tag == null) return;

                string donationID = button.Tag.ToString();
                var donation = _allDonations.FirstOrDefault(d => d.DonationID == donationID);

                if (donation == null)
                {
                    MessageBox.Show("Donation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Navigate to reschedule page
                var reschedulePage = new frmDonationReschedule(donation, _parent._accessToken.UserID, _donationManager);
                this.NavigationService.Navigate(reschedulePage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening reschedule donation page: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Handles the Resume Donation button click event from donation cards.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Pause/Reschedule Feature
        /// </summary>
        private void btnResumeDonationFromCard_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                if (button?.Tag == null) return;

                string donationID = button.Tag.ToString();
                var donation = _allDonations.FirstOrDefault(d => d.DonationID == donationID);

                if (donation == null)
                {
                    MessageBox.Show("Donation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Navigate to reschedule page with resume focus
                var reschedulePage = new frmDonationReschedule(donation, _parent._accessToken.UserID, _donationManager);
                this.NavigationService.Navigate(reschedulePage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening resume donation page: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Edit Selected button click event (placeholder for future feature).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Edit Selected feature coming soon!");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the View Details button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            // Implementation for viewing details
            refreshList();
        }
    }
}
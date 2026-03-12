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
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public pgManageDonations(MainWindow parent)
        {
            _parent = parent;
            var accessor = new DonationAccessor();
            var notificationManager = new NotificationManager();
            _donationManager = new DonationManager(accessor, notificationManager);
            _serviceProviderManager = new ServiceProviderManager();
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the page loaded event.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Check if user is banned
            if (_parent._accessToken != null && !string.IsNullOrEmpty(_parent._accessToken.UserID))
            {
                var banManager = new BanManager();
                if (banManager.IsUserRestricted(_parent._accessToken.UserID))
                {
                    var activeRestrictions = banManager.GetActiveRestrictions(_parent._accessToken.UserID);
                    _parent.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                    return;
                }
            }

            if (_parent._accessToken == null)
            {
                MessageBox.Show("Please log in to manage your donations.", "Log In Required", MessageBoxButton.OK, MessageBoxImage.Information);
                _parent.FeatureFrame.Navigate(new LoginPage(_parent));
                return;
            }
            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Core method to refresh the list of donations in the UI.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void refreshList()
        {
            try
            {
                if (_parent._accessToken != null)
                {
                    string userID = _parent._accessToken.UserID;
                    if (!string.IsNullOrEmpty(userID))
                    {
                        _allDonations = _donationManager.GetDonationsByUser(userID);
                        ApplyFilter();
                        
                        // Debug information
                        int donationCount = _allDonations?.Count() ?? 0;
                        //MessageBox.Show($"Loaded {donationCount} donations for user {userID}"); // Uncomment for debugging
                    }
                    else
                    {
                        MessageBox.Show("User ID is null or empty.");
                        icDonations.ItemsSource = null;
                        _allDonations = null;
                    }
                }
                else
                {
                    MessageBox.Show("Access token is null.");
                    icDonations.ItemsSource = null;
                    _allDonations = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message, "Error Loading Donations", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Select All checkbox functionality.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void chkSelectAll_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (chkSelectAll.IsChecked == true);
            
            // Find all checkboxes in the ItemsControl and set their IsChecked property
            foreach (var item in icDonations.Items)
            {
                var container = icDonations.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                if (container != null)
                {
                    var checkbox = FindVisualChild<CheckBox>(container, "chkDonation");
                    if (checkbox != null)
                    {
                        checkbox.IsChecked = isChecked;
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Utility method to find a specific visual child in the WPF tree.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <typeparam name="T">The type of control to find</typeparam>
        /// <param name="parent">The parent control to search within</param>
        /// <param name="childName">The name of the child control to find</param>
        /// <returns>The found control or null if not found</returns>
        private T FindVisualChild<T>(DependencyObject parent, string childName) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                string name = child.GetValue(FrameworkElement.NameProperty) as string;
                
                if (child is T typedChild && name == childName)
                {
                    return typedChild;
                }
                
                var grandChild = FindVisualChild<T>(child, childName);
                if (grandChild != null)
                {
                    return grandChild;
                }
            }
            return null;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles item checked event.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void chkDonation_Checked(object sender, RoutedEventArgs e)
        {
            // Update the Select All checkbox state based on whether all items are selected
            UpdateSelectAllCheckboxState();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles item unchecked event.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void chkDonation_Unchecked(object sender, RoutedEventArgs e)
        {
            // Update the Select All checkbox state based on whether all items are selected
            chkSelectAll.IsChecked = false;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Synchronizes the Select All checkbox with individual item states.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void UpdateSelectAllCheckboxState()
        {
            bool allSelected = true;
            bool hasItems = false;

            foreach (var item in icDonations.Items)
            {
                hasItems = true;
                var container = icDonations.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                if (container != null)
                {
                    var checkbox = FindVisualChild<CheckBox>(container, "chkDonation");
                    if (checkbox != null && !checkbox.IsChecked.Value)
                    {
                        allSelected = false;
                        break;
                    }
                }
            }

            if (!hasItems)
            {
                chkSelectAll.IsChecked = false;
            }
            else
            {
                chkSelectAll.IsChecked = allSelected;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles editing of selected donation items.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            var selectedDonations = GetSelectedDonations();
            
            if (selectedDonations.Count == 0)
            {
                MessageBox.Show("Please select at least one donation to edit.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (selectedDonations.Count == 1)
            {
                // If only one is selected, go to the edit page for that donation
                _parent.FeatureFrame.Navigate(new frmAddEditDonation(selectedDonations[0], _parent));
            }
            else
            {
                // If multiple are selected, show a message
                MessageBox.Show($"You have selected {selectedDonations.Count} donations. Please select only one to edit at a time.", 
                    "Multiple Selection", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles deactivation of multiple selected donation items.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnDeactivateSelected_Click(object sender, RoutedEventArgs e)
        {
            var selectedDonations = GetSelectedDonations();

            if (selectedDonations.Count == 0)
            {
                MessageBox.Show("Please select at least one donation to deactivate.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Check if any selected donations are approved or completed
            var restrictedDonations = selectedDonations.Where(d => 
                d.Status == "Approved" || d.Status == "Completed").ToList();
            
            if (restrictedDonations.Count > 0)
            {
                string message = restrictedDonations.Count == 1 
                    ? $"The selected donation ({restrictedDonations[0].DonationID}) is {restrictedDonations[0].Status} and cannot be deactivated."
                    : $"{restrictedDonations.Count} of the selected donations are Approved or Completed and cannot be deactivated.";
                
                MessageBox.Show(message, "Cannot Deactivate Approved/Completed Donations", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to deactivate {selectedDonations.Count} donation(s)?",
                "Confirm Deactivation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            int successCount = 0;
            foreach (var donation in selectedDonations)
            {
                try
                {
                    bool success = _donationManager.RemoveDonation(donation.DonationID);
                    if (success)
                    {
                        successCount++;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deactivating donation {donation.DonationID}: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            MessageBox.Show($"Successfully deactivated {successCount} out of {selectedDonations.Count} donation(s).",
                "Deactivation Complete", MessageBoxButton.OK, MessageBoxImage.Information);

            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Displays delivery address for the selected donation provider.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnDeliveryAddress_Click(object sender, RoutedEventArgs e)
        {
            var selectedDonations = GetSelectedDonations();
            
            if (selectedDonations.Count == 0)
            {
                MessageBox.Show("Please select at least one donation to view delivery address.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Get the service provider for the first selected donation
            // In a real scenario, you might want to handle multiple selections differently
            var firstDonation = selectedDonations[0];
            if (!string.IsNullOrEmpty(firstDonation.ProviderID))
            {
                try
                {
                    var serviceProvider = _serviceProviderManager.GetServiceProviderById(firstDonation.ProviderID);
                    if (serviceProvider != null)
                    {
                        string address = $"{serviceProvider.Address}\n{serviceProvider.City}, {serviceProvider.State} {serviceProvider.ZipCode}";
                        MessageBox.Show($"Delivery Address for {serviceProvider.OrganizationName}:\n\n{address}", 
                            "Delivery Address", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Could not find service provider information.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error retrieving service provider information: {ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("No service provider assigned to this donation.", "No Address", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Identifies selected donations in the grid.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A list of selected donation objects</returns>
        private List<Donation> GetSelectedDonations()
        {
            var selectedDonations = new List<Donation>();

            foreach (var item in icDonations.Items)
            {
                var donation = item as Donation;
                if (donation != null)
                {
                    var container = icDonations.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                    if (container != null)
                    {
                        var checkbox = FindVisualChild<CheckBox>(container, "chkDonation");
                        if (checkbox != null && checkbox.IsChecked == true)
                        {
                            selectedDonations.Add(donation);
                        }
                    }
                }
            }

            return selectedDonations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Event handler for the View Details button click.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            // For now, just refresh to show all donations
            refreshList();
            MessageBox.Show("Please use the 'View' button on each donation card to view details.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Handles the Edit Donation action.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Summary: Handles the Delete Donation action.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Summary: Refresh button event handler.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Redirects to donation listing view.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Summary: Data grid double click handler.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void dgDonations_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            btnViewDetails_Click(sender, e);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Navigation handler for viewing a specific donation card.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Created: 02/12/2026
        /// Summary: Navigation handler for editing a specific donation card.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Summary: Applies the current filter to the donations list.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/27/2026
        /// Summary: Handles the Clear Filter button click event.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0; // Select "All"
            ApplyFilter();
        }
    }
}
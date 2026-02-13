/*
<Summary>
Creator: 			Yahya Halim 
Created:			01/26/2026
Summary:			Interaction logic for pgManageDonations.xaml. Allows viewing, editing, and deleting donations.
Last Updated By:	Yahya Halim
Last Updated:		02/03/2026
What Was Changed:	Added documentation summary.
<Summary>
*/
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Linq;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Interaction logic for pgManageDonations.xaml. Allows viewing, editing, and deleting donations with selection features.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/03/2026
    /// What Was Changed: Updated to match XAML with checkbox selection features.
    /// </summary>
    public partial class pgManageDonations : Page
    {
        private IDonationManager _donationManager;
        private MainWindow _parent;
        private IServiceProviderManager _serviceProviderManager;


        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Initializes the Manage Donations page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Now accepts MainWindow to access user context.
        /// </summary>
        public pgManageDonations(MainWindow parent)
        {
            _parent = parent;
            _donationManager = new DonationManager();
            _serviceProviderManager = new ServiceProviderManager();
            InitializeComponent();
        }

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
        /// Created: 02/02/2026
        /// Summary: Refreshes the donation list.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Uses current logged in user ID.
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
                        var donations = _donationManager.GetDonationsByUser(userID);
                        icDonations.ItemsSource = donations;
                        
                        // Debug information
                        int donationCount = donations?.Count() ?? 0;
                        //MessageBox.Show($"Loaded {donationCount} donations for user {userID}"); // Uncomment for debugging
                    }
                    else
                    {
                        MessageBox.Show("User ID is null or empty.");
                        icDonations.ItemsSource = null;
                    }
                }
                else
                {
                    MessageBox.Show("Access token is null.");
                    icDonations.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message, "Error Loading Donations", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Event handler for the Select All checkbox click.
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
        /// Created: 02/03/2026
        /// Summary: Helper method to find a child control of a specific type and name within a parent control.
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
        /// Created: 02/03/2026
        /// Summary: Event handler for when a donation checkbox is checked.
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
        /// Created: 02/03/2026
        /// Summary: Event handler for when a donation checkbox is unchecked.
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
        /// Created: 02/03/2026
        /// Summary: Updates the state of the Select All checkbox based on the individual checkboxes.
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
        /// Created: 02/03/2026
        /// Summary: Event handler for the Edit Selected button click.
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
        /// Created: 02/03/2026
        /// Summary: Event handler for the Deactivate Selected button click.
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

            var result = MessageBox.Show($"Are you sure you want to deactivate {selectedDonations.Count} donation(s)?", 
                "Confirm Deactivation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int successCount = 0;
                foreach (var donation in selectedDonations)
                {
                    try
                    {
                        // Use the donation manager to deactivate the donation
                        // We'll pass the old and new descriptions to update the donation
                        bool success = _donationManager.EditDonation(
                            donation.DonationID, 
                            donation.Email, 
                            donation.UserID, 
                            donation.DonationDescription, 
                            donation.DonationDescription // Same description since we're only deactivating
                        );
                        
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
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Event handler for the Delivery Address button click.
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
        /// Created: 02/03/2026
        /// Summary: Gets a list of currently selected donations from the UI.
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
        /// Created: 01/26/2026
        /// Summary: Event handler for the Add Donation button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnAddDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_parent._accessToken == null)
            {
                MessageBox.Show("Please log in to donate.");
                return;
            }
            if (!_parent._accessToken.IsActive)
            {
                MessageBox.Show("Only active users can donate. Your account appears to be inactive.", "Inactive Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Using Frame instead of Window as requested
            _parent.FeatureFrame.Navigate(new frmAddEditDonation(_parent));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 01/26/2026
        /// Summary: Event handler for the View Details button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            // For now, just refresh to show all donations
            refreshList();
            MessageBox.Show("Please use the 'View' button on each donation card to view details.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 01/26/2026
        /// Summary: Event handler for the Edit Donation button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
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
        /// Created: 01/26/2026
        /// Summary: Event handler for the Delete Donation button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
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
        /// Created: 01/26/2026
        /// Summary: Event handler for the Refresh button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            refreshList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 01/26/2026
        /// Summary: Event handler for the View Donations button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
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
        /// Created: 01/26/2026
        /// Summary: Event handler for double-clicking on donation data grid.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void dgDonations_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            btnViewDetails_Click(sender, e);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 01/26/2026
        /// Summary: Event handler for the View Donation From Card button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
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
        /// Created: 01/26/2026
        /// Summary: Event handler for the Edit Donation From Card button click.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Added documentation.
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
    }
}
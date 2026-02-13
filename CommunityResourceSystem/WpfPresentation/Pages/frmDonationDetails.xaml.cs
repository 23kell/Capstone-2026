/*
<Summary>
Creator: 			Yahya Halim 
Created:			01/26/2026
Summary:			Displays detailed information about a donation.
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Page for displaying detailed information about a specific donation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/03/2026
    /// What Was Changed: Fixed ProviderID property usage.
    /// </summary>
    public partial class frmDonationDetails : Page
    {
        private Donation _donation;
        private IDonationManager _donationManager;
        private IServiceProviderManager _serviceProviderManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Constructor for the donation details page.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donation">The donation object to display details for</param>
        /// <param name="parent">The parent window for navigation purposes</param>
        public frmDonationDetails(Donation donation, MainWindow parent)
        {
            _parent = parent;
            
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
            
            InitializeComponent();
            _donation = donation;
            _donationManager = new DonationManager();
            _serviceProviderManager = new ServiceProviderManager();
            PopulateDetails();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Populates the UI with donation details.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateDetails()
        {
            txtDonationID.Text = _donation.DonationID;
            txtDate.Text = _donation.DonationDate.ToShortDateString();
            txtDonorName.Text = $"{_donation.GivenName} {_donation.FamilyName}";
            txtEmail.Text = _donation.Email;
            txtDescription.Text = _donation.DonationDescription;

            if (!string.IsNullOrEmpty(_donation.ProviderID))
            {
                try
                {
                    var provider = _serviceProviderManager.GetServiceProviderById(_donation.ProviderID);
                    txtOrganization.Text = provider?.OrganizationName ?? "Unknown Provider";
                }
                catch { txtOrganization.Text = "Unknown Provider"; }
            }
            else
            {
                txtOrganization.Text = "None";
            }

            try
            {
                var lines = _donationManager.GetDonationLines(_donation.DonationID);
                icLineItems.ItemsSource = lines;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load line items: " + ex.Message);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles the close button click event to navigate back to the donation management page.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Handles the click event for deleting a donation line.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated to use Page logic.
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnDeleteLine_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DonationLine lineToDelete)
            {
                var result = MessageBox.Show($"Are you sure you want to remove '{lineToDelete.LineDescription}'?", 
                                           "Confirm Removal", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager.RemoveDonationLine(lineToDelete.DonationLineID))
                        {
                            PopulateDetails(); // Refresh list
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error removing line: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
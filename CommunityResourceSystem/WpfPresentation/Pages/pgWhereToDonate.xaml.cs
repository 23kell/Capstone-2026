/*
<Summary>
Creator: 			Yahya Halim 
Created:			01/26/2026
Summary:			Displays organizations where users can donate.
Last Updated By:	Yahya Halim
Last Updated:		02/03/2026
What Was Changed:	Enforced login for the entire page and added documentation summary.
<Summary>
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Interaction logic for pgWhereToDonate.xaml


    /// </summary>
    public partial class pgWhereToDonate : Page
    {
        private IServiceProviderManager _serviceProviderManager;
        private MainWindow _parent;

        public bool IsAdmin => _parent?._accessToken?.Roles.Contains("Admin") ?? false;

        public pgWhereToDonate(MainWindow parent)
        {
            _parent = parent;
            InitializeComponent();
            _serviceProviderManager = new ServiceProviderManager();
        }

        public pgWhereToDonate() // Compatibility
        {
            InitializeComponent();
            _serviceProviderManager = new ServiceProviderManager();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_parent == null)
            {
                _parent = Window.GetWindow(this) as MainWindow;
            }

            if (_parent == null)
            {
                MessageBox.Show("Navigation error: Parent window not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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
                MessageBox.Show("Please log in to view donation opportunities.", "Log In Required", MessageBoxButton.OK, MessageBoxImage.Information);
                _parent.FeatureFrame.Navigate(new LoginPage(_parent));
                return;
            }

            if (IsAdmin)
            {
                btnAddOrganization.Visibility = Visibility.Visible;
            }
            else
            {
                btnAddOrganization.Visibility = Visibility.Collapsed;
            }

            // Show Manage Donation button for all logged-in users
            if (_parent._accessToken != null)
            {
                btnManageDonation.Visibility = Visibility.Visible;
            }
            else
            {
                btnManageDonation.Visibility = Visibility.Collapsed;
            }

            try
            {
                icOrganizations.ItemsSource = _serviceProviderManager.GetAllServiceProviders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading providers: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddOrganization_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ManageServiceProviderPage());
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ServiceProvider provider)
            {
                _parent.FeatureFrame.Navigate(new ManageServiceProviderPage(provider.ProviderID));
            }
        }

        private void btnDonateNow_Click(object sender, RoutedEventArgs e)
        {
            if (_parent == null || _parent._accessToken == null)
            {
                MessageBox.Show("Please log in to donate.", "Log In Required", MessageBoxButton.OK, MessageBoxImage.Information);
                _parent?.FeatureFrame.Navigate(new LoginPage(_parent));
                return;
            }

            if (!_parent._accessToken.IsActive)
            {
                MessageBox.Show("Your account is inactive. Only active users can donate.", "Inactive Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (sender is Button button && button.Tag is ServiceProvider provider)
            {
                _parent.FeatureFrame.Navigate(new frmAddEditDonation(provider, _parent));
            }
        }

        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ServiceProvider provider)
            {
                _parent.FeatureFrame.Navigate(new ServiceProviderDetailPage(provider.ProviderID));
            }
        }

        private void btnManageDonation_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
        }

       
    }
}

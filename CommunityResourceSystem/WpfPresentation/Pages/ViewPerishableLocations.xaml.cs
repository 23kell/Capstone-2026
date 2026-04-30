using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code for View list of PerishableLocation page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ViewPerishableLocations : Page
    {
        IPerishableLocationManager _locationManager;
        PerishableLocationVM _currentLocation;
        UserVM _accessToken;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Constructor to pass in a UserVM
        /// will be used to check roles
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public ViewPerishableLocations(UserVM accessToken)
        {
            InitializeComponent();
            _locationManager = new PerishableLocationManager();
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Checks if the user should see some buttons
        /// also loads the data grid
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDataGrid();
            
            if (_accessToken.Roles.Contains("Manager"))
            {
                btnAddStorage.Visibility = Visibility.Visible;
                btnEditStorage.Visibility = Visibility.Visible;
                btnDeleteStorage.Visibility = Visibility.Visible;
            }
            else
            {
                btnAddStorage.Visibility = Visibility.Collapsed;
                btnEditStorage.Visibility = Visibility.Collapsed;
                btnDeleteStorage.Visibility = Visibility.Collapsed;
            }
        }

        private void btnViewLocation_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
               "View Available Storage is coming soon.",
               "Coming Soon",
               MessageBoxButton.OK,
               MessageBoxImage.Information);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreatePerishableLocation Page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnAddStorage_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreatePerishableLocation(_accessToken));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreatePerishableLocation Page
        /// sends the selected item to be edited
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnEditStorage_Click(object sender, RoutedEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as PerishableLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreatePerishableLocation(_currentLocation,_locationManager));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Asks for conformation to deactivate the record
        /// if approved it deactivates the record otherwise returns
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-24
        /// What Was Changed: Changed it so a user can only deactivate locations with no items in them
        /// </summary>
        private void btnDeleteStorage_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult conformationWindow = MessageBox.Show
            (
                "Are you sure you want to deactivate this item storage location.",
                "Confirm Deactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (conformationWindow != MessageBoxResult.Yes)
            {
                return;
            }

            _currentLocation = datStorageLocations.SelectedItem as PerishableLocationVM;
            try
            {
                if (!String.IsNullOrWhiteSpace(_currentLocation.PerishableItemTypeID))
                {
                    MessageBox.Show("Can not deactivate a storage location with items still inside.");
                    return;
                }

                int id = _currentLocation.PerishableLocationID;
                if (_locationManager.DeactivatePerishableLocation(id))
                {
                    MessageBox.Show("This storage location was successfully deactivated.");
                    LoadDataGrid();
                }
                else
                {
                    MessageBox.Show("This storage location couldn't be deactived.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sets the ItemsSource for the data grid
        /// also sets a defualt SelectedIndex
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadDataGrid()
        {
            try
            {
                datStorageLocations.ItemsSource = _locationManager.GetPerishableLocationVMs();
                datStorageLocations.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 04/23/2026
        /// Summary: Opens the details page for a perishable location when double clicking the datagrid
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void datStorageLocations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as PerishableLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new PerishableLocationDetails(_currentLocation.PerishableLocationID, _locationManager));
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Opens the Log Temperature dialog for the selected location.
        ///          Passes the returned temperature to the manager to save.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnAddTempLog_Click(object sender, RoutedEventArgs e)
        {


            _currentLocation = datStorageLocations.SelectedItem as PerishableLocationVM;

            if (_currentLocation == null)
            {
                MessageBox.Show("Please select a storage location first.");
                return;
            }

            var dialog = new LogTemperatureDialog();
            dialog.Owner = Window.GetWindow(this);

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _locationManager.AddTemperatureLog(_currentLocation.PerishableLocationID, _accessToken.UserID, dialog.Temperature); MessageBox.Show("Temperature logged successfully.");
                    LoadDataGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
                }
            }
        }
    }
    }


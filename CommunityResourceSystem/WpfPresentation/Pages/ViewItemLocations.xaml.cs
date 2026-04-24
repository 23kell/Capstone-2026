using System;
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
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code for View list of ItemLocations page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ViewItemLocations : Page
    {
        IItemLocationManager _locationManager;
        ItemLocationVM _currentLocation;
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
        public ViewItemLocations(UserVM accessToken)
        {
            InitializeComponent();
            _locationManager = new ItemLocationManager();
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
            // needs implementation  
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreateItemLocation Page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnAddStorage_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreateItemLocation());
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreateItemLocation Page
        /// sends the selected item to be edited
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnEditStorage_Click(object sender, RoutedEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreateItemLocation(_currentLocation, _locationManager));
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

            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            try
            {
                
                if (!String.IsNullOrWhiteSpace(_currentLocation.ItemID))
                {
                    MessageBox.Show("Can not deactivate a storage location with items still inside.");
                    return;
                }

                int id = _currentLocation.ItemLocationID;
                if (_locationManager.DeactivateItemLocation(id))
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
                datStorageLocations.ItemsSource = _locationManager.GetItemLocationVMs();
                datStorageLocations.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }


        /// <summary>
        /// Creator: Camren Munn
        /// Created: 04/23/2026
        /// Summary: Brings up the detail view of the storage location that is double clicked.
        /// Last Updated By: Camren Munn
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>

        private void datStorageLocations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new ItemLocationDetails(_currentLocation.ItemLocationID, _locationManager));
        }
    }
}

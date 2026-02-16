using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Interaction logic for VehicleListPage.xaml
    /// </summary>
    public partial class VehicleListPage : Page
    {
        IVehicleManager _vehicleManager;
        UserVM _accessToken;
        public VehicleListPage(IVehicleManager vehicleManager, UserVM accessToken)
        {
            InitializeComponent();

            _vehicleManager = vehicleManager;
            _accessToken = accessToken;

            Loaded += VehicleListPage_Loaded;
            IsVisibleChanged += VehicleListPage_IsVisibleChanged;
        }

        // DEFAULT CONSTRUCTOR FOR TESTING 
        //public VehicleListPage()
        //{
        //    InitializeComponent();

        //    _vehicleManager = new VehicleManager();
        //    _accessToken = new UserVM();
        //    _accessToken.UserID = "11111111-1111-1111-1111-111111111111";
        //}

        private void VehicleListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadVehicles(_accessToken.UserID);
        }

        private void VehicleListPage_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
                LoadVehicles(_accessToken.UserID);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loads active or inactive vehicle list based on the checkbox status.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public void LoadVehicles(string userId)
        {
            List<Vehicle> vehicles;

            if (chkShowActive.IsChecked == true)
            {
                vehicles = _vehicleManager.GetActiveVehiclesByUserId(userId);
            }
            else
            {
                vehicles = _vehicleManager.GetInactiveVehiclesByUserId(userId);
            }
            VehicleList.ItemsSource = vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for for active / inactive checkbox.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void chkShowActive_Changed(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || _vehicleManager == null)
            {
                return;
            }

            LoadVehicles(_accessToken.UserID);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for add vehicle. Opens AddEditVehiclePage.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void AddVehicle_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehicleAddEditPage(_vehicleManager, _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for vehicle details. Opens populated AddEditVehiclePage.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var vehicle = (sender as FrameworkElement)?.DataContext as Vehicle;

            NavigationService?.Navigate(new VehicleAddEditPage(_vehicleManager, vehicle, _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for remove vehicle button. Attempts to use the 
        ///          vehicle manafer to deactivate the vehicle.
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            var vehicle = (sender as FrameworkElement)?.DataContext as Vehicle;

            if (vehicle == null)
            {
                MessageBox.Show("Could not determine which vehicle to process.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            bool isActivating = !vehicle.Active;
            string actionVerb = isActivating ? "activate" : "deactivate";
            string actionTitle = isActivating ? "Confirm Activation" : "Confirm Deactivation";

            if (vehicle.UserID != _accessToken.UserID)
            {
                MessageBox.Show($"You cannot {actionVerb} someone else's vehicle!", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to set this vehicle as {(isActivating ? "active" : "inactive")}?\n\n" +
                $"Make: {vehicle.Make}\n" +
                $"Vehicle ID: {vehicle.VehicleID}\n\n",
                actionTitle,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (isActivating)
                {
                    _vehicleManager.ActivateVehicle(vehicle);
                }
                else
                {
                    _vehicleManager.RemoveVehicle(vehicle);
                }

                LoadVehicles(_accessToken.UserID);

                MessageBox.Show($"Vehicle successfully set as {(isActivating ? "active" : "inactive")}.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error trying to {actionVerb} vehicle: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

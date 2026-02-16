using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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
using System.Xml.Linq;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Interaction logic for VehicleAddEditPage.xaml
    /// </summary>
    public partial class VehicleAddEditPage : Page
    {
        private bool IsEditMode => _vehicle != null;

        IVehicleManager _vehicleManager;
        UserVM _accessToken;
        Vehicle _vehicle;

        public VehicleAddEditPage(IVehicleManager vehicleManager, UserVM accessToken)
        {
            InitializeComponent();

            _vehicleManager = vehicleManager;
            _accessToken = accessToken;
        }

        public VehicleAddEditPage(IVehicleManager vehicleManager, Vehicle vehicle, UserVM accessToken)
        {
            InitializeComponent();

            _vehicleManager = vehicleManager;
            _accessToken = accessToken;
            _vehicle = vehicle;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Updates vehicle list upon page load.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void VehicleAddEditPage_Loaded(object sender, RoutedEventArgs e)
        {
            btnSubmit.Content = IsEditMode ? "Update Vehicle" : "Add Vehicle";

            if (IsEditMode)
            {
                DataContext = _vehicle;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for cancel button. Returns to previous window.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Click handler for add / edit vehicle. If model is valid,
        ///          adds or edits the vehicle.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            // Validate Make
            if (string.IsNullOrWhiteSpace(txtMake.Text))
            {
                MessageBox.Show("You need to enter a manufacturer");
                txtMake.Focus();
                return;
            }

            // Validate Model
            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("You need to enter a model");
                txtModel.Focus();
                return;
            }

            // Validate Year: > 1950 and <= (current year + 1)
            int year;
            int maxYear = DateTime.Now.Year + 1;

            if (!int.TryParse(txtYear.Text, out year) || year <= 1950 || year > maxYear)
            {
                MessageBox.Show($"Enter a valid year (1951 to {maxYear}).");
                txtYear.Focus();
                return;
            }

            // Validate Maximum Passengers: 1 to 40
            int maxPassengers;

            if (!int.TryParse(txtMaxPass.Text, out maxPassengers) || maxPassengers < 1 || maxPassengers > 20)
            {
                MessageBox.Show("Enter a valid maximum passengers value (1 to 20).");
                txtMaxPass.Focus();
                return;
            }

            var vehicle = IsEditMode ? _vehicle : new Vehicle();

            vehicle.UserID = _accessToken.UserID;
            vehicle.Make = txtMake.Text.Trim();
            vehicle.Model = txtModel.Text.Trim();
            vehicle.ModelYear = year;
            vehicle.MaxCapacity = maxPassengers;
            vehicle.Accessible = chkAccessible.IsChecked == true;

            try
            {
                bool success;

                if (IsEditMode)
                {
                    success = _vehicleManager.EditVehicle(vehicle);
                }
                else
                {
                    success = _vehicleManager.AddVehicle(vehicle);
                }

                if (success)
                {
                    MessageBox.Show(
                        IsEditMode ? "Vehicle updated successfully." : "Vehicle added successfully.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NavigationService?.GoBack();
                }
                else
                {
                    MessageBox.Show(
                        IsEditMode ? "Failed to update vehicle." : "Failed to add vehicle.",
                        "Operation Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while {(IsEditMode ? "updating" : "adding")} the vehicle:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

        }
    }
}

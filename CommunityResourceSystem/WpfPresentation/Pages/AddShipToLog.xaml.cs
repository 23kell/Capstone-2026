using LogicLayer;
using LogicLayerInterfaces;
using DataDomain;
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

namespace WpfPresentation.Pages
{

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/13/2026
    /// Summary: This page is used to create new ship to logs for the user
    /// Last updated by: Camren Munn
    /// Last updated: 03/13/2026
    /// Changes: Initial Creation
    /// </summary>

    public partial class AddShipToLog : Page
    {
        IShipToManager _shipToManager;
        UserVM _accessToken;
        

        public AddShipToLog(UserVM accessToken)
        {
            _accessToken = accessToken;
            _shipToManager = new ShipToManager();
            InitializeComponent();
            FillStateComboBox();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This method is used to fill out the state combo box with a list of useable states
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>

        private void FillStateComboBox()
        {
            List<string> states = new List<string>
                {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California",
                "Colorado", "Connecticut", "Delaware", "Florida", "Georgia",
                "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa",
                "Kansas", "Kentucky", "Louisiana", "Maine", "Maryland",
                "Massachusetts", "Michigan", "Minnesota", "Mississippi", "Missouri",
                "Montana", "Nebraska", "Nevada", "New Hampshire", "New Jersey",
                "New Mexico", "New York", "North Carolina", "North Dakota", "Ohio",
                "Oklahoma", "Oregon", "Pennsylvania", "Rhode Island", "South Carolina",
                "South Dakota", "Tennessee", "Texas", "Utah", "Vermont",
                "Virginia", "Washington", "West Virginia", "Wisconsin", "Wyoming"
                };

            cmbSelectState.ItemsSource = states;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This button is used to run error checks on Waste Log form data and then submit the Waste Log form
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate Street Address
                if (string.IsNullOrWhiteSpace(txtStreetAddress.Text))
                {
                    MessageBox.Show("Please enter a street address.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtStreetAddress.Focus();
                    return;
                }

                // Validate State selection
                if (cmbSelectState.SelectedValue == null)
                {
                    MessageBox.Show("Please select a state.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbSelectState.Focus();
                    return;
                }

                // Validate City
                if (string.IsNullOrWhiteSpace(txtCity.Text))
                {
                    MessageBox.Show("Please enter a city.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCity.Focus();
                    return;
                }

                // Validate Zip Code
                if (string.IsNullOrWhiteSpace(txtZip.Text))
                {
                    MessageBox.Show("Please enter a zip code.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtZip.Focus();
                    return;
                }

                if (!int.TryParse(txtZip.Text, out _) || txtZip.Text.Length != 5)
                {
                    MessageBox.Show("Please enter a valid 5-digit zip code.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtZip.Focus();
                    return;
                }


                string userID = _accessToken.UserID;
                string streetAddress = txtStreetAddress.Text.Trim();
                string state = cmbSelectState.SelectedValue.ToString();
                string city = txtCity.Text.Trim();
                string zip = txtZip.Text.Trim();
                string notes = txtShipToNotes.Text.Trim();

                int rowsAffected = _shipToManager.CreateShipToLog(userID, streetAddress, city, state, zip, notes);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Ship to address created successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearForm();
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Failed to create ship to address. Please try again.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\n\nInner: {ex.InnerException?.Message}\n\nRoot: {ex.InnerException?.InnerException?.Message}", "Error",
    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This button allows the user to cancel an add Ship To log, clearing the form and taking the user back to managewastelogspage.
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            NavigationService.GoBack();
        }
        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This method clears the form for when the user leaves the page so that the same form cannot be submitted multiple times.
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void ClearForm()
        {
            cmbSelectState.SelectedIndex = -1;
            txtStreetAddress.Clear();
            txtCity.Clear();
            cmbSelectState.Focus();
            txtZip.Clear();
            txtShipToNotes.Clear();
        }
    }
}

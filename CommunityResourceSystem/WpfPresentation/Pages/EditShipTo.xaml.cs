using DataDomain;
using LogicLayer;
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

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/24/2026
    /// Summary: This Page is used to allow a user to edit their shipping addresses by pulling the data back from the database and letting them make edits before saving the new data.
    /// Last updated by: Camren Munn
    /// Last updated: 03/24/2026
    /// Changes: Added to the editShipTo Page for use here
    /// </summary>
    public partial class EditShipTo : Page
    {
        private ShipTo _selectedShipToLog;
        private ShipToManager _shipToManager = new ShipToManager();
        public EditShipTo(ShipTo selectedShipToLog)
        {
            _selectedShipToLog = selectedShipToLog;
            InitializeComponent();
            fillStateComboBox();
            fillData();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This method is used to fill out the state combo box with a list of useable states
        /// Last updated by: Camren Munn
        /// Last updated: 03/24/2026
        /// Changes: Added to the editShipTo Page for use here
        /// </summary>

        private void fillStateComboBox()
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

            cmbState.ItemsSource = states;
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/24/2026
        /// Summary: This method is used to fill out all of the textboxes and comboboxes with data from the selected Ship To log
        /// Last updated by: Camren Munn
        /// Last updated: 03/24/2026
        /// Changes: Initial Creation
        /// </summary>
        

        private void fillData()
        {
            txtStreetAddress.Text = _selectedShipToLog.StreetAddress.ToString();
            txtCity.Text = _selectedShipToLog.City.ToString();
            cmbState.SelectedValue = _selectedShipToLog.State.ToString();
            txtZip.Text = _selectedShipToLog.Zip;
            txtNotes.Text = _selectedShipToLog.Notes.ToString();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/24/2026
        /// Summary: This button handles checks for all data fields and passes along the data as a new ship to log if successful
        /// Last updated by: Camren Munn
        /// Last updated: 03/24/2026
        /// Changes: Initial Creation
        /// </summary>
        
        private void btnSaveShipToEdit_Click(object sender, RoutedEventArgs e)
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

                // Validate City
                if (string.IsNullOrWhiteSpace(txtCity.Text))
                {
                    MessageBox.Show("Please enter a city.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCity.Focus();
                    return;
                }

                // Validate State
                if (cmbState.SelectedValue == null)
                {
                    MessageBox.Show("Please select a state.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbState.Focus();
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

                string streetAddress = txtStreetAddress.Text.Trim();
                string city = txtCity.Text.Trim();
                string state = cmbState.SelectedValue.ToString();
                string zip = txtZip.Text.Trim();
                string notes = txtNotes.Text.Trim();

                ShipTo updatedShipTo = new ShipTo
                {
                    ShipToID = _selectedShipToLog.ShipToID,
                    UserID = _selectedShipToLog.UserID,
                    StreetAddress = streetAddress,
                    City = city,
                    State = state,
                    Zip = zip,
                    Notes = notes,
                };

                int rowsAffected = _shipToManager.UpdateShipToLog(_selectedShipToLog, updatedShipTo);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Shipping address updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Failed to update shipping address. Please try again.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\n\nInner: {ex.InnerException?.Message}\n\nRoot: {ex.InnerException?.InnerException?.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/24/2026
        /// Summary: This button redirects the user back to the manage Ship To Log page.
        /// Last updated by: Camren Munn
        /// Last updated: 03/24/2026
        /// Changes: Initial Creation
        /// </summary>
        
        private void btnCancelShipToEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

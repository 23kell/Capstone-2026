using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Features.DonationRequest
{
    /// <summary>
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: Code-behind for CreateDonationRequestPage. Allows the logged-in
    ///          user to build a donation request by selecting a pickup/delivery
    ///          option and adding one or more line items (item, quantity,
    ///          perishable flag). On submit, inserts the request header then
    ///          inserts each line item. Displays all past requests in a grid.
    /// Last Updated By: Ethan Thompson
    /// Last Updated: 02/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class CreateDonationRequestPage : Page
    {
        private IDonationRequestManager _donationRequestManager;
        private UserVM _accessToken;

        private const string _itemIDPlaceholder = "Enter item name...";

        // Holds line items the user has added before submitting
        private List<DonationRequestLine> _pendingLines = new List<DonationRequestLine>();

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Constructor that initializes the page with the logged-in
        ///          user's access token and loads their past donation requests.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="accessToken">The currently logged-in user's UserVM</param>
        public CreateDonationRequestPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _donationRequestManager = new DonationRequestManager();
            LoadPickupDeliveryOptions();
            LoadDonationRequests();
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Constructor for dependency injection. Used for testing
        ///          with fakes.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="accessToken">The currently logged-in user's UserVM</param>
        /// <param name="donationRequestManager">The manager to use for business logic</param>
        public CreateDonationRequestPage(UserVM accessToken, IDonationRequestManager donationRequestManager)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _donationRequestManager = donationRequestManager;
            LoadPickupDeliveryOptions();
            LoadDonationRequests();
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Populates the pickup/delivery ComboBox. Currently uses
        ///          hardcoded options — update to load from database when a
        ///          PickupDeliveryDetail manager is available.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadPickupDeliveryOptions()
        {
            // TODO: Replace with a manager call when PickupDeliveryDetail
            // data access is available. Using placeholder data for now.
            cmbPickupDelivery.Items.Clear();
            cmbPickupDelivery.Items.Add(new ComboBoxItem() { Content = "Pickup - 116 3rd Ave SE", Tag = 1 });
            cmbPickupDelivery.Items.Add(new ComboBoxItem() { Content = "Delivery - My Address", Tag = 2 });
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Loads the logged-in user's donation requests from the
        ///          logic layer and binds them to the history data grid.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadDonationRequests()
        {
            try
            {
                dgDonationRequests.ItemsSource =
                    _donationRequestManager.GetDonationRequestsByUser(_accessToken.UserID);
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =============================================
        // Placeholder Clearing — Item ID field
        // =============================================

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Clears the item placeholder text when the field gains focus.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void TxtItemID_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtItemID.Text.Equals(_itemIDPlaceholder))
            {
                txtItemID.Text = "";
                txtItemID.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Restores the item placeholder text if the field is left blank.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void TxtItemID_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemID.Text))
            {
                txtItemID.Text = _itemIDPlaceholder;
                txtItemID.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        // =============================================
        // Quantity — digits only
        // =============================================

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Restricts the quantity field to digit characters only.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void TxtQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]);
        }

        // =============================================
        // Add Line Item
        // =============================================

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Validates the item row fields and, if valid, adds a
        ///          DonationRequestLine to the pending list and refreshes the
        ///          line items DataGrid. Resets the row fields after adding.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnAddLine_Click(object sender, RoutedEventArgs e)
        {
            bool lineValid = true;

            if (string.IsNullOrWhiteSpace(txtItemID.Text) ||
                txtItemID.Text.Equals(_itemIDPlaceholder))
            {
                lblItemIDWarning.Visibility = Visibility.Visible;
                lineValid = false;
            }
            else
            {
                lblItemIDWarning.Visibility = Visibility.Collapsed;
            }

            int quantity = 0;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 1)
            {
                lblQuantityWarning.Visibility = Visibility.Visible;
                lineValid = false;
            }
            else
            {
                lblQuantityWarning.Visibility = Visibility.Collapsed;
            }

            if (!lineValid)
            {
                return;
            }

            _pendingLines.Add(new DonationRequestLine()
            {
                ItemID = txtItemID.Text.Trim(),
                Quantity = quantity,
                Perishable = chkPerishable.IsChecked == true,
                StatusID = "Pending"
            });

            dgLineItems.ItemsSource = null;
            dgLineItems.ItemsSource = _pendingLines;

            // Reset row fields
            txtItemID.Text = _itemIDPlaceholder;
            txtItemID.Foreground = System.Windows.Media.Brushes.Gray;
            txtQuantity.Text = "1";
            chkPerishable.IsChecked = false;
            lblLineItemsWarning.Visibility = Visibility.Collapsed;
        }

        // =============================================
        // Validation
        // =============================================

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Validates the request header fields before submitting.
        ///          Shows inline warnings for a missing pickup/delivery selection
        ///          or an empty line items list. Returns true only if all valid.
        /// Last Updated By: Mohmed Ahmed 
        /// Last Updated: 03/04/2026
        /// What Was Changed: Update validation for the added fields.
        /// </summary>
        /// <returns>True if header fields and at least one line item are present</returns>
        private bool ValidateInputs()
        {
            bool isValid = true;
            // Validate address fields
            if (string.IsNullOrWhiteSpace(txtStreetAddress.Text))
            {
                lblStreetAddressWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblStreetAddressWarning.Visibility = Visibility.Collapsed;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                lblCityWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblCityWarning.Visibility = Visibility.Collapsed;
            }

            if (string.IsNullOrWhiteSpace(txtState.Text))
            {
                lblStateWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblStateWarning.Visibility = Visibility.Collapsed;
            }

            if (string.IsNullOrWhiteSpace(txtZipCode.Text))
            {
                lblZipCodeWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblZipCodeWarning.Visibility = Visibility.Collapsed;
            }

            // Validate pickup/delivery selection
            if (cmbPickupDelivery.SelectedItem == null)
            {
                lblPickupDeliveryWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblPickupDeliveryWarning.Visibility = Visibility.Collapsed;
            }

            // Validate at least one line item
            if (_pendingLines.Count == 0)
            {
                lblLineItemsWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblLineItemsWarning.Visibility = Visibility.Collapsed;
            }

            return isValid;
        }

        // =============================================
        // Submit
        // =============================================

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Handles the Submit Request button click. Validates inputs,
        ///          then inserts the DonationRequest header to get a new ID,
        ///          then loops through pending line items and inserts each one.
        ///          On full success, refreshes the history grid, resets the form,
        ///          and navigates back to the previous page.
        /// Last Updated By: Mohmed Ahmed 
        /// Last Updated: 03/04/2026
        /// What Was Changed: Supports manual entry of the four address fields.
        /// </summary>
        private void BtnSubmitDonationRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            int pickupDeliveryDetailsID =
                (int)((ComboBoxItem)cmbPickupDelivery.SelectedItem).Tag;

            try
            {
                // Insert the request header first to get the new ID
                int newDonationRequestID = _donationRequestManager.InsertDonationRequest(
                    _accessToken.UserID,
                    txtStreetAddress.Text.Trim(),
                    txtCity.Text.Trim(),
                    txtState.Text.Trim(),
                    txtZipCode.Text.Trim(),
                    "Pending",
                    pickupDeliveryDetailsID
                );

                // Insert each pending line item under the new request
                foreach (DonationRequestLine line in _pendingLines)
                {
                    _donationRequestManager.InsertDonationRequestLine(
                        newDonationRequestID,
                        line.ItemID,
                        line.Quantity,
                        line.Perishable,
                        "Pending"
                    );
                }

                MessageBox.Show(
                    "Donation request submitted successfully with ID: " + newDonationRequestID,
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadDonationRequests();
                ResetForm();

                NavigationService?.GoBack();
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Resets all form fields and clears the pending line items
        ///          list after a successful donation request submission.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Extend the reset to the new fields.
        /// </summary>
        private void ResetForm()
        {
            // Clear address fields
            txtStreetAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtState.Text = string.Empty;
            txtZipCode.Text = string.Empty;

            // Clear pickup/delivery selection
            cmbPickupDelivery.SelectedItem = null;

            // Clear line items
            _pendingLines.Clear();
            dgLineItems.ItemsSource = null;

            // Reset line item entry row
            txtItemID.Text = _itemIDPlaceholder;
            txtItemID.Foreground = System.Windows.Media.Brushes.Gray;
            txtQuantity.Text = "1";
            chkPerishable.IsChecked = false;

            // Hide all warnings
            lblStreetAddressWarning.Visibility = Visibility.Collapsed;
            lblCityWarning.Visibility = Visibility.Collapsed;
            lblStateWarning.Visibility = Visibility.Collapsed;
            lblZipCodeWarning.Visibility = Visibility.Collapsed;
            lblPickupDeliveryWarning.Visibility = Visibility.Collapsed;
            lblLineItemsWarning.Visibility = Visibility.Collapsed;
        }
    }
}
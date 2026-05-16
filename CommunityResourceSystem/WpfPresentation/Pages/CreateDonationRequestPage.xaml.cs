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
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: Code-behind for CreateDonationRequestPage. Allows the logged-in
    ///          user to build a donation request by selecting a pickup/delivery
    ///          option, optionally entering a special instruction, and adding one
    ///          or more line items (item, quantity, perishable flag). On submit,
    ///          inserts a new PickupDeliveryDetail using the address fields, then
    ///          inserts the request header referencing that ID, then inserts each
    ///          line item. Displays all past requests in a grid.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/22/2026
    /// What Was Changed: Merged repo ComboBox validation (cmbPickupDelivery null
    ///                   check in ValidateInputs, cmbPickupDelivery.SelectedItem = null
    ///                   in ResetForm, lblPickupDeliveryWarning in both) back alongside
    ///                   the InsertPickupDeliveryDetail submission flow and
    ///                   txtSpecialInstruction handling from the 04/05 branch.
    /// </summary>
    public partial class CreateDonationRequestPage : Page
    {
        private IDonationRequestManager _donationRequestManager;
        private UserVM _accessToken;

        private const string _itemIDPlaceholder = "Enter item name...";

        // Holds line items the user has added before submitting
        private List<DonationRequestLine> _pendingLines = new List<DonationRequestLine>();

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Constructor that initializes the page with the logged-in
        ///          user's access token and loads their past donation requests.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Constructor for dependency injection. Used for testing
        ///          with fakes.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Originally loaded hardcoded pickup/delivery options into a
        ///          ComboBox. The ComboBox has been removed from the form because
        ///          the address fields are now used to create a new
        ///          PickupDeliveryDetail record on submission instead of
        ///          referencing a pre-existing one.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Method body cleared — ComboBox removed from form.
        ///                   Kept to avoid breaking the two constructors that call it.
        /// </summary>
        private void LoadPickupDeliveryOptions()
        {
            // No-op: the PickupDelivery ComboBox was removed from the form.
            // PickupDeliveryDetail is now created on submission using the address fields.
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Loads the logged-in user's donation requests from the
        ///          logic layer and binds them to the history data grid.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Clears the item placeholder text when the field gains focus.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Restores the item placeholder text if the field is left blank.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Restricts the quantity field to digit characters only.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Validates the item row fields and, if valid, adds a
        ///          DonationRequestLine to the pending list and refreshes the
        ///          line items DataGrid. Resets the row fields after adding.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Validates the request header fields before submitting.
        ///          Shows inline warnings for missing address fields, a missing
        ///          pickup/delivery selection, or an empty line items list.
        ///          Returns true only if all valid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/22/2026
        /// What Was Changed: Merged address field validation and InsertPickupDeliveryDetail
        ///                   flow from 04/05 branch with cmbPickupDelivery null check and
        ///                   lblPickupDeliveryWarning from repo version.
        /// </summary>
        private bool ValidateInputs()
        {
            bool isValid = true;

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

            if (cmbPickupDelivery.SelectedItem == null)
            {
                lblPickupDeliveryWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblPickupDeliveryWarning.Visibility = Visibility.Collapsed;
            }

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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Handles the Submit Request button click. Validates inputs,
        ///          then (1) inserts a new PickupDeliveryDetail using the form's
        ///          address fields to obtain a valid FK ID, (2) inserts the
        ///          DonationRequest header referencing that ID, and (3) loops
        ///          through pending line items and inserts each one.
        ///          On full success refreshes the history grid, resets the form,
        ///          and navigates back to the previous page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/22/2026
        /// What Was Changed: Merged InsertPickupDeliveryDetail Step 1 and
        ///                   txtSpecialInstruction handling from 04/05 branch with
        ///                   cmbPickupDelivery tag read from repo version.
        /// </summary>
        private void BtnSubmitDonationRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            string specialInstruction = txtSpecialInstruction != null
                ? txtSpecialInstruction.Text.Trim()
                : string.Empty;

            try
            {
                // Step 1: create the PickupDeliveryDetail row first so we have a valid FK.
                int pickupDeliveryDetailID = _donationRequestManager.InsertPickupDeliveryDetail(
                    _accessToken.UserID,
                    txtStreetAddress.Text.Trim(),
                    txtCity.Text.Trim(),
                    txtState.Text.Trim(),
                    txtZipCode.Text.Trim(),
                    specialInstruction
                );

                // Step 2: insert the DonationRequest header, referencing the new detail ID.
                int newDonationRequestID = _donationRequestManager.InsertDonationRequest(
                    _accessToken.UserID,
                    txtStreetAddress.Text.Trim(),
                    txtCity.Text.Trim(),
                    txtState.Text.Trim(),
                    txtZipCode.Text.Trim(),
                    "Pending",
                    pickupDeliveryDetailID
                );

                // Step 3: insert each pending line item under the new request.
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
                    "Donation request submitted successfully. Request ID: " + newDonationRequestID,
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Resets all form fields and clears the pending line items
        ///          list after a successful donation request submission.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/22/2026
        /// What Was Changed: Merged txtSpecialInstruction reset from 04/05 branch
        ///                   with cmbPickupDelivery.SelectedItem = null and
        ///                   lblPickupDeliveryWarning reset from repo version.
        /// </summary>
        private void ResetForm()
        {
            txtStreetAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtState.Text = string.Empty;
            txtZipCode.Text = string.Empty;

            cmbPickupDelivery.SelectedItem = null;

            if (txtSpecialInstruction != null)
            {
                txtSpecialInstruction.Text = string.Empty;
            }

            _pendingLines.Clear();
            dgLineItems.ItemsSource = null;

            txtItemID.Text = _itemIDPlaceholder;
            txtItemID.Foreground = System.Windows.Media.Brushes.Gray;
            txtQuantity.Text = "1";
            chkPerishable.IsChecked = false;

            lblStreetAddressWarning.Visibility = Visibility.Collapsed;
            lblCityWarning.Visibility = Visibility.Collapsed;
            lblStateWarning.Visibility = Visibility.Collapsed;
            lblZipCodeWarning.Visibility = Visibility.Collapsed;
            lblPickupDeliveryWarning.Visibility = Visibility.Collapsed;
            lblLineItemsWarning.Visibility = Visibility.Collapsed;
        }
    }
}
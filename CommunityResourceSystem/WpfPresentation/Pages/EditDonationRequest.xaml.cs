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
using static System.Net.Mime.MediaTypeNames;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/26/2026
    /// Summary: A modified version of create donation request to work for 
    ///          editing an existing donation request a user has made
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class EditDonationRequest : Page
    {
        private IDonationRequestManager _donationRequestManager;
        private const string _itemIDPlaceholder = "Enter item name...";
        private PickupDeliveryDetail _originalDetail;
        private DonationRequest _originalDonationRequest;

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
        public EditDonationRequest(DonationRequest donationRequestToEdit)
        {
            InitializeComponent();
            _donationRequestManager = new DonationRequestManager();
            GetDataToEdit(donationRequestToEdit);
            FillInputs();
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
        public EditDonationRequest(IDonationRequestManager donationRequestManager, DonationRequest donationRequestToEdit)
        {
            InitializeComponent();
            _donationRequestManager = donationRequestManager;
            GetDataToEdit(donationRequestToEdit);
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Gets all of the data related to the donation request the user wants to edit
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void GetDataToEdit(DonationRequest donationRequest)
        {
            _originalDonationRequest = donationRequest;
            // Getting a copy of the items in the donation request
            List<DonationRequestLine> copiedItems = new List<DonationRequestLine>(_originalDonationRequest.RequestLines);
            // Setting the ItemSource to the copy rather than the original
            _pendingLines = copiedItems;
            dgLineItems.ItemsSource = _pendingLines;
            try
            {
                _originalDetail = _donationRequestManager.GetPickupDeliveryDetailByID(_originalDonationRequest.PickupDeliveryDetailsID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.InnerException.Message,
                                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Fills all the inputs with the donation request the user wants to edit
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void FillInputs()
        {
            txtStreetAddress.Text = _originalDonationRequest.StreetAddress;
            txtCity.Text = _originalDonationRequest.City;
            txtState.Text = _originalDonationRequest.State;
            txtZipCode.Text = _originalDonationRequest.ZipCode;
            txtStatus.Text = _originalDonationRequest.StatusID;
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
        /// Creator: Cooper Wilson
        /// Created: 02/26/2026
        /// Summary: Handles the Submit Request button click. Validates inputs,
        ///          then deletes old items, enters the new/edited ones,
        ///          updates the donation request, and finally updates
        ///          the pickup delivery detail tied to the donation request
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnSubmitDonationRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            try
            {
                // Delete any request lines and re-creating them rather than trying to update them
                _donationRequestManager.DeleteDonationRequestLines(_originalDonationRequest.RequestLines);

                // Insert each pending line item as the new donation request lines
                foreach (DonationRequestLine line in _pendingLines)
                {
                    _donationRequestManager.InsertDonationRequestLine(
                        _originalDonationRequest.DonationRequestID,
                        line.ItemID,
                        line.Quantity,
                        line.Perishable,
                        "Pending"
                    );
                }

                // Creating updated version of Donation Request
                DonationRequest updatedDonationRequest = new DonationRequest
                {
                    DonationRequestID = _originalDonationRequest.DonationRequestID,
                    UserID = _originalDonationRequest.UserID,
                    StreetAddress = txtStreetAddress.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = txtState.Text.Trim(),
                    ZipCode = txtZipCode.Text.Trim(),
                    StatusID = "Pending",
                    PickupDeliveryDetailsID = _originalDonationRequest.PickupDeliveryDetailsID,
                    RequestDate = DateTime.Now,
                    IsActive = true,
                };

                // Update donation request
                _donationRequestManager.UpdateDonationRequest(
                    updatedDonationRequest, _originalDonationRequest
                );

                // Creating updated version of pickup delivery detail
                PickupDeliveryDetail updatedDetail = new PickupDeliveryDetail
                {
                    PickupDeliveryDetailID = _originalDetail.PickupDeliveryDetailID,
                    UserID = _originalDetail.UserID,
                    Status = "Pending",
                    StreetAddress = txtStreetAddress.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = txtState.Text.Trim(),
                    ZipCode = txtZipCode.Text.Trim(),
                    SpecialInstruction = _originalDetail.SpecialInstruction,
                };

                // Update pickup delivery detail
                _donationRequestManager.UpdatePickupDeliveryDetail(updatedDetail, _originalDetail);


                MessageBox.Show(
                    "Donation request successfully edited",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                ResetForm();

                NavigationService.Navigate(new DonationRequestDetailView(_originalDonationRequest.DonationRequestID, _donationRequestManager));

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
            lblLineItemsWarning.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Returns to the previous page if the user clicks on the cancel button
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancelEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Moves an item into the input fields and removes it from the current item
        ///          to prepare it to be edited
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void dgLineItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(sender is DataGrid dataGrid)
            {
                var selectedItem = dataGrid.SelectedItem;
                if(selectedItem != null)
                {
                    DonationRequestLine line = (DonationRequestLine)selectedItem;
                    txtItemID.Text = line.ItemID;
                    txtQuantity.Text = line.Quantity.ToString();
                    if (line.Perishable)
                    {
                        chkPerishable.IsChecked = true;
                    }
                    else
                    {
                        chkPerishable.IsChecked = false;
                    }
                    _pendingLines.RemoveAll(item => item.ItemID == line.ItemID);
                    dgLineItems.ItemsSource = null;
                    dgLineItems.ItemsSource = _pendingLines;
                }
            }
        }
    }
}

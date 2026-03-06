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
    /// Creator: Mohmed Ahmed
    /// Created: 03/02/2026
    /// Summary: This class represents the interaction logic for CreateShipmentPage.xaml.
    ///          It allows authorized users to create a new shipment.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes: CreateShipmentPage Initial creation.
    /// </summary>
    public partial class CreateShipmentPage : Page
    {
        private IShipmentManager _shipmentManager;
        private IDonationRequestManager _donationRequestManager;
        private IShipperManager _shipperManager;
        private List<DonationRequest> _donationRequests;
        private List<Shipper> _shippers;
        private UserVM _accessToken;
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method initializes the page and sets up managers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: CreateShipmentPage Initial creation.
        /// </summary>
        public CreateShipmentPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            _shipmentManager = new ShipmentManager();
            _donationRequestManager = new DonationRequestManager();
            _shipperManager = new ShipperManager();   
            
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the page load event – loads requests and shippers for dropdowns.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: Page_Loaded Initial creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadRequests();
            LoadShippers();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method loads all available requests into the Request combobox.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: LoadRequests Initial creation.
        /// </summary>
        private void LoadRequests()
        {
            try
            {
                // Only load requests that are approved and not yet shipped? 
                // For simplicity, load all active requests.
                _donationRequests = _donationRequestManager.GetAllDonationRequests();
                cboRequest.ItemsSource = _donationRequests.Select(r => new
                {
                    RequestID = r.DonationRequestID,
                    DisplayText = $"#{r.DonationRequestID} - {r.StreetAddress}, {r.City}"
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load requests: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method loads all active shippers into the Shipper combobox.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: LoadShippers Initial creation.
        /// </summary>
        private void LoadShippers()
        {
            try
            {
                _shippers = _shipperManager.GetAllShippers(); 
                cboShipper.ItemsSource = _shippers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load shippers: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method combines the selected date, hour, minute, and AM/PM values into a nullable DateTime.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: GetDateTimeFromControls Initial creation.
        /// </summary>
        private DateTime? GetDateTimeFromControls(DatePicker datePicker, ComboBox hourBox, ComboBox minuteBox, ComboBox amPmBox)
        {
            if (datePicker.SelectedDate == null)
                return null;

            int hour = int.Parse((hourBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "12");
            int minute = int.Parse((minuteBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "0");
            bool isPm = (amPmBox.SelectedItem as ComboBoxItem)?.Content.ToString() == "PM";

            if (isPm && hour != 12) hour += 12;
            if (!isPm && hour == 12) hour = 0;

            return datePicker.SelectedDate.Value.Date.AddHours(hour).AddMinutes(minute);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Save button click – validates input and creates a new shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnSave_Click Initial creation.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (cboRequest.SelectedValue == null)
            {
                txtValidationMessage.Text = "Please select a request.";
                return;
            }
            if (cboShipper.SelectedValue == null)
            {
                txtValidationMessage.Text = "Please select a shipper.";
                return;
            }
            if (dpSendDate.SelectedDate == null)
            {
                txtValidationMessage.Text = "Please enter a send out date.";
                return;
            }

            // Build shipment object
            Shipment newShipment = new Shipment
            {
                UserID = GetCurrentUserId(),
                DonationRequestID = (int)cboRequest.SelectedValue,
                ShipperID = (int?)cboShipper.SelectedValue,
                Instructions = txtInstructions.Text.Trim(),
                IsActive = chkIsActive.IsChecked ?? true,
                SendOutTime = GetDateTimeFromControls(dpSendDate, cboSendHour, cboSendMinute, cboSendAmPm),
                LastRecordedTemp = string.IsNullOrWhiteSpace(txtLastTemp.Text) ? (decimal?)null : decimal.Parse(txtLastTemp.Text)
            };

            if (newShipment.SendOutTime.HasValue && newShipment.SendOutTime < DateTime.Now)
            {
                txtValidationMessage.Text = "SendOutTime cannot be in the past.";
                return;
            }
           
            try
            {
                int newId = _shipmentManager.AddShipment(newShipment);
                MessageBox.Show($"Shipment #{newId} created successfully.", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                txtValidationMessage.Text = "Error: " + ex.Message;
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method retrieves the current user's ID from the access token.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: GetCurrentUserId Initial creation.
        /// </summary>
        private string GetCurrentUserId()
        {
            try
            {
                if (_accessToken == null)
                    throw new InvalidOperationException("Access token is missing. User must be logged in.");

                return _accessToken.UserID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting current user ID: " + ex.Message,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Cancel button click – returns to the previous page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnCancel_Click Initial creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Back button click – returns to the previous page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnBack_Click Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
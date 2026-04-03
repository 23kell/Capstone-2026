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
using System.Printing;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.IO;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/02/2026
    /// Summary: This class represents the interaction logic for ShipmentDetailPage.xaml.
    ///          It allows authorized users to view and edit shipment details.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes:  ShipmentDetailPage Initial creation.
    /// </summary>
    public partial class ShipmentDetailPage : Page
    {
        private IShipmentManager _shipmentManager;
        private IDonationRequestManager _donationRequestManager;
        private IShipperManager _shipperManager;
        private ShipmentVM _currentShipment;
        private List<Shipper> _shippers;
        private List<DonationRequest> _donationRequests;
        private UserVM _accessToken;
        private bool _isEditMode = false;
        private DonationRequest _donationRequest;
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method initializes the page and loads shipment details for the given ID.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: ShipmentDetailPage Initial creation.
        /// </summary>
        public ShipmentDetailPage(int shipmentId, UserVM accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            _shipmentManager = new ShipmentManager();
            _donationRequestManager = new DonationRequestManager();
            _shipperManager = new ShipperManager();
            LoadShipmentDetails(shipmentId);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method retrieves the selected shipment details from the data source
        ///          and populates the form with shipment,request, and shipper information.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: LoadShipmentDetails Initial creation.
        /// </summary>
        private void LoadShipmentDetails(int shipmentId)
        {
            try
            {
                var shipments = _shipmentManager.GetAllShipments();
                _currentShipment = shipments.FirstOrDefault(s => s.ShipmentID == shipmentId);

                if (_currentShipment == null)
                {
                    MessageBox.Show("Shipment not found.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NavigateBack();
                    return;
                }

                // Load shippers for dropdown
                _shippers = _shipperManager.GetAllShippers();
                cboShipper.ItemsSource = _shippers;

                // Load the donation request associated with this shipment
                var allRequests = _donationRequestManager.GetAllDonationRequests();
                _donationRequest = allRequests.FirstOrDefault(r => r.DonationRequestID == _currentShipment.DonationRequestID);

                DisplayShipmentDetails();
                UpdateStatusButton();
                UpdateStatusDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading shipment details: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                NavigateBack();
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method displays the loaded shipment details in the form controls.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: DisplayShipmentDetails Initial creation.
        /// </summary>
        private void DisplayShipmentDetails()
        {
            // Basic info
            txtShipmentID.Text = _currentShipment.ShipmentID.ToString();
            txtRequester.Text = _currentShipment.RequesterFullName ?? "Unknown";
            txtRequestID.Text = _currentShipment.DonationRequestID.ToString();

            // Shipper
            cboShipper.SelectedValue = _currentShipment.ShipperID;

            // Send Out Date/Time
            if (_currentShipment.SendOutTime.HasValue)
            {
                dpSendDate.SelectedDate = _currentShipment.SendOutTime.Value.Date;
                SetTimeControls(_currentShipment.SendOutTime.Value, cboSendHour, cboSendMinute, cboSendAmPm);
            }

            // Received Date/Time
            if (_currentShipment.ReceivedTime.HasValue)
            {
                dpReceiveDate.SelectedDate = _currentShipment.ReceivedTime.Value.Date;
                SetTimeControls(_currentShipment.ReceivedTime.Value, cboReceiveHour, cboReceiveMinute, cboReceiveAmPm);
            }

            // Instructions & Temperature
            txtInstructions.Text = _currentShipment.Instructions ?? "";
            txtLastTemp.Text = _currentShipment.LastRecordedTemp?.ToString("F1") ?? "";

            /// Shipper info (right panel)
            txtShipperInfo.Text = $"Shipper: {_currentShipment.ShipperName ?? "Unknown"}";

            // Destination info (right panel) – using the loaded donation request
            if (_donationRequest != null)
            {
                txtDestination.Text = $"Ship To: {_donationRequest.StreetAddress}, {_donationRequest.City}, {_donationRequest.State} {_donationRequest.ZipCode}";
            }
            else
            {
                txtDestination.Text = "Ship To: Request not found";
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method sets the hour, minute, and AM/PM combo boxes based on a DateTime value.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: SetTimeControls Initial creation.
        /// </summary>
        private void SetTimeControls(DateTime dateTime, ComboBox hourBox, ComboBox minuteBox, ComboBox amPmBox)
        {
            int hour = dateTime.Hour;
            int minute = dateTime.Minute;
            string amPm = hour >= 12 ? "PM" : "AM";
            int displayHour = hour % 12;
            if (displayHour == 0) displayHour = 12;

            hourBox.Text = displayHour.ToString("00");
            minuteBox.Text = minute.ToString("00");
            amPmBox.Text = amPm;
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
        /// Summary: This method Updates the status display (txtStatus) based on the shipment's state.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: UpdateStatusDisplay Initial creation.
        /// </summary>
        private void UpdateStatusDisplay()
        {
            if (_currentShipment == null)
                return;

            string status;
            Brush color;

            if (!_currentShipment.IsActive)
            {
                status = "Inactive";
                color = Brushes.Gray;
            }
            else if (_currentShipment.ReceivedTime.HasValue)
            {
                status = "Delivered";
                color = Brushes.Green;
            }
            else if (_currentShipment.SendOutTime.HasValue)
            {
                status = "In Transit";
                color = Brushes.Orange;
            }
            else
            {
                status = "Pending";
                color = Brushes.Blue;
            }

            txtStatus.Text = status;
            txtStatus.Foreground = color;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method updates the toggle status button text and color based on IsActive.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: UpdateStatusButton Initial creation.
        /// </summary>
        private void UpdateStatusButton()
        {
            if (_currentShipment.IsActive)
            {
                btnToggleStatus.Content = "Deactivate";
                btnToggleStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54)); // Red
            }
            else
            {
                btnToggleStatus.Content = "Activate";
                btnToggleStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80)); // Green
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method enables or disables edit mode and updates button visibility.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: SetEditMode Initial creation.
        /// </summary>
        private void SetEditMode(bool isEditMode)
        {
            _isEditMode = isEditMode;

            if (isEditMode)
            {
                // Enable editing
                cboShipper.IsEnabled = true;
                dpSendDate.IsEnabled = true;
                cboSendHour.IsEnabled = true;
                cboSendMinute.IsEnabled = true;
                cboSendAmPm.IsEnabled = true;
                dpReceiveDate.IsEnabled = true;
                cboReceiveHour.IsEnabled = true;
                cboReceiveMinute.IsEnabled = true;
                cboReceiveAmPm.IsEnabled = true;
                txtInstructions.IsReadOnly = false;
                txtLastTemp.IsReadOnly = false;

                // Show save/cancel buttons
                btnEdit.Visibility = Visibility.Collapsed;
                btnSave.Visibility = Visibility.Visible;
                btnCancelEdit.Visibility = Visibility.Visible;
            }
            else
            {
                // Disable editing
                cboShipper.IsEnabled = false;
                dpSendDate.IsEnabled = false;
                cboSendHour.IsEnabled = false;
                cboSendMinute.IsEnabled = false;
                cboSendAmPm.IsEnabled = false;
                dpReceiveDate.IsEnabled = false;
                cboReceiveHour.IsEnabled = false;
                cboReceiveMinute.IsEnabled = false;
                cboReceiveAmPm.IsEnabled = false;
                txtInstructions.IsReadOnly = true;
                txtLastTemp.IsReadOnly = true;

                // Show edit button
                btnEdit.Visibility = Visibility.Visible;
                btnSave.Visibility = Visibility.Collapsed;
                btnCancelEdit.Visibility = Visibility.Collapsed;
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method validates the form inputs before saving.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: ValidateForm Initial creation.
        /// </summary>
        private bool ValidateForm()
        {
            txtValidationMessage.Text = "";

            if (cboShipper.SelectedValue == null)
            {
                txtValidationMessage.Text = "Please select a shipper.";
                return false;
            }

            if (dpSendDate.SelectedDate == null)
            {
                txtValidationMessage.Text = "Send Out Date is required.";
                return false;
            }

            DateTime? sendOut = GetDateTimeFromControls(dpSendDate, cboSendHour, cboSendMinute, cboSendAmPm);
            DateTime? received = GetDateTimeFromControls(dpReceiveDate, cboReceiveHour, cboReceiveMinute, cboReceiveAmPm);

            if (received.HasValue && received > DateTime.Now)
            {
                txtValidationMessage.Text = "Received time cannot be in the future.";
                return false;
            }

            if (sendOut.HasValue && received.HasValue && received < sendOut)
            {
                txtValidationMessage.Text = "Received time cannot be before send out time.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtLastTemp.Text) && !decimal.TryParse(txtLastTemp.Text, out _))
            {
                txtValidationMessage.Text = "Last Recorded Temperature must be a valid number.";
                return false;
            }

            return true;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Edit button click – enters edit mode.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnEdit_Click Initial creation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            SetEditMode(true);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Save button click – validates and updates the shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnSave_Click Initial creation.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                // Capture old shipment for concurrency
                Shipment oldShipment = new Shipment
                {
                    ShipmentID = _currentShipment.ShipmentID,
                    UserID = _currentShipment.UserID,
                    DonationRequestID = _currentShipment.DonationRequestID,
                    ShipperID = _currentShipment.ShipperID,
                    Instructions = _currentShipment.Instructions,
                    IsActive = _currentShipment.IsActive,
                    SendOutTime = _currentShipment.SendOutTime,
                    ReceivedTime = _currentShipment.ReceivedTime,
                    LastRecordedTemp = _currentShipment.LastRecordedTemp
                };

                // Build updated shipment
                Shipment updatedShipment = new Shipment
                {
                    ShipmentID = _currentShipment.ShipmentID,
                    UserID = _currentShipment.UserID,
                    DonationRequestID = _currentShipment.DonationRequestID,
                    ShipperID = (int?)cboShipper.SelectedValue,
                    Instructions = txtInstructions.Text.Trim(),
                    IsActive = _currentShipment.IsActive, // unchanged during edit
                    SendOutTime = GetDateTimeFromControls(dpSendDate, cboSendHour, cboSendMinute, cboSendAmPm),
                    ReceivedTime = GetDateTimeFromControls(dpReceiveDate, cboReceiveHour, cboReceiveMinute, cboReceiveAmPm),
                    LastRecordedTemp = string.IsNullOrWhiteSpace(txtLastTemp.Text) ? (decimal?)null : decimal.Parse(txtLastTemp.Text)
                };

                bool result = _shipmentManager.EditShipment(updatedShipment, oldShipment);

                if (result)
                {
                    MessageBox.Show("Shipment updated successfully!", "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    // Reload shipment details
                    LoadShipmentDetails(_currentShipment.ShipmentID);
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("Failed to update shipment. The record may have been modified by another user.",
                                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating shipment: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Cancel button click – discards changes and exits edit mode.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnCancelEdit_Click Initial creation.
        /// </summary>
        private void btnCancelEdit_Click(object sender, RoutedEventArgs e)
        {
            // Restore original values
            DisplayShipmentDetails();
            SetEditMode(false);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Toggle Status button click – activates or deactivates the shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnToggleStatus_Click Initial creation.
        /// </summary>
        private void btnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string message = _currentShipment.IsActive
                    ? "Are you sure you want to deactivate this shipment?"
                    : "Are you sure you want to activate this shipment?";

                MessageBoxResult result = MessageBox.Show(message, "Confirm Status Change",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success;
                    if (_currentShipment.IsActive)
                        success = _shipmentManager.DeactivateShipment(_currentShipment.ShipmentID);
                    else
                        success = _shipmentManager.ReactivateShipment(_currentShipment.ShipmentID);

                    if (success)
                    {
                        LoadShipmentDetails(_currentShipment.ShipmentID);
                        MessageBox.Show("Shipment status updated successfully!", "Success",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update shipment status.", "Error",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing shipment status: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the View Request button click – navigates to the request details page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnViewRequest_Click Initial creation.
        /// </summary>
        private void btnViewRequest_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to request details page (if exists)
            MessageBox.Show($"View Request #{_currentShipment.DonationRequestID} details - Not implemented.", "Info",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method navigates back to the previous page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: NavigateBack Initial creation.
        /// </summary>
        private void NavigateBack()
        {
            NavigationService?.GoBack();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method handles the Back button click – navigates back.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: btnBack_Click Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: This method handles the Print button click
        ///          generates the shipment document and navigates to the print preview page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/16/2026
        /// Changes: btnPrint_Click Initial creation.
        /// </summary>
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FlowDocument doc = CreatePrintDocument();

                NavigationService?.Navigate(new PrintPreview(doc));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening preview: " + ex.Message);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: This method creates a formatted FlowDocument representing
        ///          the shipment label for printing.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/16/2026
        /// Changes: CreatePrintDocument Initial creation.
        /// </summary>
        private FlowDocument CreatePrintDocument()
        {
            FlowDocument doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 12,
                PagePadding = new Thickness(40)
            };

            // ================= HEADER =================
            var header = new Paragraph
            {
                TextAlignment = TextAlignment.Center
            };

            header.Inlines.Add(new Bold(new Run("COMMUNITY SUPPORT SHIPPING SYSTEM\n")));
            header.Inlines.Add(new Run("Shipping Label\n\n"));
            header.Inlines.Add(new Run($"Date: {DateTime.Now:g}\n"));

            doc.Blocks.Add(header);

            // ================= SUMMARY TABLE =================
            Table summaryTable = new Table();
            summaryTable.Columns.Add(new TableColumn());
            summaryTable.Columns.Add(new TableColumn());

            TableRowGroup summaryGroup = new TableRowGroup();

            summaryGroup.Rows.Add(CreateRow("Shipment ID:", _currentShipment.ShipmentID.ToString()));
            summaryGroup.Rows.Add(CreateRow("Status:", txtStatus.Text));
            summaryGroup.Rows.Add(CreateRow("Shipper:", _currentShipment.ShipperName ?? "N/A"));

            summaryTable.RowGroups.Add(summaryGroup);
            doc.Blocks.Add(summaryTable);

            // ================= FROM SECTION =================
            doc.Blocks.Add(CreateSectionHeader("FROM"));

            doc.Blocks.Add(new Paragraph(new Run(
                "Community Support Organization\n"
            )));

            // ================= TO SECTION =================
            doc.Blocks.Add(CreateSectionHeader("TO (DESTINATION)"));

            if (_donationRequest != null)
            {
                doc.Blocks.Add(new Paragraph(new Run(
                    $"{_currentShipment.RequesterFullName}\n" +
                    $"{_donationRequest.StreetAddress}\n" +
                    $"{_donationRequest.City}, {_donationRequest.State} {_donationRequest.ZipCode}"
                )));
            }

            // ================= DETAILS =================
            doc.Blocks.Add(CreateSectionHeader("SHIPMENT DETAILS"));

            Table detailsTable = new Table();
            detailsTable.Columns.Add(new TableColumn());
            detailsTable.Columns.Add(new TableColumn());

            TableRowGroup detailsGroup = new TableRowGroup();

            detailsGroup.Rows.Add(CreateRow("Send Out:",
                _currentShipment.SendOutTime?.ToString("g") ?? "N/A"));

            detailsGroup.Rows.Add(CreateRow("Received:",
                _currentShipment.ReceivedTime?.ToString("g") ?? "N/A"));

            detailsGroup.Rows.Add(CreateRow("Temperature:",
                _currentShipment.LastRecordedTemp?.ToString("F1") + " °C" ?? "N/A"));

            detailsTable.RowGroups.Add(detailsGroup);
            doc.Blocks.Add(detailsTable);

            // ================= INSTRUCTIONS =================
            doc.Blocks.Add(CreateSectionHeader("INSTRUCTIONS"));

            doc.Blocks.Add(new Paragraph(new Run(
                string.IsNullOrWhiteSpace(_currentShipment.Instructions)
                ? "None"
                : _currentShipment.Instructions
            )));

            // ================= SIGNATURE =================
            doc.Blocks.Add(new Paragraph(new Run("\n\nSignature: __________________________"))
            {
                Margin = new Thickness(0, 30, 0, 0)
            });

            return doc;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: This method creates a table row with a label and value
        ///          for use in the print document.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/16/2026
        /// Changes: CreateRow Initial creation.
        /// </summary>
        private TableRow CreateRow(string label, string value)
        {
            TableRow row = new TableRow();

            row.Cells.Add(new TableCell(new Paragraph(new Bold(new Run(label)))));
            row.Cells.Add(new TableCell(new Paragraph(new Run(value))));

            return row;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: This method creates a formatted section header for the print document.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/16/2026
        /// Changes: CreateSectionHeader Initial creation.
        /// </summary>
        private Paragraph CreateSectionHeader(string text)
        {
            return new Paragraph(new Bold(new Run(text)))
            {
                Margin = new Thickness(0, 20, 0, 5),
                TextDecorations = TextDecorations.Underline
            };
        }
    }
}

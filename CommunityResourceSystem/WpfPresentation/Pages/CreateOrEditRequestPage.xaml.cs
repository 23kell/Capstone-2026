using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for CreateOrEditRequestPage.xaml
    /// </summary>
    public partial class CreateOrEditRequestPage : Page
    {
        private readonly IRequestManager _requestManager;
        private readonly string _currentUserId;
        private readonly Request _editingRequest;

        /// <summary>
        /// Constructor for "Create Request" mode.
        /// Initializes the page, creates the request manager, sets the current user,
        /// and configures default UI values (today's dates and create button text).
        /// </summary>
        /// <param name="currentUserId">The ID of the currently logged-in user.</param>
        public CreateOrEditRequestPage(string currentUserId)
        {
            InitializeComponent();
            _requestManager = new RequestManager();
            _currentUserId = currentUserId;
            _editingRequest = null;

            dpStart.SelectedDate = DateTime.Today;
            dpEnd.SelectedDate = DateTime.Today;
            txtHeader.Text = "Create Request";
            btnSave.Content = "Create";
        }

        /// <summary>
        /// Constructor for "Edit Request" mode.
        /// Initializes the page, sets the request being edited, updates header/button text,
        /// and pre-populates the UI controls with the request's existing values.
        /// </summary>
        /// <param name="currentUserId">The ID of the currently logged-in user.</param>
        /// <param name="requestToEdit">The request to edit.</param>
        public CreateOrEditRequestPage(string currentUserId, Request requestToEdit)
        {
            InitializeComponent();
            _requestManager = new RequestManager();
            _currentUserId = currentUserId;
            _editingRequest = requestToEdit;

            txtHeader.Text = $"Edit Request #{_editingRequest.RequestID}";
            btnSave.Content = "Save Changes";

            
            SelectComboValue(cmbType, _editingRequest.RequestTypeID);
            txtDescription.Text = _editingRequest.RequestDescription ?? "";

            dpStart.SelectedDate = _editingRequest.StartDateTime.Date;
            txtStartTime.Text = _editingRequest.StartDateTime.ToString("h:mm tt");

            txtStartAddress.Text = _editingRequest.StartAddress ?? "";

            dpEnd.SelectedDate = _editingRequest.EndDateTime.Date;
            txtEndTime.Text = _editingRequest.EndDateTime.ToString("h:mm tt");

            txtEndAddress.Text = _editingRequest.EndAddress ?? "";
        }

        /// <summary>
        /// Cancel button click handler.
        /// Navigates back to the previous page without saving changes.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// Save button click handler.
        /// Reads user input from the form, combines date and time values, and either:
        /// - Creates a new request (create mode), or
        /// - Updates the existing request (edit mode).
        /// Displays success/failure messages and returns to the previous page when done.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var requestType = (cmbType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                var desc = txtDescription.Text.Trim();
                var startAddr = txtStartAddress.Text.Trim();
                var endAddr = txtEndAddress.Text.Trim();

                DateTime start = CombineDateAndTime(dpStart.SelectedDate, txtStartTime.Text);
                DateTime end = CombineDateAndTime(dpEnd.SelectedDate, txtEndTime.Text);

                if (_editingRequest == null)
                {
                    var newReq = new Request
                    {
                        UserID = _currentUserId,
                        VolunteerID = 1000000,
                        RequestTypeID = requestType,
                        RequestDescription = desc,
                        StartDateTime = start,
                        StartAddress = startAddr,
                        EndDateTime = end,
                        EndAddress = endAddr,
                        CreatedBy = 0
                    };

                    int newId = _requestManager.CreateRequest(newReq);
                    MessageBox.Show($"Request created successfully!\n\nNew Request ID: {newId}",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _editingRequest.RequestTypeID = requestType;
                    _editingRequest.RequestDescription = desc;
                    _editingRequest.StartDateTime = start;
                    _editingRequest.StartAddress = startAddr;
                    _editingRequest.EndDateTime = end;
                    _editingRequest.EndAddress = endAddr;
                    _editingRequest.ModifiedBy = 0;

                    bool updated = _requestManager.UpdateRequest(_editingRequest);
                    if (!updated)
                    {
                        MessageBox.Show("Update failed. The request may be cancelled or no longer active.",
                            "Not Updated", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBox.Show("Request updated successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Combines a selected date and a user-entered time string into a single DateTime value.
        /// Accepts common time formats (e.g., "2:30 PM", "02:30 PM", "14:30").
        /// Throws an ArgumentException if the date is missing or the time text is invalid.
        /// </summary>
        /// <param name="date">The selected date portion.</param>
        /// <param name="timeText">The time text entered by the user.</param>
        /// <returns>A DateTime containing the combined date and time.</returns>
        private static DateTime CombineDateAndTime(DateTime? date, string timeText)
        {
            if (date == null) throw new ArgumentException("Please select a date.");

            string t = (timeText ?? "").Trim();
            if (string.IsNullOrWhiteSpace(t)) throw new ArgumentException("Please enter a time.");

            
            string[] formats = { "h:mm tt", "hh:mm tt", "H:mm", "HH:mm" };

            if (!DateTime.TryParseExact(t, formats, CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces, out DateTime timePart))
            {
                
                if (!DateTime.TryParse(t, out timePart))
                {
                    throw new ArgumentException("Invalid time format. Use e.g. 2:30 PM or 14:30.");
                }
            }

            return date.Value.Date.Add(timePart.TimeOfDay);
        }

        /// <summary>
        /// Selects an item in a ComboBox whose displayed content matches the provided value.
        /// Comparison is case-insensitive. If no match is found, the selection remains unchanged.
        /// </summary>
        /// <param name="combo">The ComboBox to set the selected item for.</param>
        /// <param name="value">The string value to match against ComboBoxItem content.</param>
        private static void SelectComboValue(ComboBox combo, string value)
        {
            foreach (var item in combo.Items)
            {
                if (item is ComboBoxItem cbi &&
                    string.Equals(cbi.Content?.ToString(), value, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }
    }
}

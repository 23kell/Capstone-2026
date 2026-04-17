using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// Alias to resolve ambiguity between DataDomain.UserVM and any other UserVM
using UserVM = DataDomain.UserVM;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/16/2026
    /// Summary: Code-behind for Schedule Drop-off page. Allows donors to schedule
    ///          a time to drop off their donations at a warehouse/service provider.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/16/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class pgScheduleDropOff : Page
    {
        private UserVM _user;
        private MainWindow _mainWindow;
        private IDonationDropOffTimeManager _dropOffTimeManager;
        private IServiceProviderManager _serviceProviderManager;
        private IDonationManager _donationManager;
        private INotificationManager _notificationManager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Constructor for the schedule drop-off page.
        /// </summary>
        /// <param name="user">The current user scheduling the drop-off</param>
        /// <param name="mainWindow">The main window for navigation</param>
        public pgScheduleDropOff(UserVM user, MainWindow mainWindow)
        {
            InitializeComponent();
            _user = user;
            _mainWindow = mainWindow;
            _dropOffTimeManager = new DonationDropOffTimeManager();
            _serviceProviderManager = new ServiceProviderManager();
            _donationManager = new DonationManager();
            _notificationManager = new NotificationManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Page loaded event handler - initializes form data.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadWarehouses();
                LoadTimeSlots();
                LoadUserDonations();
                SetupDatePicker();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading page: " + ex.Message, "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Loads warehouse/service provider locations into the combo box.
        /// </summary>
        private void LoadWarehouses()
        {
            try
            {
                var providers = _serviceProviderManager.GetAllServiceProviders();
                
                cmbWarehouse.ItemsSource = providers;
                cmbWarehouse.DisplayMemberPath = "OrganizationName";
                cmbWarehouse.SelectedValuePath = "ProviderID";

                if (providers.Count == 0)
                {
                    MessageBox.Show("No warehouse locations available. Please contact support.", 
                        "No Locations", MessageBoxButton.OK, MessageBoxImage.Warning);
                    btnSubmit.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load warehouse locations: " + ex.Message, 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                btnSubmit.IsEnabled = false;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Loads available time slots into the combo boxes.
        /// </summary>
        private void LoadTimeSlots()
        {
            // Generate time slots from 8 AM to 6 PM in 30-minute increments
            var timeSlots = new List<TimeSlot>();
            
            for (int hour = 8; hour < 18; hour++)
            {
                timeSlots.Add(new TimeSlot { Display = $"{hour}:00", Time = new TimeSpan(hour, 0, 0) });
                timeSlots.Add(new TimeSlot { Display = $"{hour}:30", Time = new TimeSpan(hour, 30, 0) });
            }
            // Add 6:00 PM as final end time option
            timeSlots.Add(new TimeSlot { Display = "18:00", Time = new TimeSpan(18, 0, 0) });

            cmbStartTime.ItemsSource = timeSlots;
            cmbStartTime.DisplayMemberPath = "Display";
            cmbStartTime.SelectedValuePath = "Time";

            cmbEndTime.ItemsSource = timeSlots;
            cmbEndTime.DisplayMemberPath = "Display";
            cmbEndTime.SelectedValuePath = "Time";

            // Set default selection
            cmbStartTime.SelectedIndex = 2; // 9:00 AM
            cmbEndTime.SelectedIndex = 6;  // 11:00 AM
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Loads the user's existing donations for optional linking.
        /// </summary>
        private void LoadUserDonations()
        {
            try
            {
                if (_user?.UserID == null) return;

                var donations = _donationManager.GetAllDonations()
                    .Where(d => d.UserID == _user.UserID && d.Active && d.Status != "Completed")
                    .ToList();

                var displayList = new List<DonationDisplayItem>
                {
                    new DonationDisplayItem { DonationID = null, DisplayText = "-- Select a donation (optional) --" }
                };

                foreach (var donation in donations)
                {
                    displayList.Add(new DonationDisplayItem
                    {
                        DonationID = donation.DonationID,
                        DisplayText = $"{donation.DonationID} - {donation.DonationDescription?.Split('\n').FirstOrDefault() ?? "No description"} ({donation.DonationDate:MM/dd/yyyy})"
                    });
                }

                cmbDonation.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Could not load donations: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Helper class for donation display in combo box.
        /// </summary>
        private class DonationDisplayItem
        {
            public string? DonationID { get; set; }
            public string DisplayText { get; set; } = string.Empty;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Sets up the date picker with constraints.
        /// </summary>
        private void SetupDatePicker()
        {
            dpDropOffDate.DisplayDateStart = DateTime.Today.AddDays(1);
            dpDropOffDate.DisplayDateEnd = DateTime.Today.AddDays(30);
            dpDropOffDate.SelectedDate = DateTime.Today.AddDays(1);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Date picker selection changed event - updates summary.
        /// </summary>
        private void dpDropOffDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSummary();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Start time selection changed event - ensures end time is after start.
        /// </summary>
        private void cmbStartTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStartTime.SelectedItem is TimeSlot startSlot && cmbEndTime.SelectedItem is TimeSlot endSlot)
            {
                // If end time is before or equal to start time, adjust it
                if (endSlot.Time <= startSlot.Time)
                {
                    // Find the next available slot after start time
                    var timeSlots = cmbEndTime.ItemsSource as List<TimeSlot>;
                    if (timeSlots != null)
                    {
                        var nextSlot = timeSlots.FirstOrDefault(t => t.Time > startSlot.Time);
                        if (nextSlot != null)
                        {
                            cmbEndTime.SelectedItem = nextSlot;
                        }
                    }
                }
            }
            UpdateSummary();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Updates the summary panel with current selections.
        /// </summary>
        private void UpdateSummary()
        {
            // Update location summary
            if (cmbWarehouse.SelectedItem is ServiceProvider provider)
            {
                txtSummaryLocation.Text = $"{provider.OrganizationName}\n{provider.Address}, {provider.City}, {provider.State} {provider.ZipCode}";
            }
            else
            {
                txtSummaryLocation.Text = "Not selected";
            }

            // Update date/time summary
            if (dpDropOffDate.SelectedDate.HasValue && cmbStartTime.SelectedItem is TimeSlot start && cmbEndTime.SelectedItem is TimeSlot end)
            {
                txtSummaryDateTime.Text = $"{dpDropOffDate.SelectedDate.Value:dddd, MMMM d, yyyy}\n{start.Display} - {end.Display}";
            }
            else
            {
                txtSummaryDateTime.Text = "Not scheduled";
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Submit button click handler - creates the drop-off time.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (cmbWarehouse.SelectedItem == null)
                {
                    MessageBox.Show("Please select a warehouse location.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbWarehouse.Focus();
                    return;
                }

                if (!dpDropOffDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Please select a drop-off date.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpDropOffDate.Focus();
                    return;
                }

                if (cmbStartTime.SelectedItem == null || cmbEndTime.SelectedItem == null)
                {
                    MessageBox.Show("Please select both start and end times.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get selected values
                var provider = cmbWarehouse.SelectedItem as ServiceProvider;
                var startSlot = cmbStartTime.SelectedItem as TimeSlot;
                var endSlot = cmbEndTime.SelectedItem as TimeSlot;
                var donationItem = cmbDonation.SelectedItem as DonationDisplayItem;

                // Validate time range
                if (endSlot.Time <= startSlot.Time)
                {
                    MessageBox.Show("End time must be after start time.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create the drop-off time object
                var dropOffTime = new DonationDropOffTime
                {
                    DropOffTimeID = GenerateDropOffTimeId(),
                    UserID = _user.UserID,
                    DonationID = donationItem?.DonationID,
                    DropOffDate = dpDropOffDate.SelectedDate.Value,
                    DropOffStartTime = startSlot.Time,
                    DropOffEndTime = endSlot.Time,
                    Status = "Booked",
                    Notes = txtNotes.Text?.Trim(),
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                // Save to database
                bool success = _dropOffTimeManager.AddDropOffTime(dropOffTime);

                if (success)
                {
                    // Send notification
                    try
                    {
                        _notificationManager.CreateCustomNotification(
                            _user.UserID,
                            "Drop-off Scheduled",
                            $"Your donation drop-off has been scheduled for {dropOffTime.DropOffDate:MMMM d, yyyy} at {provider.OrganizationName}.",
                            "DropOff");
                    }
                    catch { /* Notification failure shouldn't block success */ }

                    MessageBox.Show(
                        $"Your drop-off has been scheduled successfully!\n\n" +
                        $"Location: {provider.OrganizationName}\n" +
                        $"Date: {dropOffTime.DropOffDate:dddd, MMMM d, yyyy}\n" +
                        $"Time: {startSlot.Display} - {endSlot.Display}\n\n" +
                        $"Please arrive within your selected time window and bring a valid ID.",
                        "Drop-off Scheduled",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Navigate back or to confirmation page
                    _mainWindow.FeatureFrame.Navigate(new pgManageDonations(_mainWindow));
                }
                else
                {
                    MessageBox.Show("Failed to schedule drop-off. Please try again.", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error scheduling drop-off: " + ex.Message + "\n\nInner: " + ex.InnerException?.Message, "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Cancel button click handler - navigates back.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_mainWindow.FeatureFrame.CanGoBack)
            {
                _mainWindow.FeatureFrame.GoBack();
            }
            else
            {
                _mainWindow.FeatureFrame.Navigate(new HomePage(_user));
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Generates a unique drop-off time ID.
        /// </summary>
        private string GenerateDropOffTimeId()
        {
            return $"DOT-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Helper class for time slot display.
        /// </summary>
        private class TimeSlot
        {
            public string Display { get; set; } = string.Empty;
            public TimeSpan Time { get; set; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayer;
using System.ComponentModel.DataAnnotations;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Unified page for Creating, Modifying, and Deactivating Walk-in Service Periods.
    ///          Combines CRS-SP-13 (Create), CRS-SP-17 (Modify), CRS-SP-18 (Deactivate).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ManageWalkInPeriodPage : Page
    {
        private IWalkInPeriodManager _walkInPeriodManager;
        private IServiceProviderManager _serviceProviderManager;
        private string _providerID;
        private string _periodID;
        private WalkInPeriod _originalPeriod;
        private bool _isUpdateMode;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: CREATE mode constructor. Initializes the page for creating a new
        ///          walk-in service period for the specified provider.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ManageWalkInPeriodPage(string providerID)
        {
            InitializeComponent();
            _walkInPeriodManager = new WalkInPeriodManager();
            _serviceProviderManager = new ServiceProviderManager();
            _providerID = providerID;
            _isUpdateMode = false;
            InitializeTimeDropdowns();
            ConfigureForCreateMode();
            PreFillFromProviderProfile();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: UPDATE mode constructor. Initializes the page for modifying an existing
        ///          walk-in service period, with access to deactivation controls.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ManageWalkInPeriodPage(string providerID, string periodID)
        {
            InitializeComponent();
            _walkInPeriodManager = new WalkInPeriodManager();
            _providerID = providerID;
            _periodID = periodID;
            _isUpdateMode = true;
            InitializeTimeDropdowns();
            ConfigureForUpdateMode();
            LoadPeriodData();
        }

        #region Initialization

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Populates the hour, minute, and AM/PM dropdown controls for both
        ///          start time and end time, then sets default selections.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void InitializeTimeDropdowns()
        {
            for (int h = 1; h <= 12; h++)
            {
                string hourText = h.ToString("D2");
                cmbStartHour.Items.Add(new ComboBoxItem { Content = hourText });
                cmbEndHour.Items.Add(new ComboBoxItem { Content = hourText });
            }
            foreach (string m in new[] { "00", "15", "30", "45" })
            {
                cmbStartMinute.Items.Add(new ComboBoxItem { Content = m });
                cmbEndMinute.Items.Add(new ComboBoxItem { Content = m });
            }
            cmbStartAmPm.Items.Add(new ComboBoxItem { Content = "AM" });
            cmbStartAmPm.Items.Add(new ComboBoxItem { Content = "PM" });
            cmbEndAmPm.Items.Add(new ComboBoxItem { Content = "AM" });
            cmbEndAmPm.Items.Add(new ComboBoxItem { Content = "PM" });

            // Defaults
            cmbStartHour.SelectedIndex = 8;  // 09
            cmbStartMinute.SelectedIndex = 0;
            cmbStartAmPm.SelectedIndex = 0;  // AM
            cmbEndHour.SelectedIndex = 4;    // 05
            cmbEndMinute.SelectedIndex = 0;
            cmbEndAmPm.SelectedIndex = 1;    // PM
            cmbWalkInServiceType.SelectedIndex = 0;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Configures the page UI for create mode by setting the page title,
        ///          hiding update-only panels, and styling the submit button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ConfigureForCreateMode()
        {
            txtPageTitle.Text = "Create New Walk-in Service Period";
            this.Title = "Create Walk-in Period";
            bdrInfoBanner.Visibility = Visibility.Collapsed;
            bdrModificationReason.Visibility = Visibility.Collapsed;
            bdrDeactivation.Visibility = Visibility.Collapsed;
            btnSubmit.Content = "Create Walk-in Period";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/16/2026
        /// Summary: Pre-fills Location and Contact and Service Specialties fields
        ///          from the provider's existing profile. Fields remain editable
        ///          so providers can override for specific walk-in periods.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/16/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PreFillFromProviderProfile()
        {
            try
            {
                var provider = _serviceProviderManager.GetServiceProviderById(_providerID);
                if (Object.Equals(provider, null))
                {
                    return;
                }

                // Location & Contact
                txtAppointmentLocation.Text = provider.Address ?? "";
                txtCity.Text = provider.City ?? "";
                txtState.Text = provider.State ?? "";
                txtZipCode.Text = provider.ZipCode ?? "";
                txtPhone.Text = provider.PhoneNumber ?? "";
                txtEmail.Text = provider.Email ?? "";
                txtWebsite.Text = provider.Website ?? "";

                // Service Description
                if (!string.IsNullOrWhiteSpace(provider.Description))
                {
                    txtServiceDescription.Text = provider.Description;
                }

                // Service Specialties / Areas Offered
                if (!string.IsNullOrWhiteSpace(provider.ServiceAreas))
                {
                    txtServiceAreas.Text = provider.ServiceAreas;
                }

                // Eligibility & Requirements
                if (!string.IsNullOrWhiteSpace(provider.EligibilityRequirements))
                {
                    txtEligibilityRequirements.Text = provider.EligibilityRequirements;
                }

                // What to Expect
                if (!string.IsNullOrWhiteSpace(provider.BeforeInstructions))
                {
                    txtBeforeInstructions.Text = provider.BeforeInstructions;
                }
                if (!string.IsNullOrWhiteSpace(provider.DuringInstructions))
                {
                    txtDuringInstructions.Text = provider.DuringInstructions;
                }
                if (!string.IsNullOrWhiteSpace(provider.AfterInstructions))
                {
                    txtAfterInstructions.Text = provider.AfterInstructions;
                }

                // Access Method & Contact
                chkOnlineBooking.IsChecked = provider.OnlineBooking;
                chkPhoneCheckIn.IsChecked = provider.PhoneCheckIn;
                chkOnlineQueueSystem.IsChecked = provider.OnlineQueueSystem;
                if (!string.IsNullOrWhiteSpace(provider.RecommendedArrivalWindow))
                {
                    txtRecommendedArrival.Text = provider.RecommendedArrivalWindow;
                }
            }
            catch (Exception ex)
            {
                // Non-fatal: if we can't pre-fill, the user can still enter data manually
                System.Diagnostics.Debug.WriteLine(
                    $"Could not pre-fill from provider profile: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Configures the page UI for update mode by setting the page title,
        ///          showing the info banner, modification reason, and deactivation panels,
        ///          and styling the submit button for save changes.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ConfigureForUpdateMode()
        {
            txtPageTitle.Text = "Modify Walk-in Period";
            this.Title = "Modify Walk-in Period";
            bdrInfoBanner.Visibility = Visibility.Visible;
            bdrInfoBanner.Background = new SolidColorBrush(Color.FromRgb(255, 243, 205));
            bdrInfoBanner.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 230, 150));
            txtBannerMessage.Text = "⚠ Active Period Update - This walk-in period is currently active with clients in queue. Modifying it will notify affected clients.";
            txtBannerMessage.Foreground = new SolidColorBrush(Color.FromRgb(133, 100, 4));
            bdrModificationReason.Visibility = Visibility.Visible;
            bdrDeactivation.Visibility = Visibility.Visible;
            btnSubmit.Content = "Save Changes";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69));
        }

        #endregion

        #region Data Loading (UPDATE mode)

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Loads the existing walk-in period data from the logic layer using the
        ///          periodID, updates the info banner, and populates the form fields.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadPeriodData()
        {
            try
            {
                _originalPeriod = _walkInPeriodManager.GetWalkInPeriodById(_periodID);
                txtBannerPeriodID.Text = _originalPeriod.PeriodID;
                txtBannerStatus.Text = $"| Status: {(_originalPeriod.Active ? "Active" : "Inactive")} | Capacity: {_originalPeriod.CurrentClients}/{_originalPeriod.MaxCapacity}";
                PopulateForm();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show($"Error:\n\n{ioex.Message}", "Period Not Found",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                NavigateBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading period:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Populates all form controls with data from the loaded original period,
        ///          including service type, schedule, capacity, location, service areas,
        ///          instructions, access methods, and special requirements.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PopulateForm()
        {
            if (Object.Equals(_originalPeriod, null))
            {
                return;
            }

            // Service type dropdown
            SetComboBoxSelection(cmbWalkInServiceType, _originalPeriod.WalkInServiceType);

            // Date
            dpServiceDate.SelectedDate = _originalPeriod.ServiceDate;

            // Time
            SetTimeControls(_originalPeriod.StartTime, cmbStartHour, cmbStartMinute, cmbStartAmPm);
            SetTimeControls(_originalPeriod.EndTime, cmbEndHour, cmbEndMinute, cmbEndAmPm);

            // Capacity
            txtMaxCapacity.Text = _originalPeriod.MaxCapacity.ToString();
            txtSimultaneousClients.Text = _originalPeriod.SimultaneousClients.ToString();
            SetComboBoxSelection(cmbUrgencyLevel, _originalPeriod.UrgencyLevel);

            // Service Description
            txtServiceName.Text = _originalPeriod.ServiceName;
            txtServiceDescription.Text = _originalPeriod.ServiceDescription;

            // Location
            txtAppointmentLocation.Text = _originalPeriod.AppointmentLocation;
            txtCity.Text = _originalPeriod.City;
            txtState.Text = _originalPeriod.State;
            txtZipCode.Text = _originalPeriod.ZipCode;
            txtPhone.Text = _originalPeriod.Phone;
            txtEmail.Text = _originalPeriod.Email;
            txtWebsite.Text = _originalPeriod.Website;

            // Service Areas & Requirements
            txtServiceAreas.Text = _originalPeriod.ServiceAreas;
            txtEligibilityRequirements.Text = _originalPeriod.EligibilityRequirements;

            // What to Expect
            txtBeforeInstructions.Text = _originalPeriod.BeforeInstructions;
            txtDuringInstructions.Text = _originalPeriod.DuringInstructions;
            txtAfterInstructions.Text = _originalPeriod.AfterInstructions;

            // Access Methods
            chkOnlineBooking.IsChecked = _originalPeriod.OnlineBooking;
            chkPhoneCheckIn.IsChecked = _originalPeriod.PhoneCheckIn;
            chkOnlineQueueSystem.IsChecked = _originalPeriod.OnlineQueueSystem;
            txtRecommendedArrival.Text = _originalPeriod.RecommendedArrivalWindow;

            // Special Requirements
            txtSpecialRequirements.Text = _originalPeriod.SpecialRequirements;
        }

        #endregion

        #region Submit Handler

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Routes the submit button click to either the create or update
        ///          operation based on the current page mode.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (_isUpdateMode)
            {
                PerformUpdate();
            }
            else
            {
                PerformCreate();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Implements CRS-SP-13 Create Walk-in Period. Collects form data,
        ///          calls the logic layer to create the period, displays a success message,
        ///          and navigates to the detail page for the newly created period.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PerformCreate()
        {
            try
            {
                var period = CollectFormData();
                period.ProviderID = _providerID;
                var created = _walkInPeriodManager.CreateWalkInPeriod(period);

                MessageBox.Show(
                    $"Walk-in period '{created.ServiceName}' created successfully!\n\nPeriod ID: {created.PeriodID}",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Navigate to detail page, then remove the create page from back stack
                // so "Back to List" returns to the list page, not this form
                var detailPage = new WalkInPeriodDetailPage(created.PeriodID);
                this.NavigationService.Navigated += OnNavigatedRemoveBackEntry;
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show($"Validation Error:\n\n{vex.Message}", "Validation Failed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating period:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Implements CRS-SP-17 Modify Walk-in Period. Collects form data,
        ///          preserves the original PeriodID and ProviderID, calls the logic layer
        ///          to update the period, and navigates to the detail page on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PerformUpdate()
        {
            try
            {
                var updatedPeriod = CollectFormData();
                updatedPeriod.PeriodID = _originalPeriod.PeriodID;
                updatedPeriod.ProviderID = _originalPeriod.ProviderID;
                updatedPeriod.ModificationReason = txtModificationReason.Text.Trim();

                var result = _walkInPeriodManager.UpdateWalkInPeriod(_originalPeriod, updatedPeriod);

                MessageBox.Show(
                    $"Walk-in period '{result.ServiceName}' updated successfully!",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                var detailPage = new WalkInPeriodDetailPage(result.PeriodID);
                this.NavigationService.Navigated += OnNavigatedRemoveBackEntry;
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show($"Validation Error:\n\n{vex.Message}", "Validation Failed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show($"Update Error:\n\n{ioex.Message}", "Update Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating period:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region CRS-SP-18: Deactivate

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Implements CRS-SP-18 Deactivate Walk-in Period. Collects the deactivation
        ///          reason, notes, and timing, validates required fields, confirms with the user,
        ///          and calls the logic layer to deactivate the period.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            string reason = GetSelectedComboBoxText(cmbDeactivationReason);
            string notes = txtDeactivationNotes.Text.Trim();
            string timing = rbImmediate.IsChecked.Equals(true) ? "Immediate"
                : rbAfterPeriod.IsChecked.Equals(true) ? "AfterCurrentPeriod"
                : "EndOfBusinessDay";

            if (string.IsNullOrWhiteSpace(reason) || reason.Equals("-- select a reason --"))
            {
                MessageBox.Show("Please select a reason for deactivation.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(notes))
            {
                MessageBox.Show("Please provide deactivation notes.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to deactivate this walk-in period?\n\n" +
                $"Period: {_originalPeriod.ServiceName}\n" +
                $"Timing: {timing}\n" +
                $"Reason: {reason}\n\n" +
                "This action will remove the period from active availability.\n" +
                "Historical service data will be preserved.",
                "Confirm Deactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm.Equals(MessageBoxResult.Yes))
            {
                try
                {
                    _walkInPeriodManager.DeactivateWalkInPeriod(_periodID, reason, notes, timing);

                    MessageBox.Show(
                        $"Walk-in period '{_originalPeriod.ServiceName}' has been deactivated.",
                        "Deactivation Complete", MessageBoxButton.OK, MessageBoxImage.Information);

                    NavigateBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deactivating period:\n\n{ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Form Data Collection

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Collects all form field values and returns a populated WalkInPeriod
        ///          object for use in create and update operations.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private WalkInPeriod CollectFormData()
        {
            return new WalkInPeriod
            {
                WalkInServiceType = GetSelectedComboBoxText(cmbWalkInServiceType),
                ServiceName = txtServiceName.Text.Trim(),
                ServiceDescription = txtServiceDescription.Text.Trim(),
                ServiceDate = dpServiceDate.SelectedDate ?? DateTime.Today,
                StartTime = ParseTime(cmbStartHour, cmbStartMinute, cmbStartAmPm),
                EndTime = ParseTime(cmbEndHour, cmbEndMinute, cmbEndAmPm),
                MaxCapacity = int.TryParse(txtMaxCapacity.Text.Trim(), out int cap) ? cap : 0,
                SimultaneousClients = int.TryParse(txtSimultaneousClients.Text.Trim(), out int sim) ? sim : 5,
                UrgencyLevel = GetSelectedComboBoxText(cmbUrgencyLevel) ?? "Standard",
                AppointmentLocation = txtAppointmentLocation.Text.Trim(),
                City = txtCity.Text.Trim(),
                State = txtState.Text.Trim(),
                ZipCode = txtZipCode.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Website = txtWebsite.Text.Trim(),
                ServiceAreas = txtServiceAreas.Text.Trim(),
                EligibilityRequirements = txtEligibilityRequirements.Text.Trim(),
                BeforeInstructions = txtBeforeInstructions.Text.Trim(),
                DuringInstructions = txtDuringInstructions.Text.Trim(),
                AfterInstructions = txtAfterInstructions.Text.Trim(),
                OnlineBooking = chkOnlineBooking.IsChecked ?? false,
                PhoneCheckIn = chkPhoneCheckIn.IsChecked ?? false,
                OnlineQueueSystem = chkOnlineQueueSystem.IsChecked ?? false,
                RecommendedArrivalWindow = txtRecommendedArrival.Text.Trim(),
                SpecialRequirements = txtSpecialRequirements.Text.Trim()
            };
        }

        #endregion

        #region Navigation

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Handles the Cancel button click. Prompts the user with a confirmation
        ///          dialog before discarding unsaved changes and navigating back.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel? Any unsaved changes will be lost.",
                "Confirm Cancel", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result.Equals(MessageBoxResult.Yes))
            {
                NavigateBack();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/16/2026
        /// Summary: One-shot event handler that removes the ManageWalkInPeriodPage
        ///          from the back stack after navigation completes, so "Back to List"
        ///          returns to the list page instead of this form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/16/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void OnNavigatedRemoveBackEntry(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            var nav = sender as System.Windows.Navigation.NavigationService;
            if (!Object.Equals(nav, null))
            {
                nav.Navigated -= OnNavigatedRemoveBackEntry;

                if (nav.CanGoBack)
                {
                    nav.RemoveBackEntry();
                }
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates back to the previous page in the navigation history
        ///          if the NavigationService is available and has history entries.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void NavigateBack()
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Gets the text content of the currently selected ComboBoxItem
        ///          from the specified ComboBox control.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string GetSelectedComboBoxText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                return selectedItem.Content?.ToString();
            }
            return null;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Sets the selected item in a ComboBox by matching the Content
        ///          text of each ComboBoxItem against the specified value string.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SetComboBoxSelection(ComboBox comboBox, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content?.ToString().Equals(value) == true)
                {
                    comboBox.SelectedItem = item;
                    return;
                }
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Parses the selected hour, minute, and AM/PM values from three
        ///          ComboBox controls into a TimeSpan representing 24-hour time.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private TimeSpan ParseTime(ComboBox hourCmb, ComboBox minuteCmb, ComboBox ampmCmb)
        {
            int hour = int.TryParse(GetSelectedComboBoxText(hourCmb), out int h) ? h : 12;
            int minute = int.TryParse(GetSelectedComboBoxText(minuteCmb), out int m) ? m : 0;
            string ampm = GetSelectedComboBoxText(ampmCmb) ?? "AM";

            if (ampm.Equals("PM") && hour != 12)
            {
                hour += 12;
            }
            if (ampm.Equals("AM") && hour.Equals(12))
            {
                hour = 0;
            }

            return new TimeSpan(hour, minute, 0);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Sets the hour, minute, and AM/PM ComboBox controls to display
        ///          the specified TimeSpan value in 12-hour format with the nearest
        ///          15-minute increment.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SetTimeControls(TimeSpan time, ComboBox hourCmb, ComboBox minuteCmb, ComboBox ampmCmb)
        {
            int displayHour = time.Hours % 12;
            if (displayHour.Equals(0))
            {
                displayHour = 12;
            }
            string ampm = time.Hours >= 12 ? "PM" : "AM";

            // Set hour (index is hour - 1)
            hourCmb.SelectedIndex = displayHour - 1;

            // Set minute to nearest 15
            int roundedMinute = (time.Minutes / 15) * 15;
            minuteCmb.SelectedIndex = roundedMinute / 15;

            // Set AM/PM
            ampmCmb.SelectedIndex = ampm.Equals("AM") ? 0 : 1;
        }

        #endregion

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Handles the Phone Check-In checkbox changed event. Enables or disables
        ///          the phone check-in number text field and clears it when unchecked.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void chkPhoneCheckIn_Changed(object sender, RoutedEventArgs e)
        {
            if (!Object.Equals(txtPhoneCheckInNumber, null))
            {
                txtPhoneCheckInNumber.IsEnabled = chkPhoneCheckIn.IsChecked.Equals(true);
                if (!chkPhoneCheckIn.IsChecked.Equals(true))
                {
                    txtPhoneCheckInNumber.Text = "";
                }
            }
        }
    }
}
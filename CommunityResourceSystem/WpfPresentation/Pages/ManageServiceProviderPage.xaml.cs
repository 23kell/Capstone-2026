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
using Microsoft.Data.SqlClient;

namespace WpfPresentation.Pages

{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/31/2026
    /// Summary: Unified page for Creating and Updating Service Provider accounts.
    ///          Mode determined by constructor: No ProviderID (null) = CREATE mode,
    ///          ProviderID provided = UPDATE mode. Handles form population, field change
    ///          tracking, validation, and navigation after successful operations.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 01/31/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public partial class ManageServiceProviderPage : Page
    {
        private IServiceProviderManager _serviceProviderManager;
        private string _currentUserId;
        private string _providerID; // null for CREATE mode, has value for UPDATE mode
        private ServiceProvider _originalProvider; // Only used in UPDATE mode
        private HashSet<string> _modifiedFields;
        private bool _isUpdateMode;

        /// <summary>
        /// Sets the current user ID for CREATE mode
        /// Must be set before form is displayed
        /// </summary>
        public string CurrentUserId
        {
            set { _currentUserId = value; }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Constructor for CREATE mode. Initializes the page for creating a new
        ///          service provider account with empty form fields, default UI configuration,
        ///          and a null current user ID to be set via the CurrentUserId property.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ManageServiceProviderPage()
        {
            InitializeComponent();
            _serviceProviderManager = new ServiceProviderManager();
            _currentUserId = null;
            _modifiedFields = new HashSet<string>();
            _isUpdateMode = false;
            _providerID = null;

            ConfigureForCreateMode();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Constructor for UPDATE mode. Initializes the page for editing an existing
        ///          service provider, loads the provider data from the logic layer, and populates
        ///          the form fields with the current provider information.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="providerID">ID of provider to edit</param>
        public ManageServiceProviderPage(string providerID)
        {
            InitializeComponent();
            _serviceProviderManager = new ServiceProviderManager();
            _modifiedFields = new HashSet<string>();
            _isUpdateMode = true;
            _providerID = providerID;

            ConfigureForUpdateMode();
            LoadProviderData();
        }

        // ==================== MODE CONFIGURATION ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Configures the page UI elements for CREATE mode by setting the page title,
        ///          hiding the info banner, and updating the submit button text and color
        ///          to reflect the create operation.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ConfigureForCreateMode()
        {
            // Update page title
            txtPageTitle.Text = "Create Service Provider Account";
            this.Title = "Create Service Provider";

            // Hide info banner
            bdrInfoBanner.Visibility = Visibility.Collapsed;

            // Update button text
            btnSubmit.Content = "Create Provider";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(70, 130, 180)); // Steel Blue
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Configures the page UI elements for UPDATE mode by setting the page title,
        ///          showing the info banner with provider details, and updating the submit button
        ///          text and color to reflect the update operation.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ConfigureForUpdateMode()
        {
            // Update page title
            txtPageTitle.Text = "Update Service Provider";
            this.Title = "Update Service Provider";

            // Show info banner
            bdrInfoBanner.Visibility = Visibility.Visible;

            // Update button text
            btnSubmit.Content = "Save Changes";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(70, 130, 180)); // Steel Blue
        }

        // ==================== DATA LOADING (UPDATE MODE ONLY) ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Loads the existing service provider data from the logic layer using the
        ///          provider ID, sets the current user ID from the loaded provider, and populates
        ///          the form. Handles errors including provider not found, database errors,
        ///          and unexpected exceptions with appropriate user messages.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void LoadProviderData()
        {
            try
            {
                _originalProvider = _serviceProviderManager.GetServiceProviderById(_providerID);
                _currentUserId = _originalProvider.UserID;
                PopulateForm();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Provider Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading provider data:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Populates all form fields with the original provider data including
        ///          text fields, combo box selections for state and service type, the info
        ///          banner details, and optional fields such as website, operating hours,
        ///          and description.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateForm()
        {
            if (_originalProvider == null)
            {
                return;
            }

            // Populate info banner
            txtProviderID.Text = _originalProvider.ProviderID;
            txtUserEmail.Text = _originalProvider.Email;

            // Populate form fields
            txtOrganizationName.Text = _originalProvider.OrganizationName;
            txtContactName.Text = _originalProvider.ContactName;
            txtEmail.Text = _originalProvider.Email;
            txtPhoneNumber.Text = _originalProvider.PhoneNumber;
            txtAddress.Text = _originalProvider.Address;
            txtCity.Text = _originalProvider.City;

            // Set State dropdown
            foreach (ComboBoxItem item in cmbState.Items)
            {
                if (item.Content.ToString() == _originalProvider.State)
                {
                    cmbState.SelectedItem = item;
                    break;
                }
            }

            txtZipCode.Text = _originalProvider.ZipCode;

            // Set Service Type dropdown
            foreach (ComboBoxItem item in cmbServiceType.Items)
            {
                if (item.Content.ToString() == _originalProvider.ServiceType)
                {
                    cmbServiceType.SelectedItem = item;
                    break;
                }
            }

            txtWebsite.Text = _originalProvider.Website;
            txtOperatingHours.Text = _originalProvider.OperatingHours;
            txtDescription.Text = _originalProvider.Description;
            // Pre-fill profile fields
            txtServiceAreas.Text = _originalProvider.ServiceAreas ?? "";
            txtEligibilityRequirements.Text = _originalProvider.EligibilityRequirements ?? "";
            txtBeforeInstructions.Text = _originalProvider.BeforeInstructions ?? "";
            txtDuringInstructions.Text = _originalProvider.DuringInstructions ?? "";
            txtAfterInstructions.Text = _originalProvider.AfterInstructions ?? "";
            chkOnlineBooking.IsChecked = _originalProvider.OnlineBooking;
            chkPhoneCheckIn.IsChecked = _originalProvider.PhoneCheckIn;
            chkOnlineQueueSystem.IsChecked = _originalProvider.OnlineQueueSystem;
            txtRecommendedArrivalWindow.Text = _originalProvider.RecommendedArrivalWindow ?? "";
        }

        // ==================== FIELD CHANGE TRACKING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Tracks modified fields during UPDATE mode by adding the control name
        ///          to the modified fields hash set when a field value changes. Used to
        ///          determine if unsaved changes exist when the user attempts to cancel.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Field_Changed(object sender, EventArgs e)
        {
            if (_isUpdateMode)
            {
                var control = sender as Control;
                if (control != null)
                {
                    _modifiedFields.Add(control.Name);
                }
            }
        }

        // ==================== SUBMIT HANDLER ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the submit button click event and delegates to the appropriate
        ///          operation method based on the current mode (PerformCreate for CREATE mode,
        ///          PerformUpdate for UPDATE mode).
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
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
        /// Created: 01/31/2026
        /// Summary: Performs the create operation by validating the user session, collecting
        ///          form data into a ServiceProvider object, calling the logic layer to create
        ///          the provider, and navigating to the detail page on success. Handles validation,
        ///          operation, database, and unexpected errors with appropriate user messages.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PerformCreate()
        {
            // Add validation
            if (string.IsNullOrWhiteSpace(_currentUserId))
            {
                MessageBox.Show(
                    "Invalid user session. Please log out and log in again.",
                    "Session Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            try
            {
                var serviceProvider = new ServiceProvider
                {
                    UserID = _currentUserId,
                    OrganizationName = txtOrganizationName.Text.Trim(),
                    ContactName = txtContactName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = GetSelectedComboBoxText(cmbState),
                    ZipCode = txtZipCode.Text.Trim(),
                    ServiceType = GetSelectedComboBoxText(cmbServiceType),
                    Description = txtDescription.Text.Trim(),
                    Website = txtWebsite.Text.Trim(),
                    OperatingHours = txtOperatingHours.Text.Trim(),
                    ServiceAreas = txtServiceAreas.Text.Trim(),
                    EligibilityRequirements = txtEligibilityRequirements.Text.Trim(),
                    BeforeInstructions = txtBeforeInstructions.Text.Trim(),
                    DuringInstructions = txtDuringInstructions.Text.Trim(),
                    AfterInstructions = txtAfterInstructions.Text.Trim(),
                    OnlineBooking = chkOnlineBooking.IsChecked ?? false,
                    PhoneCheckIn = chkPhoneCheckIn.IsChecked ?? false,
                    OnlineQueueSystem = chkOnlineQueueSystem.IsChecked ?? false,
                    RecommendedArrivalWindow = txtRecommendedArrivalWindow.Text.Trim(),
                };

                var createdProvider = _serviceProviderManager.CreateServiceProvider(serviceProvider);

                MessageBox.Show(
                    $"Service Provider '{createdProvider.OrganizationName}' created successfully!\n\n" +
                    $"Provider ID: {createdProvider.ProviderID}",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Navigate to detail view of new provider
                var detailPage = new ServiceProviderDetailPage(createdProvider.ProviderID);
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Operation Error:\n\n{ioex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Performs the update operation by collecting form data into an updated
        ///          ServiceProvider object, calling the logic layer with optimistic concurrency
        ///          control, and navigating to the detail page on success. Handles concurrency
        ///          conflicts by reloading provider data, and handles validation, database,
        ///          and unexpected errors with appropriate user messages.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PerformUpdate()
        {
            try
            {
                var updatedProvider = new ServiceProvider
                {
                    ProviderID = _providerID,
                    UserID = _originalProvider.UserID,
                    OrganizationName = txtOrganizationName.Text.Trim(),
                    ContactName = txtContactName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = GetSelectedComboBoxText(cmbState),
                    ZipCode = txtZipCode.Text.Trim(),
                    ServiceType = GetSelectedComboBoxText(cmbServiceType),
                    Description = txtDescription.Text.Trim(),
                    Website = txtWebsite.Text.Trim(),
                    OperatingHours = txtOperatingHours.Text.Trim(),
                    ServiceAreas = txtServiceAreas.Text.Trim(),
                    EligibilityRequirements = txtEligibilityRequirements.Text.Trim(),
                    BeforeInstructions = txtBeforeInstructions.Text.Trim(),
                    DuringInstructions = txtDuringInstructions.Text.Trim(),
                    AfterInstructions = txtAfterInstructions.Text.Trim(),
                    OnlineBooking = chkOnlineBooking.IsChecked ?? false,
                    PhoneCheckIn = chkPhoneCheckIn.IsChecked ?? false,
                    OnlineQueueSystem = chkOnlineQueueSystem.IsChecked ?? false,
                    RecommendedArrivalWindow = txtRecommendedArrivalWindow.Text.Trim(),
                    Active = _originalProvider.Active
                };

                var refreshedProvider = _serviceProviderManager.UpdateServiceProvider(
                    _originalProvider, updatedProvider);

                MessageBox.Show(
                    "Service Provider updated successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Navigate to detail view
                var detailPage = new ServiceProviderDetailPage(_providerID);
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                if (ioex.Message.Contains("concurrency"))
                {
                    MessageBox.Show(
                        "This provider record has been modified by another user. Please reload and try again.",
                        "Concurrency Conflict",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    LoadProviderData();
                }
                else
                {
                    MessageBox.Show(
                        $"Error:\n\n{ioex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // ==================== CANCEL HANDLER ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the cancel button click event by prompting the user for confirmation
        ///          if there are unsaved changes (UPDATE mode) or entered data (CREATE mode),
        ///          and navigates back to the previous page if the user confirms cancellation.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_isUpdateMode && _modifiedFields.Count > 0)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Are you sure you want to cancel?",
                    "Confirm Cancel",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }
            else if (!_isUpdateMode)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to cancel? All entered data will be lost.",
                    "Confirm Cancel",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }

            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        // ==================== HELPER METHODS ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Helper method that retrieves the text content of the currently selected
        ///          item in a ComboBox. Returns an empty string if no item is selected.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private string GetSelectedComboBoxText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                return selectedItem.Content.ToString();
            }
            return string.Empty;
        }
    }
}
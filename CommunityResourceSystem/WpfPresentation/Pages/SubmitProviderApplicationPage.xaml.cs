using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for SubmitProviderApplicationPage.
    ///                     Allows a logged-in user to apply to become a service provider.
    ///                     Validates required fields, builds the domain object, calls the
    ///                     manager, and navigates away on success.
    ///                     CRS-SP-81 — Submit Service Provider Application.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Fixed CS1503 — changed _accessToken field and constructor
    ///                     parameter type from UserClaim to UserVM to match
    ///                     MainWindow._accessToken used throughout the WPF project.
    /// </summary>
    public partial class SubmitProviderApplicationPage : Page
    {
        private readonly IServiceProviderApplicationManager _manager;
        private readonly UserVM _accessToken;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Requires the current user's access token so
        ///                     the UserID can be attached to the application on submit.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SubmitProviderApplicationPage(UserVM accessToken)
        {
            InitializeComponent();

            _accessToken = accessToken;
            _manager = new ServiceProviderApplicationManager();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Handles the Submit Application button click. Validates
        ///                     required fields, builds the domain object, calls
        ///                     SubmitApplication, and navigates to a confirmation
        ///                     message on success.
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Basic field validation before hitting the manager
            if (string.IsNullOrWhiteSpace(txtOrganizationName.Text))
            {
                txtStatusMessage.Text = "Organization Name is required.";
                txtOrganizationName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContactName.Text))
            {
                txtStatusMessage.Text = "Contact Name is required.";
                txtContactName.Focus();
                return;
            }

            if (cmbServiceType.SelectedItem == null)
            {
                txtStatusMessage.Text = "Please select a Service Type.";
                cmbServiceType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtStatusMessage.Text = "Email Address is required.";
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                txtStatusMessage.Text = "Phone Number is required.";
                txtPhoneNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                txtStatusMessage.Text = "Street Address is required.";
                txtAddress.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                txtStatusMessage.Text = "City is required.";
                txtCity.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtState.Text))
            {
                txtStatusMessage.Text = "State is required.";
                txtState.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtZipCode.Text))
            {
                txtStatusMessage.Text = "Zip Code is required.";
                txtZipCode.Focus();
                return;
            }

            var application = new ServiceProviderApplication
            {
                UserID = _accessToken.UserID,
                OrganizationName = txtOrganizationName.Text.Trim(),
                ContactName = txtContactName.Text.Trim(),
                ServiceType = ((ComboBoxItem)cmbServiceType.SelectedItem).Content.ToString(),
                Email = txtEmail.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                City = txtCity.Text.Trim(),
                State = txtState.Text.Trim(),
                ZipCode = txtZipCode.Text.Trim(),
                Website = string.IsNullOrWhiteSpace(txtWebsite.Text)
                                    ? null : txtWebsite.Text.Trim(),
                OperatingHours = string.IsNullOrWhiteSpace(txtOperatingHours.Text)
                                    ? null : txtOperatingHours.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                    ? null : txtDescription.Text.Trim()
            };

            try
            {
                int newID = _manager.SubmitApplication(application);

                MessageBox.Show(
                    $"Your application has been submitted successfully (Application #{newID}).\n\n" +
                    "An administrator will review your application and notify you of the decision.",
                    "Application Submitted",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Navigate back to the home page after submission
                NavigationService?.GoBack();
            }
            catch (ArgumentException aex)
            {
                txtStatusMessage.Text = aex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while submitting your application:\n{ex.Message}",
                    "Submission Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Handles the Cancel button click. Navigates back without saving.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
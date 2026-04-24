using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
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
using WpfPresentation.Helpers;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/31/2026
    /// Summary: Page for managing service provider activation status (activate/deactivate).
    ///          Dynamically switches UI between deactivation and reactivation modes based
    ///          on the provider's current active status. Handles validation, confirmation,
    ///          and business logic for status changes through the logic layer.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 01/31/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public partial class ManageServiceProviderStatusPage : Page
    {
        private IServiceProviderManager _serviceProviderManager;
        private string _providerID;
        private ServiceProvider _currentProvider;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Constructor that initializes the status management page with the specified
        ///          provider ID, creates the ServiceProviderManager instance, and loads the
        ///          provider data to determine the appropriate UI mode.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ManageServiceProviderStatusPage(string providerID)
        {
            InitializeComponent();
            _serviceProviderManager = new ServiceProviderManager();
            _providerID = providerID;
            LoadProviderData();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Loads the service provider data from the logic layer using the provider ID
        ///          and calls DisplayProviderSummary to populate the UI. Handles errors including
        ///          provider not found, database errors, and unexpected exceptions with appropriate
        ///          user messages and navigation back on failure.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void LoadProviderData()
        {
            try
            {
                // Returns ServiceProvider directly or throws exception
                _currentProvider = _serviceProviderManager.GetServiceProviderById(_providerID);
                DisplayProviderSummary();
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
        /// Summary: Populates the provider summary information fields and determines whether
        ///          to show deactivation or reactivation UI based on the provider's current
        ///          active status. Calls ShowDeactivationUI for active providers or
        ///          ShowReactivationUI for inactive providers.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void DisplayProviderSummary()
        {
            if (_currentProvider == null)
            {
                return;
            }

            txtProviderName.Text = _currentProvider.OrganizationName;
            txtProviderID.Text = _currentProvider.ProviderID;
            txtContact.Text = _currentProvider.ContactName;
            txtEmail.Text = _currentProvider.Email;
            txtLocation.Text = $"{_currentProvider.City}, {_currentProvider.State} {_currentProvider.ZipCode}";
            txtCreated.Text = _currentProvider.CreatedAt.ToString("MMMM dd, yyyy");

            // Update service type badge with dynamic content

            txtServiceTypeBadge.Text = _currentProvider.ServiceType.ToUpper();
            bdrServiceTypeBadge.Background = ServiceProviderUIHelper.GetServiceTypeBadgeColor(_currentProvider.ServiceType);


            // CONDITIONAL UI: Show different content based on Active status
            if (_currentProvider.Active)
            {
                // Provider is ACTIVE - show deactivation UI
                ShowDeactivationUI();
            }
            else
            {
                // Provider is INACTIVE - show reactivation UI
                ShowReactivationUI();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Configures the page UI for deactivation mode by updating the page title,
        ///          showing deactivation-specific elements (warning banner, reason dropdown,
        ///          confirmation checkboxes), hiding reactivation elements, and setting
        ///          the action button to red "Deactivate Provider".
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ShowDeactivationUI()
        {
            // Update page title and visible header
            this.Title = "Deactivate Service Provider";
            txtPageTitle.Text = "Deactivate Service Provider";

            // Show deactivation elements
            borderWarning.Visibility = Visibility.Visible;
            borderImpact.Visibility = Visibility.Visible;
            lblReason.Visibility = Visibility.Visible;
            cmbDeactivationReason.Visibility = Visibility.Visible;
            lblNotes.Visibility = Visibility.Visible;
            txtAdditionalNotes.Visibility = Visibility.Visible;
            borderConfirmation.Visibility = Visibility.Visible;
            borderReactivationNote.Visibility = Visibility.Visible;

            // Hide reactivation elements
            borderReactivationInfo.Visibility = Visibility.Collapsed;

            // Update button
            btnDeactivate.Content = "Deactivate Provider";
            btnDeactivate.Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // Red
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Configures the page UI for reactivation mode by updating the page title,
        ///          hiding deactivation-specific elements, showing the reactivation info banner,
        ///          and setting the action button to green "Reactivate Provider".
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ShowReactivationUI()
        {
            // Update page title
            this.Title = "Reactivate Service Provider";
            txtPageTitle.Text = "Reactivate Service Provider";

            // Hide deactivation elements
            borderWarning.Visibility = Visibility.Collapsed;
            borderImpact.Visibility = Visibility.Collapsed;
            lblReason.Visibility = Visibility.Collapsed;
            cmbDeactivationReason.Visibility = Visibility.Collapsed;
            lblNotes.Visibility = Visibility.Collapsed;
            txtAdditionalNotes.Visibility = Visibility.Collapsed;
            borderConfirmation.Visibility = Visibility.Collapsed;
            borderReactivationNote.Visibility = Visibility.Collapsed;

            // Show reactivation elements
            borderReactivationInfo.Visibility = Visibility.Visible;

            // Update button
            btnDeactivate.Content = "Reactivate Provider";
            btnDeactivate.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69)); // Green
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the main action button click event and delegates to either deactivation
        ///          or reactivation logic based on the provider's current active status. Validates
        ///          required fields for deactivation, shows confirmation dialogs, calls the
        ///          appropriate logic layer method, and navigates back to the provider list on success.
        /// Last updated by: Cameron Bredberg
        /// Last updated: 04/23/2026
        /// Changes: Added null checks for the  string that will become the reason given in the combo box
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProvider.Active)
            {
                // DEACTIVATE LOGIC
                if (cmbDeactivationReason.SelectedIndex <= 0)
                {
                    MessageBox.Show(
                        "Please select a reason for deactivation.",
                        "Validation Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    cmbDeactivationReason.Focus();
                    return;
                }

                if (!chkConfirm1.IsChecked.GetValueOrDefault() ||
                    !chkConfirm2.IsChecked.GetValueOrDefault())
                {
                    MessageBox.Show(
                        "Please confirm both checkboxes to proceed with deactivation.",
                        "Confirmation Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to deactivate '{_currentProvider.OrganizationName}'?\n\n" +
                    "This will:\n" +
                    "• Remove the provider from public searches\n" +
                    "• Prevent new service bookings\n" +
                    "• Preserve all historical data\n\n" +
                    "This action can be reversed later by an administrator.",
                    "Confirm Deactivation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    return;
                }

                try
                {
                    // check for nulls along the way
                    string reason = ((ComboBoxItem)cmbDeactivationReason.SelectedItem)?
                                    .Content?.ToString() ?? "No reason given";
                    string notes = txtAdditionalNotes.Text.Trim();

                    _serviceProviderManager.DeactivateServiceProvider(_providerID, reason, notes);

                    MessageBox.Show(
                        $"Service Provider '{_currentProvider.OrganizationName}' has been deactivated successfully.\n\n" +
                        "The provider has been removed from public view and new bookings are disabled.",
                        "Deactivation Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    var listPage = new ViewAllServiceProvidersPage();
                    this.NavigationService.Navigate(listPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error:\n\n{ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            else
            {
                // REACTIVATE LOGIC
                var result = MessageBox.Show(
                    $"Are you sure you want to reactivate '{_currentProvider.OrganizationName}'?\n\n" +
                    "This will:\n" +
                    "• Make the provider visible in public searches\n" +
                    "• Allow new service bookings\n" +
                    "• Restore full provider functionality\n\n" +
                    "The provider will be immediately available to the public.",
                    "Confirm Reactivation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    return;
                }

                try
                {
                    _serviceProviderManager.ActivateServiceProvider(_providerID);

                    MessageBox.Show(
                        $"Service Provider '{_currentProvider.OrganizationName}' has been reactivated successfully.\n\n" +
                        "The provider is now visible and accepting new bookings.",
                        "Reactivation Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    var listPage = new ViewAllServiceProvidersPage();
                    this.NavigationService.Navigate(listPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error:\n\n{ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the cancel button click event by prompting the user for confirmation
        ///          and navigating back to the previous page if confirmed. Provides a simple
        ///          way to exit the status management page without making changes.
        /// Last updated by: Cameron Bredberg
        /// Last updated: 04/23/2026
        /// Changes: Generalized method so it works for both deactivation and reactivation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel?",
                "Confirm Cancel",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
        }
    }
}
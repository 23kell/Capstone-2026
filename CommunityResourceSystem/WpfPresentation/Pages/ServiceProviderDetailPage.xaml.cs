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
using LogicLayerInterfaces;
using LogicLayer;
using Microsoft.Data.SqlClient;
using WpfPresentation.Helpers;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/31/2026
    /// Summary: Page that displays the detailed view of a single service provider including
    ///          organization information, contact details, location, operating hours, description,
    ///          and metadata. Provides navigation to edit, deactivate/activate, and contact
    ///          the provider, as well as a back link to the provider list.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 03/10/2026
    /// What was Changed: Added logged-in user support for appointment scheduling navigation.
    /// </summary>
    public partial class ServiceProviderDetailPage : Page
    {
        private IServiceProviderManager _serviceProviderManager;
        private string _providerID;
        private readonly UserVM? _currentUser;
        private ServiceProvider _currentProvider;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Constructor that initializes the detail page with the specified provider ID,
        ///          creates the ServiceProviderManager instance, and loads the provider details
        ///          from the logic layer for display.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ServiceProviderDetailPage(string providerID, UserVM? currentUser = null)
        {
            InitializeComponent();

            _providerID = providerID;
            _currentUser = currentUser;
            _serviceProviderManager = new ServiceProviderManager();
            LoadProviderDetails();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Loads the service provider details from the logic layer using the provider ID.
        ///          Handles errors including provider not found, database errors, and unexpected
        ///          exceptions with appropriate user messages, and navigates back if the provider
        ///          cannot be found.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void LoadProviderDetails()
        {
            try
            {
                // Call LogicLayer - returns ServiceProvider directly or throws exception
                _currentProvider = _serviceProviderManager.GetServiceProviderById(_providerID);
                DisplayProviderDetails();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Provider Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                // Navigate back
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
                    $"Error loading provider details:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Populates all UI elements with the current provider data including organization
        ///          name, service type badge, status badge, contact information, address, operating
        ///          hours, description, and metadata timestamps. Also configures the deactivate/activate
        ///          button based on the provider's active status using the ServiceProviderUIHelper.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void DisplayProviderDetails()
        {
            if (_currentProvider == null) return;

            txtProviderName.Text = _currentProvider.OrganizationName;
            txtServiceType.Text = _currentProvider.ServiceType;
            txtStatus.Text = ServiceProviderUIHelper.GetStatusText(_currentProvider.Active);

            // Use helper to get colors based on ServiceType and Active status
            bdrServiceTypeBadge.Background = ServiceProviderUIHelper.GetServiceTypeBadgeColor(_currentProvider.ServiceType);
            bdrStatusBadge.Background = ServiceProviderUIHelper.GetStatusBadgeColor(_currentProvider.Active);
            txtContactName.Text = $"Contact Name: {_currentProvider.ContactName}";

            txtPhone.Text = _currentProvider.PhoneNumber;
            txtEmail.Text = _currentProvider.Email;
            txtWebsite.Text = _currentProvider.Website ?? "Not provided";

            txtAddress.Text = _currentProvider.Address;
            txtCityStateZip.Text = $"{_currentProvider.City}, {_currentProvider.State} {_currentProvider.ZipCode}";
            txtServiceTypeDetail.Text = _currentProvider.ServiceType;
            txtOperatingHours.Text = _currentProvider.OperatingHours ?? "Please contact for hours";

            txtDescription.Text = _currentProvider.Description ?? "No description available.";

            txtMetadata.Text = $"Created: {_currentProvider.CreatedAt:MMM dd, yyyy} | " +
                              $"Last Updated: {_currentProvider.UpdatedAt:MMM dd, yyyy}";

            // NEW: Update button based on Active status
            if (_currentProvider.Active)
            {
                // Provider is ACTIVE - show Deactivate button
                btnDeactivate.Content = "Deactivate";
                btnDeactivate.Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // Red
            }
            else
            {
                // Provider is INACTIVE - show Activate button
                btnDeactivate.Content = "Activate";
                btnDeactivate.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69)); // Green
            }

            // Only show Schedule Appointment button for appointment-based providers
            btnScheduleAppointment.Visibility =
                _currentProvider.ServiceType.Equals("Appointment", StringComparison.OrdinalIgnoreCase)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the back link click event by navigating directly to the
        ///          ViewAllServiceProvidersPage. Uses direct navigation instead of GoBack()
        ///          to prevent returning to the ManageServiceProviderPage after creating
        ///          or updating a provider.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtBackLink_Click(object sender, MouseButtonEventArgs e)
        {
            // Navigate directly to ViewAllServiceProvidersPage
            // This prevents returning to ManageServiceProviderPage after creating/updating
            // by using the this.NavigationService.GoBack(); function
            var listPage = new ViewAllServiceProvidersPage(_currentUser);
            this.NavigationService.Navigate(listPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the contact button click event by displaying a placeholder message
        ///          with the provider's organization name. Intended for future implementation
        ///          of contact functionality.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnContact_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"Contact functionality for {_currentProvider.OrganizationName}",
                "Contact",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the edit button click event by navigating to the
        ///          ManageServiceProviderPage in UPDATE mode, passing the current
        ///          provider ID to load the existing data for editing.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to Manage page in UPDATE mode
            var editPage = new ManageServiceProviderPage(_providerID);
            this.NavigationService.Navigate(editPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Handles the deactivate/activate button click event by navigating to the
        ///          ManageServiceProviderStatusPage, passing the current provider ID. The status
        ///          page will display the appropriate UI based on the provider's current active state.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            var deactivatePage = new ManageServiceProviderStatusPage(_providerID);
            this.NavigationService.Navigate(deactivatePage);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies the user is logged in and navigates to ViewAppointmentServices
        ///          so the user can select a specific slot before booking. The slot selection
        ///          flows through DetailedAppointmentService then into CreateAppointmentPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Changed navigation target from CreateAppointmentPage directly
        ///                   to ViewAppointmentServices so slot selection happens first.
        /// </summary>
        private void btnScheduleAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show(
                    "Please log in to schedule an appointment.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (_currentProvider == null)
            {
                MessageBox.Show(
                    "The selected provider could not be found.",
                    "Provider Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!_currentProvider.ServiceType.Equals("Appointment", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "This provider does not offer appointment-based services.",
                    "Appointments Not Available",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            NavigationService?.Navigate(new ViewAppointmentServices(_currentProvider, _currentUser));
        }
    }
}
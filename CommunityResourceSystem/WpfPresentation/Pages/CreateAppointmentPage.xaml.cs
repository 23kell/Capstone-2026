using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: Interaction logic for creating an appointment with an appointment-based provider.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/10/2026
    /// What Was Changed:
    ///     Updated to use UserVM and shared provider detail navigation flow.
    /// </summary>
    public partial class CreateAppointmentPage : Page
    {
        private readonly UserVM _user;
        private readonly ServiceProvider _provider;
        private readonly IAppointmentManager _appointmentManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Constructor that initializes the page with the logged-in user and
        ///          the selected service provider, then loads provider, user, and slot data.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public CreateAppointmentPage(UserVM user, ServiceProvider provider)
        {
            InitializeComponent();
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _appointmentManager = new AppointmentManager();

            LoadProviderInformation();
            LoadUserInformation();
            LoadAvailableAppointmentServices();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Loads the selected provider's information into the appointment page UI.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Updated to display address fields cleanly.
        /// </summary>
        private void LoadProviderInformation()
        {
            txtProviderHeader.Text = $"Scheduling with {_provider.OrganizationName}";
            txtOrganizationName.Text = _provider.OrganizationName;
            txtContactName.Text = _provider.ContactName;
            txtProviderEmail.Text = _provider.Email;
            txtProviderPhone.Text = _provider.PhoneNumber;
            txtProviderAddress.Text = _provider.Address;
            txtProviderCityStateZip.Text = $"{_provider.City}, {_provider.State} {_provider.ZipCode}";
            txtServiceType.Text = _provider.ServiceType;
            txtProviderDescription.Text = _provider.Description ?? "";
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Loads the logged-in user's contact information and pre-fills the form.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadUserInformation()
        {
            txtUserContactName.Text = $"{_user.GivenName ?? ""} {_user.FamilyName ?? ""}".Trim();
            txtUserPhoneNumber.Text = _user.PhoneNumber ?? "";
            txtUserEmail.Text = _user.Email ?? "";
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Loads all available appointment services for the selected provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadAvailableAppointmentServices()
        {
            try
            {
                List<AppointmentService> services =
                    _appointmentManager.GetAvailableAppointmentServicesByProvider(_provider.ProviderID);

                dgAppointmentServices.ItemsSource = services;

                if (services.Count == 0)
                {
                    MessageBox.Show(
                        "There are currently no available appointment dates for this provider.",
                        "No Available Dates",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load available appointment slots.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Refreshes the available appointment slot list for the provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnRefreshSlots_Click(object sender, RoutedEventArgs e)
        {
            LoadAvailableAppointmentServices();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Cancels appointment creation and returns to the previous page.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Validates the selected slot, confirms the action with the user,
        ///          creates the appointment booking, and refreshes the slot list from
        ///          the database so the UI reflects current availability accurately.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/16/2026
        /// What Was Changed:
        ///     Replaced manual grid item removal with a database refresh to keep
        ///     available slot display consistent with actual database state.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAppointmentServices.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select an appointment slot first.",
                    "No Slot Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            AppointmentService selectedService = (AppointmentService)dgAppointmentServices.SelectedItem;

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to schedule this appointment?\n\n" +
                $"Service: {selectedService.ServiceName}\n" +
                $"Date: {selectedService.SlotDate}\n" +
                $"Time: {selectedService.SlotTime}",
                "Confirm Appointment",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool created = _appointmentManager.CreateAppointment(
                    selectedService.AppointmentSlotID,
                    _user.UserID ?? "",
                    txtNotes.Text,
                    txtUserContactName.Text,
                    txtUserPhoneNumber.Text,
                    txtUserEmail.Text);

                if (created)
                {
                    MessageBox.Show(
                        "Your appointment has been scheduled successfully.",
                        "Appointment Created",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadAvailableAppointmentServices();

                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;

                if (ex.InnerException != null)
                {
                    message += "\n\nInner Error: " + ex.InnerException.Message;
                }

                MessageBox.Show(
                    message,
                    "Appointment Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
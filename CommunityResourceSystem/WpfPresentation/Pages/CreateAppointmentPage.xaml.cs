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
    /// Summary: Interaction logic for booking an appointment with an appointment-based provider.
    ///          Receives a pre-selected AppointmentService from DetailedAppointmentService,
    ///          displays a read-only slot summary, pre-fills contact info, and submits the booking.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/27/2026
    /// What Was Changed: Added AppointmentService selectedSlot parameter to constructor;
    ///                   replaced LoadAvailableAppointmentServices (DataGrid) with
    ///                   LoadSelectedSlotSummary; removed btnRefreshSlots_Click; updated
    ///                   btnSubmit_Click to use _selectedSlot instead of DataGrid selection.
    /// </summary>
    public partial class CreateAppointmentPage : Page
    {
        private readonly UserVM _user;
        private readonly ServiceProvider _provider;
        private readonly AppointmentService _selectedSlot;
        private readonly IAppointmentManager _appointmentManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Constructor that initializes the page with the logged-in user, the selected
        ///          service provider, and the pre-selected appointment slot. Loads provider info,
        ///          pre-fills user contact fields, and displays the selected slot summary.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added AppointmentService selectedSlot parameter; replaced
        ///                   LoadAvailableAppointmentServices call with LoadSelectedSlotSummary.
        /// </summary>
        public CreateAppointmentPage(UserVM user, ServiceProvider provider, AppointmentService selectedSlot)
        {
            InitializeComponent();
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _selectedSlot = selectedSlot ?? throw new ArgumentNullException(nameof(selectedSlot));
            _appointmentManager = new AppointmentManager();

            LoadProviderInformation();
            LoadUserInformation();
            LoadSelectedSlotSummary();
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
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: Populates the read-only selected slot summary panel with the
        ///          service name, date/time, and duration of the pre-selected
        ///          AppointmentService passed in from DetailedAppointmentService.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadSelectedSlotSummary()
        {
            txtSelectedServiceName.Text = _selectedSlot.ServiceName;
            txtSelectedDateTime.Text = $"{_selectedSlot.SlotDate} at {_selectedSlot.SlotTime}";
            txtSelectedDuration.Text = $"Duration: {_selectedSlot.DurationMinutes} minutes";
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
        /// Summary: Confirms the pre-selected slot with the user and submits the booking.
        ///          Navigates to MyAppointmentsPage on success. Handles capacity/conflict
        ///          errors gracefully with a Warning MessageBox instead of crashing.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added separate catch for InvalidOperationException so full/
        ///                   unavailable slots show a friendly warning instead of an
        ///                   unhandled exception. Changed post-success navigation from
        ///                   GoBack() to MyAppointmentsPage.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                $"Do you want to schedule this appointment?\n\n" +
                $"Service: {_selectedSlot.ServiceName}\n" +
                $"Date: {_selectedSlot.SlotDate}\n" +
                $"Time: {_selectedSlot.SlotTime}",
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
                                _selectedSlot.AppointmentSlotID,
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

                    MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                    mainWindow.FeatureFrame.Navigate(new MyAppointmentsPage(mainWindow, _user));
                }
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    ioex.Message,
                    "Appointment Unavailable",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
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